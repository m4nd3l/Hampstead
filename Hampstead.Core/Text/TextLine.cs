namespace Hampstead.Core.Text;

public class TextLine : Text {
    public TextSource source { get; }
    public LineEndingTypes lineEnding { get; }
    public int lineEndingLength => getLength();
    public int totalLength => length + lineEndingLength;

    public TextLine(TextSource source, int start, int length, LineEndingTypes lineEnding) {
        this.source = source;
        this.start = start;
        this.length = length;
        this.lineEnding = lineEnding;
    }
    
    public string getValueIncludingLineEndings()
        => $"{source[this]}{getEnding() ?? ""}";
    
    public int getLength()
        => lineEnding switch { LineEndingTypes.CRLF => 2, _ => 1 };
    
    public LineEndingTypes? getLength(string ending)
        => ending switch {
            "\n"     => LineEndingTypes.LF,
            "\r"     => LineEndingTypes.CR,
            "\r\n"   => LineEndingTypes.CRLF,
            "\u0085" => LineEndingTypes.NEL,
            "\u2028" => LineEndingTypes.LS,
            "\u2029" => LineEndingTypes.PS,
            _        => null
        };
    
    public string? getEnding()
        => lineEnding switch {
            LineEndingTypes.LF   => "\n",
            LineEndingTypes.CR   => "\r",
            LineEndingTypes.CRLF => "\r\n",
            LineEndingTypes.NEL  => "\u0085",
            LineEndingTypes.LS   => "\u2028",
            LineEndingTypes.PS   => "\u2029",
            _                    => null
        };
    
    public static bool operator ==(TextLine left, TextLine right)
        => left.Equals(right);
    public static bool operator !=(TextLine left, TextLine right)
        => !left.Equals(right);

    private bool equals(TextLine other) => source.Equals(other.source) && start == other.start && length == other.length && lineEnding == other.lineEnding;
    public override int GetHashCode() => HashCode.Combine(source, start, length, (int) lineEnding);
    public override bool Equals(object? obj) {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && equals((TextLine)obj);
    }
}
