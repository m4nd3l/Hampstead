namespace Hampstead.Core.Parser.Ast.Types;

public class NestedSymbolType : Type {
    public required List<SymbolType> symbols { get; init; }
}
