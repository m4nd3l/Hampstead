using Hampstead.Core.Exceptions;
using Hampstead.Core.Primitives;

namespace Hampstead.Core.Text;

public class TextSpan : Text {
    public UInt end => start + length;
    public bool isBlank => length == 0;
    
    public TextSpan(UInt start, UInt? length = null, UInt? end = null) {
        AllArgumentsNullException.throwIfNull(("length", length), ("end", end));
        this.start = start;
        if (length is not null)   this.length = length.Value;
        else if (end is not null) this.length = end.Value - start;
        else                      throw new AllArgumentsNullException("length", "end");
    }

    public bool contains(TextSpan span) => span.start >= start && end <= span.end;
    public bool contains(UInt position) => position >= start && position <= end;
    public bool overlap(TextSpan span)  => start <= span.end && span.start <= end;
    public TextSpan? intersection(TextSpan other) {
        UInt intersectionStart = Math.Max(start, other.start);
        UInt intersectionEnd = Math.Min(end, other.end);
        
        return intersectionStart > intersectionEnd ? null : new TextSpan(intersectionStart, intersectionEnd - intersectionStart + 1);
    }

    public static bool operator ==(TextSpan left, TextSpan right)
        => left.Equals(right);
    public static bool operator !=(TextSpan left, TextSpan right)
        => !left.Equals(right);
    
    public override string ToString() => $"TextSpan({start}..{end}, {length} chars)";
    public override bool Equals(object? obj) {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && equals((TextSpan) obj);
    }
}
