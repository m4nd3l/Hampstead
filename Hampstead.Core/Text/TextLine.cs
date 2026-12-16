using Hampstead.Core.Primitives;

namespace Hampstead.Core.Text;

public class TextLine : IEquatable<TextLine> {
    public TextSource source { get; }
    public TextSpan span { get; }
    public LineEndingTypes lineEnding { get; }
    
    public UInt start => span.start;
    public UInt length => span.length;
    public int lineEndingLength => getLength();
    public int totalLength => span.length + lineEndingLength;

    public TextLine(TextSource source, LineEndingTypes lineEnding, UInt start, UInt length) {
        this.source     = source;
        span            = new TextSpan(start, length);
        this.lineEnding = lineEnding;
    }
    
    public string getValueIncludingLineEndings()
        => $"{source[this]}{getEnding() ?? ""}";
    
    public int getLength()
        => lineEnding switch { LineEndingTypes.CRLF => 2, LineEndingTypes.None => 0, _ => 1 };
    
    public static LineEndingTypes getLength(string ending)
        => ending switch {
            "\n"     => LineEndingTypes.LF,
            "\r"     => LineEndingTypes.CR,
            "\r\n"   => LineEndingTypes.CRLF,
            "\u0085" => LineEndingTypes.NEL,
            "\u2028" => LineEndingTypes.LS,
            "\u2029" => LineEndingTypes.PS,
            _        => LineEndingTypes.None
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

    public override string ToString() => $"TextLine({span.start}..{span.end}, {span.end} chars + \"{getEnding() ?? ""}\")";

    public bool Equals(TextLine? other)
        => other is not null 
           && source.Equals(other.source) 
           && span == other.span 
           && lineEnding.Equals(other.lineEnding);

    public override bool Equals(object? obj)
        => obj is TextLine other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(source, span, lineEnding);

    public static bool operator ==(TextLine left, TextLine right)
        => left.Equals((object?) right);

    public static bool operator !=(TextLine left, TextLine right)
        => !left.Equals((object?) right);
}
