namespace Hampstead.Core.Lexer;

public class Context {
    public ContextType type { get; }
    public int braceDepth { get; set; }

    public Context(ContextType type, int braceDepth = 0) {
        this.type = type;
        this.braceDepth = braceDepth;
    }
}
