using System.Collections.Immutable;
using InteropGenerator.Extensions;
using Microsoft.CodeAnalysis;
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
                    string? expectedLengthMember = attributeData.ConstructorArguments switch {
                        [{ Value: string lengthName }] => lengthName,
                        [{ Value: int fixedLength }] when fixedLength == 0 => fieldSymbol.Name + "Count",
                        _ => null
                    };

                    if (expectedLengthMember is not null) {
                        bool exists = containingType.GetMembers(expectedLengthMember)
                            .Any(m => m is IFieldSymbol or IPropertySymbol);

                        if (!exists) {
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
}
