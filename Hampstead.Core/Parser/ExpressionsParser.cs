using Hampstead.Core.Parser.Ast;

namespace Hampstead.Core.Parser;

public class ExpressionsParser {
    private Parser parser { get; }

    public ExpressionsParser(Parser parser) => this.parser = parser;

    public Expression parseExpression() {
        throw new NotImplementedException("Expressions parser not yet implemented");
    }
}
