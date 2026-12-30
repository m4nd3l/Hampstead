using Hampstead.Core.Lexer;

namespace Hampstead.Core.Parser.Ast.Expressions;

public class PrefixExpression : Expression {
    public required Token @operator { get; init; }
    public required Expression expression { get; init; }
}
