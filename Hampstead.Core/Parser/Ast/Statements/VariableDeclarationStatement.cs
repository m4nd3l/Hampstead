namespace Hampstead.Core.Parser.Ast.Statements;

public enum VariableModifiers { Const, Readonly, None }

public class VariableDeclarationStatement : Statement {
    public required VariableModifiers modifier { get; init; }
    public required string identifier { get; init; }
    public required bool inferredType { get; init; }
    public required Type? type { get; init; }
    public required bool initialized  { get; init; }
    public required Expression? value { get; init; }
    
}
