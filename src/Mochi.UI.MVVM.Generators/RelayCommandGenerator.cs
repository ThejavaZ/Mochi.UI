using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Text;

namespace Mochi.UI.MVVM.Generators;

[Generator]
public sealed class RelayCommandGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var methodDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) =>
                    node is MethodDeclarationSyntax method &&
                    method.AttributeLists.Count > 0,
                transform: static (ctx, _) => GetRelayMethod(ctx))
            .Where(static method => method is not null);

        context.RegisterSourceOutput(methodDeclarations, static (spc, method) =>
        {
            if (method is null) return;
            GenerateCommand(spc, method);
        });
    }

    private static RelayMethodInfo? GetRelayMethod(GeneratorSyntaxContext context)
    {
        var methodDeclaration = (MethodDeclarationSyntax)context.Node;
        var methodSymbol = context.SemanticModel.GetDeclaredSymbol(
            methodDeclaration) as IMethodSymbol;

        if (methodSymbol is null) return null;

        var hasAttribute = methodSymbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "RelayCommandAttribute");

        if (!hasAttribute) return null;

        var containingType = methodSymbol.ContainingType;
        var methodName = methodSymbol.Name;

        // Determine if async
        var returnType = methodSymbol.ReturnType;
        var isAsync = returnType.Name == "Task" &&
                     returnType.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";

        // Command name: strip the "Async" suffix from async methods (like CommunityToolkit.Mvvm),
        // so LoginAsync() generates LoginCommand instead of LoginAsyncCommand.
        var commandBaseName = methodName;
        if (isAsync &&
            commandBaseName.EndsWith("Async", StringComparison.Ordinal) &&
            commandBaseName.Length > "Async".Length)
        {
            commandBaseName = commandBaseName.Substring(
                0, commandBaseName.Length - "Async".Length);
        }

        var commandName = commandBaseName + "Command";

        // Check for parameter
        var hasParameter = methodSymbol.Parameters.Length > 0;
        var parameterType = hasParameter
            ? methodSymbol.Parameters[0].Type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat)
            : null;
        var parameterName = hasParameter
            ? methodSymbol.Parameters[0].Name
            : null;

        // Determine if the method is void or returns Task
        var returnsVoid = methodSymbol.ReturnsVoid;

        return new RelayMethodInfo(
            GetNamespace(containingType!),
            containingType.Name,
            methodName,
            commandName,
            isAsync,
            returnsVoid,
            hasParameter,
            parameterType,
            parameterName);
    }

    private static string GetNamespace(INamedTypeSymbol type)
    {
        var ns = type.ContainingNamespace;
        return ns is null || ns.IsGlobalNamespace ? "" : ns.ToDisplayString();
    }

    private static void GenerateCommand(
        SourceProductionContext context,
        RelayMethodInfo method)
    {
        var classSource = method switch
        {
            { IsAsync: true, HasParameter: false } => GenerateAsyncCommand(method),
            { IsAsync: true, HasParameter: true } => GenerateAsyncParameterCommand(method),
            { HasParameter: false } => GenerateSyncCommand(method),
            { HasParameter: true } => GenerateSyncParameterCommand(method),
            _ => null
        };

        if (classSource is not null)
        {
            context.AddSource(
                $"{method.TypeName}.{method.CommandName}.g.cs",
                SourceText.From(GeneratorSource.Build(classSource, method.Namespace), Encoding.UTF8));
        }
    }

    private static string GenerateAsyncCommand(RelayMethodInfo method) => $$"""
        partial class {{method.TypeName}}
        {
            private Mochi.UI.MVVM.AsyncRelayCommand? _{{ToCamelCase(method.CommandName)}};

            public global::System.Windows.Input.ICommand {{method.CommandName}} =>
                _{{ToCamelCase(method.CommandName)}} ??= new Mochi.UI.MVVM.AsyncRelayCommand(
                    async () => { await {{method.MethodName}}(); });
        }
        """;

    private static string GenerateAsyncParameterCommand(RelayMethodInfo method) => $$"""
        partial class {{method.TypeName}}
        {
            private Mochi.UI.MVVM.AsyncRelayCommand<{{method.ParameterType!}}>? _{{ToCamelCase(method.CommandName)}};

            public global::System.Windows.Input.ICommand {{method.CommandName}} =>
                _{{ToCamelCase(method.CommandName)}} ??= new Mochi.UI.MVVM.AsyncRelayCommand<{{method.ParameterType!}}>(
                    async value => { await {{method.MethodName}}(value); });
        }
        """;

    private static string GenerateSyncCommand(RelayMethodInfo method) => $$"""
        partial class {{method.TypeName}}
        {
            private Mochi.UI.MVVM.RelayCommand? _{{ToCamelCase(method.CommandName)}};

            public global::System.Windows.Input.ICommand {{method.CommandName}} =>
                _{{ToCamelCase(method.CommandName)}} ??= new Mochi.UI.MVVM.RelayCommand(
                    {{(method.ReturnsVoid ? method.MethodName : $"() => {{ _ = {method.MethodName}(); }}")}});
        }
        """;

    private static string GenerateSyncParameterCommand(RelayMethodInfo method) => $$"""
        partial class {{method.TypeName}}
        {
            private Mochi.UI.MVVM.RelayCommand<{{method.ParameterType!}}>? _{{ToCamelCase(method.CommandName)}};

            public global::System.Windows.Input.ICommand {{method.CommandName}} =>
                _{{ToCamelCase(method.CommandName)}} ??= new Mochi.UI.MVVM.RelayCommand<{{method.ParameterType!}}>(
                    {{(method.ReturnsVoid ? method.MethodName : $"value => {{ _ = {method.MethodName}(value); }}")}});
        }
        """;

    private static string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;
        return char.ToLowerInvariant(name[0]) + name.Substring(1);
    }

    private sealed record RelayMethodInfo(
        string Namespace,
        string TypeName,
        string MethodName,
        string CommandName,
        bool IsAsync,
        bool ReturnsVoid,
        bool HasParameter,
        string? ParameterType,
        string? ParameterName);
}
