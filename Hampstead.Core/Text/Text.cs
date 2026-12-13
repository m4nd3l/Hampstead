using Hampstead.Core.Primitives;

namespace Hampstead.Core.Text;

public class Text {
    public UInt start { get; set; }
    public UInt length { get; set; }

    public static bool operator ==(Text left, Text right)
        => left.Equals(right);
    public static bool operator !=(Text left, Text right)
        => !left.Equals(right);

    protected bool equals(Text other) => start.Equals(other.start) && length.Equals(other.length);
    public override int GetHashCode() => HashCode.Combine(start, length);
    public override bool Equals(object? obj) {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && equals((Text) obj);
    }
}
