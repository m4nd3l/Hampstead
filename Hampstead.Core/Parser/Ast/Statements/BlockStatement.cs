namespace Hampstead.Core.Parser.Ast.Statements;

public class BlockStatement : Statement {
    public required List<Statement> statements { get; init; }
}
