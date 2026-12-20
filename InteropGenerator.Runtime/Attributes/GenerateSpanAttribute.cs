namespace InteropGenerator.Runtime.Attributes;

/// <summary>
///     Interop Generator attribute marking the pointer for span generation.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class GenerateSpanAttribute : Attribute {
    public string Length { get; }

    public GenerateSpanAttribute(int fixedLength = 0) {
        Length = fixedLength == 0 ? string.Empty : fixedLength.ToString();
    }

    public GenerateSpanAttribute(string lengthName) {
        Length = lengthName;
    }
}
