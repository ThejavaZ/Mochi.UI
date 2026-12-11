namespace Mochi.CLI;

public static class ProjectNameValidator
{
    public static bool IsValidCSharpIdentifier(string? name) =>
        !string.IsNullOrEmpty(name) &&
        (char.IsLetter(name[0]) || name[0] == '_') &&
        name.All(character => char.IsLetterOrDigit(character) || character == '_');
}
