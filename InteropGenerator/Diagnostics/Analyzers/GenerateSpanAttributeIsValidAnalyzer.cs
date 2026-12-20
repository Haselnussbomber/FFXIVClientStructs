using System.Collections.Immutable;
using InteropGenerator.Extensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using static InteropGenerator.Diagnostics.DiagnosticDescriptors;

namespace InteropGenerator.Diagnostics.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class GenerateSpanAttributeIsValidAnalyzer : DiagnosticAnalyzer {

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [GenerateSpanMustBeValidPointer];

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

                // TODO: report when auto length field was not found
            },
                SymbolKind.Field);
        });
    }
}
