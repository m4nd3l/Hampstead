using Hampstead.Core.Primitives;

namespace Hampstead.Core.Text;

public class TextLocation : IEquatable<TextLocation> {
    public TextSource source { get; }
    public TextSpan span { get; }
    public UInt startLine { get; }
    public UInt startColumn { get; }
    public UInt endLine { get; }
    public UInt endColumn { get; }
    public bool unknown { get; }

    public static TextLocation createUnknown(TextSource source, TextSpan span) => new(source, span, 0,0, 0, 0, true);
    public TextLocation(TextSource source, TextSpan span, UInt startLine, UInt startColumn, UInt endLine, UInt endColumn, bool unknown = false) {
        this.source = source;
        this.span = span;
        this.startLine = startLine;
        this.startColumn = startColumn;
        this.endLine = endLine;
        this.endColumn = endColumn;
        this.unknown = unknown;
    }
    
    public override string ToString() => $"TextLocation({startLine}:{startColumn} to {endLine}:{endColumn} in {span})";

    public bool Equals(TextLocation? other)
        => other is not null 
           && source.Equals(other.source) 
           && span == other.span 
           && startLine == other.startLine 
           && startColumn == other.startColumn 
           && endLine == other.endLine 
           && endColumn == other.endColumn;

    public override bool Equals(object? obj)
        => obj is TextLocation other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(source, span, startLine, startColumn, endLine, endColumn);

    public static bool operator ==(TextLocation left, TextLocation right)
        => left.Equals((object?) right);

    public static bool operator !=(TextLocation left, TextLocation right)
        => !left.Equals((object?) right);
}
