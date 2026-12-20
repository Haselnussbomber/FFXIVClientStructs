using Microsoft.CodeAnalysis;

namespace InteropGenerator.Extensions;

/// <summary>
///     Extension methods for <see cref="INamedTypeSymbol" /> types.
/// </summary>
// ReSharper disable once InconsistentNaming
internal static class INamedTypeSymbolExtensions {

    public static bool TryResolveAutoLengthName(
        this INamedTypeSymbol structSymbol,
        string fieldName,
        out string resolvedName) {
        foreach (string candidate in GetAutoLengthCandidates(fieldName)) {
            if (structSymbol.GetMembers(candidate).Any(m => m is IFieldSymbol or IPropertySymbol)) {
                resolvedName = candidate;
                return true;
            }
        }

        resolvedName = fieldName + "Count";
        return false;

        static IEnumerable<string> GetAutoLengthCandidates(string fieldName) {
            yield return fieldName + "Count";

            if (fieldName.Length > 1 && fieldName.EndsWith("s") && !fieldName.EndsWith("ss", StringComparison.Ordinal))
                yield return fieldName[..^1] + "Count";
        }
    }

}
