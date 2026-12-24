namespace Hampstead.Core.Text;

public class TextSource {
    public string code { get; }
    public string? path { get; }
    private List<TextLine> lines => field ??= [];
    
    public int charCount => code.Length;
    public int linesCount => lines.Count;
    public TextLine this[int i] => lines[i];
    public string this[TextSpan span] => getText(span);
    public string this[TextLine line, bool includeLineEnding = false] => includeLineEnding ? $"{this[line]}{line.getEnding() ?? string.Empty}" : getText(line);
    public IReadOnlyList<TextLine> linesList => lines.AsReadOnly(); 
    
    public TextSource(string code, string? path = null) {
        this.path = path;
        this.code = code;

        parseLines();
    }

    public static TextSource fromFile(string path) => new(File.ReadAllText(path), path);
    
    public void parseLines() {
        int lineStart = 0;

        for (int position = 0; position < charCount; position++) {
            LineEndingTypes ending = getEnding(position);

            if (ending == LineEndingTypes.None)
                continue;
            
            lines.Add(new TextLine(this, ending, lineStart, position - lineStart));

            if (ending == LineEndingTypes.CRLF)
                position++;

            lineStart = position + 1;
        }
        lines.Add(new TextLine(
            this,
            LineEndingTypes.None,
            lineStart,
            charCount - lineStart
        ));
    }

    public int getLineIndex(int position) {
        if (position < 0 || position > charCount)
            throw new ArgumentOutOfRangeException(nameof(position));

        int low = 0;
        int high = lines.Count - 1;

        while (low <= high) {
            int mid = low + (high - low) / 2;

            int start = lines[mid].start;

            if (position == start)
                return mid;

            if (position < start) high = mid - 1;
            else low = mid + 1;
        }

        return high;
    }
    
    public TextLocation getLocation(TextSpan span) {
        int start = span.start;
        int length = span.length;

        if (start < 0 || start > charCount ||
            length < 0 || length > charCount - start)
            return TextLocation.createUnknown(this, span);

        int end = start + length;

        int startLine = getLineIndex(start);
        int endLine = getLineIndex(end);

        int startColumn = start - (int) lines[startLine].start;
        int endColumn = end - (int) lines[endLine].start;

        return new TextLocation(this, span, startLine, startColumn, endLine, endColumn);
    }
    
    public string getText(TextSpan span)
        => code.Substring(span.start, span.length);
    
    public string getText(TextLine line)
        => code.Substring(line.start, line.length);
    
    private LineEndingTypes getEnding(int position) 
        => position >= charCount ? LineEndingTypes.None : code[position] switch {
            '\n'     => LineEndingTypes.LF,
            '\r'     => position + 1 < charCount && code[position + 1] == '\n' ? LineEndingTypes.CRLF : LineEndingTypes.CR,
            '\u0085' => LineEndingTypes.NEL,
            '\u2028' => LineEndingTypes.LS,
            '\u2029' => LineEndingTypes.PS,
            _        => LineEndingTypes.None
        };
}
