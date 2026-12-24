using Hampstead.Core.Parser.Ast;

namespace Hampstead.Core.Parser;

public class StatementsParser {
    private Parser parser { get; }

    public StatementsParser(Parser parser) => this.parser = parser;

    public Statement parseStatement() {
        throw new NotImplementedException("Statements parser not yet implemented");
    }
}
