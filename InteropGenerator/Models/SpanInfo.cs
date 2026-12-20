namespace InteropGenerator.Models;

internal sealed record SpanInfo(
    string BackingFieldName,
    string Type,
    string Length) {
    public string PropertyName => BackingFieldName + "Span";
}
