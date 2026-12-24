using Hampstead.Core.Lexer;

namespace Hampstead.Core.Parser.Ast.Expressions;

public class BinaryExpression : Expression {
    public required Expression left { get; init; }
    public required Token @operator { get; init; }
    public required Expression right { get; init; }
}
