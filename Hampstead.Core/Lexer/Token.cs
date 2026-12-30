using Hampstead.Core.Text;

namespace Hampstead.Core.Lexer;

public class Token {
    public TokenType type { get; }
    public TextSpan span { get; }
    public string code { get; }
    public object? value { get; }
    
    public Token(TokenType type, TextSpan span, TextSource source, object? value = null) {
        this.type = type;
        this.span = span;
        this.value = value;
        code = source[span];
    }

    public override string ToString() => $"{type}(\'{code}\'{(value is not null ? $", {value}" : "")})";
}
