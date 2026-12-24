using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Parser.Ast.Statements;
using Hampstead.Core.Text;

namespace Hampstead.Core.Parser;

public class Parser {
    public TextSource source { get; }
    public DiagnosticBag diagnostics { get; }
    public List<Token> tokens { get; private set; }
    private StatementsParser statementsParser { get; set; }
    private ExpressionsParser expressionsParser { get; set; }
    private int position { get; set; }
    private int start { get; set; }

    public Parser(TextSource source) {
        this.source = source;
        diagnostics = new DiagnosticBag();
    }

    public BlockStatement parse(List<Token> toParse) {
        tokens = toParse;
        statementsParser = new StatementsParser(this);
        expressionsParser = new ExpressionsParser(this);
        position = 0;
        start = 0;

        List<Statement> statements = [];

        while (hasTokens()) 
            statements.Add(parseStatement());
        
        return new BlockStatement { statements = statements };
    }


    protected Statement parseStatement() => statementsParser.parseStatement();
    protected Expression parseExpression() => expressionsParser.parseExpression();
    protected Token? peek(int offset = 1) {
        int index = position + offset;

        return index >= 0 && index < tokens.Count
            ? tokens[index]
            : null;
    }
    protected TokenType? get => getToken?.type;
    protected Token? getToken => peek(0);
    protected void advance() => advance(1);
    protected void advance(int amount) => position += amount;
    protected bool hasTokens() => position < tokens.Count && get != TokenType.Eof;
    protected bool expect(TokenType type, out Token? token) {
        token = getToken;
        return token?.type == type;
    } 
}
