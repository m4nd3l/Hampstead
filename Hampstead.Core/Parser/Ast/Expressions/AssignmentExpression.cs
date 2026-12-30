using Hampstead.Core.Lexer;

namespace Hampstead.Core.Parser.Ast.Expressions;

public class AssignmentExpression : Expression {
    public required Expression assigne { get; init; }
    public required Token @operator { get; init; }
    public required Expression newValue { get; init; }
}
