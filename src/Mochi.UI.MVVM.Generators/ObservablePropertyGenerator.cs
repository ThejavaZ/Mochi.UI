using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Text;

namespace Mochi.UI.MVVM.Generators;

[Generator]
public sealed class ObservablePropertyGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Find fields marked with [ObservableProperty]
        var fieldDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) =>
                    node is FieldDeclarationSyntax field &&
                    field.AttributeLists.Count > 0,
                transform: static (ctx, _) => GetObservableField(ctx))
            .Where(static field => field is not null);

        // Register source output
        context.RegisterSourceOutput(fieldDeclarations, static (spc, field) =>
        {
            if (field is null) return;
            GenerateProperty(spc, field);
        });
    }

    private static ObservableFieldInfo? GetObservableField(GeneratorSyntaxContext context)
    {
        var fieldDeclaration = (FieldDeclarationSyntax)context.Node;
        var fieldSymbol = context.SemanticModel.GetDeclaredSymbol(
            fieldDeclaration.Declaration.Variables[0]) as IFieldSymbol;

        if (fieldSymbol is null) return null;

        // Check for [ObservableProperty] attribute
        var hasAttribute = fieldSymbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "ObservablePropertyAttribute");

        if (!hasAttribute) return null;

        // Check that the containing type inherits from ObservableObject
        var containingType = fieldSymbol.ContainingType;
        var inheritsFromObservable = false;
        var current = containingType?.BaseType;
        while (current is not null)
        {
            if (current.Name == "ObservableObject")
            {
                inheritsFromObservable = true;
                break;
            }
            current = current.BaseType;
        }

        if (!inheritsFromObservable) return null;

        var fieldName = fieldSymbol.Name;
        var propertyName = ToPascalCase(fieldName);

        return new ObservableFieldInfo(
            GetNamespace(containingType!),
            containingType!.Name,
            fieldName,
            propertyName,
            fieldSymbol.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            fieldSymbol.IsStatic);
    }

    private static string GetNamespace(INamedTypeSymbol type)
    {
        var ns = type.ContainingNamespace;
        return ns is null || ns.IsGlobalNamespace ? "" : ns.ToDisplayString();
    }

    private static void GenerateProperty(
        SourceProductionContext context,
        ObservableFieldInfo field)
    {
        var classSource = $$"""
            partial class {{field.TypeName}}
            {
                public {{field.PropertyType}} {{field.PropertyName}}
                {
                    get => {{field.FieldName}};
                    set
                    {
                        if (System.Collections.Generic.EqualityComparer<{{field.PropertyType}}>.Default.Equals({{field.FieldName}}, value))
                        {
                            return;
                        }

                        {{field.FieldName}} = value;
                        OnPropertyChanged(nameof({{field.PropertyName}}));
                    }
                }
            }
            """;

        context.AddSource(
            $"{field.TypeName}.{field.PropertyName}.g.cs",
            SourceText.From(
                GeneratorSource.Build(classSource, field.Namespace),
                Encoding.UTF8));
    }

    private static string ToPascalCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;

        // Remove leading underscores
        var trimmed = name.TrimStart('_');

        if (trimmed.Length == 0) return name;

        return char.ToUpperInvariant(trimmed[0]) + trimmed.Substring(1);
    }

    private sealed record ObservableFieldInfo(
        string Namespace,
        string TypeName,
        string FieldName,
        string PropertyName,
        string PropertyType,
        bool IsStatic);
}
