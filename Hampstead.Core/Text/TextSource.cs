using Hampstead.Core.Exceptions;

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
    
    public TextSource(string? path, string? code) {
        AllArgumentsNullException.throwIfNull(("path", path), ("code", code));
        this.path = path;
        if (path is null) this.code = code ?? throw new AllArgumentsNullException("path", "code");
        else this.code = File.ReadAllText(path ?? throw new AllArgumentsNullException("path", "code"));
        
        
    }
    
    public string getText(TextSpan span)
        => code.Substring(span.start, span.length);
    
    public string getText(TextLine line)
        => code.Substring(line.start, line.length);
    
    public IReadOnlyList<TextLine> getLines() => lines.AsReadOnly();
}
