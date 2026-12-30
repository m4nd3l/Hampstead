using Hampstead.Core.Lexer;

namespace Hampstead.Core.Parser.Ast.Types;

public class PrimitiveType : Type {
    public required TokenType primitiveType { get; init; }
}
