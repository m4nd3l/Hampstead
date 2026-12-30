namespace Hampstead.Core.Parser.Ast.Types;

public class ArrayType : Type {
    public required Type underlyingType { get; init; }
    public required int rank { get; init; }
}
