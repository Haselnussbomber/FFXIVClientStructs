using InteropGenerator.Diagnostics.Analyzers;
using InteropGenerator.Tests.Helpers;
using Xunit;

namespace InteropGenerator.Tests.Analyzer;

public class GenerateSpanAttributeIsValidAnalyzerTests {
    [Fact]
    public async Task GenerateSpanAttributeIntIsValid_NoWarn() {
        const string code = """
                            using System.Runtime.InteropServices;

                            [StructLayout(LayoutKind.Explicit, Size=8)]
                            [GenerateInterop]
                            public unsafe partial struct TestStruct
                            {
                                [FieldOffset(0), GenerateSpan(2)] public NestedStruct* TestField;
                                
                                public struct NestedStruct { }
                            }
                            """;
        await AnalyzerVerifier<GenerateSpanAttributeIsValidAnalyzer>.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task GenerateSpanAttributeStringIsValid_NoWarn() {
        const string code = """
                            using System.Runtime.InteropServices;

                            [StructLayout(LayoutKind.Explicit, Size=16)]
                            [GenerateInterop]
                            public unsafe partial struct TestStruct
                            {
                                [FieldOffset(0), GenerateSpan(nameof(TestFieldCount))] public NestedStruct* TestField;
                                [FieldOffset(8)] public int TestFieldCount;
                                
                                public struct NestedStruct { }
                            }
                            """;
        await AnalyzerVerifier<GenerateSpanAttributeIsValidAnalyzer>.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task GenerateSpanAttributeNoPtrType_Warn() {
        const string code = """
                            using System.Runtime.InteropServices;
                            
                            [StructLayout(LayoutKind.Explicit, Size=8)]
                            [GenerateInterop]
                            public unsafe partial struct TestStruct
                            {
                                [FieldOffset(0), GenerateSpan(2)] public int {|CSIG0501:TestField|};
                            }
                            """;
        await AnalyzerVerifier<GenerateSpanAttributeIsValidAnalyzer>.VerifyAnalyzerAsync(code);
    }

    [Fact]
    public async Task GenerateSpanAttributeVoidPtrType_Warn() {
        const string code = """
                            using System.Runtime.InteropServices;
                            
                            [StructLayout(LayoutKind.Explicit, Size=8)]
                            [GenerateInterop]
                            public unsafe partial struct TestStruct
                            {
                                [FieldOffset(0), GenerateSpan(2)] public void* {|CSIG0501:TestField|};
                            }
                            """;
        await AnalyzerVerifier<GenerateSpanAttributeIsValidAnalyzer>.VerifyAnalyzerAsync(code);
    }
}
