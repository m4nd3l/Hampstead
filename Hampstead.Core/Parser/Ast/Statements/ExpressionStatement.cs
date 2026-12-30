namespace Hampstead.Core.Parser.Ast.Statements;

public class ExpressionStatement : Statement {
    public required Expression expression { get; init; }
}
