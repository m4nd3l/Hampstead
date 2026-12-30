namespace Hampstead.Core.Parser.Ast.Statements;

public class IfStatement : Statement {
    public required Expression condition { get; init; }
    public required Statement code { get; init; }
    public required List<(Expression, Statement)> elifs { get; init; }
    public required Statement elseCode { get; init; }
}
