using Hampstead.Core.Primitives;

namespace Hampstead.Core.Text;

public readonly struct TextSpan(UInt start, UInt length) : IEquatable<TextSpan> {
    public UInt start { get; } = start;
    public UInt length { get; } = length;

    public UInt end => start + length;
    public bool isBlank => length == 0;

    public static TextSpan fromBounds(UInt start, UInt end) => new TextSpan(start, end - start);
    
    public bool contains(TextSpan span)
        => span.start >= start && span.end <= end;

    public bool contains(UInt position)
        => position >= start && position < end;

    public bool overlap(TextSpan span)
        => start < end && span.start < span.end
                       && start < span.end && span.start < end;
    public TextSpan? intersection(TextSpan other) {
        UInt intersectionStart = Math.Max(start, other.start);
        UInt intersectionEnd = Math.Min(end, other.end);

        return intersectionStart >= intersectionEnd
            ? null
            : new TextSpan(
                intersectionStart,
                intersectionEnd - intersectionStart
            );
    }

    public override string ToString() => $"TextSpan({start}..{end}, {length} chars)";
    public bool Equals(TextSpan other)
        => start == other.start 
           && length == other.length;

    public override bool Equals(object? obj)
        => obj is TextSpan other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(start, length);

    public static bool operator ==(TextSpan left, TextSpan right)
        => left.Equals((object?) right);

    public static bool operator !=(TextSpan left, TextSpan right)
        => !left.Equals((object?) right);
}
