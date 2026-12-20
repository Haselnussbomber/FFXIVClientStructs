using System.Collections.Immutable;
using InteropGenerator.Extensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using static InteropGenerator.Diagnostics.DiagnosticDescriptors;

namespace InteropGenerator.Diagnostics.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class GenerateSpanAttributeIsValidAnalyzer : DiagnosticAnalyzer {

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [GenerateSpanMustBeValidPointer, GenerateSpanLengthFieldNotFound];

    public override void Initialize(AnalysisContext context) {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(static context => {
            // get the attribute symbol
            if (context.Compilation.GetTypeByMetadataName(InteropTypeNames.GenerateSpanAttribute) is not { } generateSpanAttribute)
                return;

            context.RegisterSymbolAction(context => {
                if (context.Symbol is not IFieldSymbol fieldSymbol)
                    return;

                if (!fieldSymbol.HasAttributeWithType(generateSpanAttribute))
                    return;

                bool hasValidType = false;

                if (fieldSymbol.Type is IPointerTypeSymbol pointerTypeSymbol) {
                    hasValidType = pointerTypeSymbol.PointedAtType.SpecialType != SpecialType.System_Void;
                }
                else {
                    hasValidType = false;
                }

                if (!hasValidType) {
                    context.ReportDiagnostic(Diagnostic.Create(
                        GenerateSpanMustBeValidPointer,
                        fieldSymbol.Locations.FirstOrDefault(),
                        fieldSymbol.Name));
                }

                if (fieldSymbol.TryGetAttributeWithType(generateSpanAttribute, out var attributeData) && fieldSymbol.ContainingType is { } containingType) {
                    string? explicitLengthMember = attributeData.ConstructorArguments is [{ Value: string lengthName }]
                        ? lengthName
                        : null;

                    bool isAutoLength = attributeData.ConstructorArguments is [{ Value: int fixedLength }] && fixedLength == 0;

                    if (explicitLengthMember is not null) {
                        if (IsSimpleMemberPath(explicitLengthMember) && !containingType.GetMembers(explicitLengthMember).Any(m => m is IFieldSymbol or IPropertySymbol)) {
                            context.ReportDiagnostic(Diagnostic.Create(
                                GenerateSpanLengthFieldNotFound,
                                attributeData.ApplicationSyntaxReference?.GetSyntax().GetLocation()
                                    ?? fieldSymbol.Locations.FirstOrDefault(),
                                explicitLengthMember,
                                fieldSymbol.Name));
                        }
                    } else if (isAutoLength) {
                        if (!containingType.TryResolveAutoLengthName(fieldSymbol.Name, out string expectedLengthMember)) {
                            context.ReportDiagnostic(Diagnostic.Create(
                                GenerateSpanLengthFieldNotFound,
                                attributeData.ApplicationSyntaxReference?.GetSyntax().GetLocation()
                                    ?? fieldSymbol.Locations.FirstOrDefault(),
                                expectedLengthMember,
                                fieldSymbol.Name));
                        }
                    }
                }
            },
                SymbolKind.Field);
        });
    }

    private static bool IsSimpleMemberPath(string value) {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        foreach (string part in value.Split('.')) {
            if (part.Length == 0 || !SyntaxFacts.IsValidIdentifier(part))
                return false;
        }

        return true;
    }
}
