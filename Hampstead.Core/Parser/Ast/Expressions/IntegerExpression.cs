using System.Numerics;

namespace Hampstead.Core.Parser.Ast.Expressions;

public class IntegerExpression : Expression {
    public required BigInteger value { get; init;  }
}
