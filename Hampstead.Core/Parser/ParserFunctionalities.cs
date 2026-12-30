using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Text;
using Type = Hampstead.Core.Parser.Ast.Type;

namespace Hampstead.Core.Parser;

public abstract class ParserFunctionalities {
    protected internal Parser parser { get; }

    public ParserFunctionalities(Parser parser) 
        => this.parser = parser;
    
    protected Statement parseStatement() => parser.parseStatement();
    protected Expression parseExpression(BindingPower bindingPower) => parser.parseExpression(bindingPower);
    protected Type parseType(BindingPower bindingPower) => parser.parseType(bindingPower);
    protected Token peek(int offset = 1) => parser.peek(offset);
    protected TokenType get => parser.get;
    protected Token getToken => parser.getToken;
    protected Token advance() => parser.advance();
    protected void advance(int amount) => parser.advance(amount);
    protected bool hasTokens() => parser.hasTokens();
    protected bool expect(TokenType type, out Token token, bool addDiagnostic = true, int advance = 1) => parser.expect(type, out token, addDiagnostic, advance);
    protected bool expect(TokenType type, bool addDiagnostic = true, int advance = 1) => expect(type, out Token _, addDiagnostic, advance);
    protected TextLocation currentLocation => parser.currentLocation;
}
