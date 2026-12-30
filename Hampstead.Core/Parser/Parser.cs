using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Text;
using Type = Hampstead.Core.Parser.Ast.Type;

namespace Hampstead.Core.Parser;

public class Parser {
    public TextSource source { get; }
    public DiagnosticBag diagnostics { get; }
    public Dictionary<TokenType, StatementHandler> statementHandlers { get; }
    public Dictionary<TokenType, NudHandler> nudHandlers { get; }
    public Dictionary<TokenType, LedHandler> ledHandlers { get; }
    public Dictionary<TokenType, BindingPower> bindingPowerLookup { get; }
    public Dictionary<TokenType, TypeNudHandler> typeNudHandlers { get; }
    public Dictionary<TokenType, TypeLedHandler> typeLedHandlers { get; }
    public Dictionary<TokenType, BindingPower> typeBindingPowerLookup { get; }
    public List<Token> tokens { get; private set; }
    private StatementsParser statementsParser { get; set; }
    private ExpressionsParser expressionsParser { get; set; }
    private TypeParser typeParser { get; set; }
    private int position { get; set; }

    public Parser(TextSource source) {
        this.source = source;
        diagnostics = new DiagnosticBag();
        
        statementHandlers = new Dictionary<TokenType, StatementHandler>();
        nudHandlers = new Dictionary<TokenType, NudHandler>();
        ledHandlers = new Dictionary<TokenType, LedHandler>();
        bindingPowerLookup = new Dictionary<TokenType, BindingPower>();
        
        typeNudHandlers = new Dictionary<TokenType, TypeNudHandler>();
        typeLedHandlers = new Dictionary<TokenType, TypeLedHandler>();
        typeBindingPowerLookup = new Dictionary<TokenType, BindingPower>();
        
        statementsParser = new StatementsParser(this);
        expressionsParser = new ExpressionsParser(this);
        typeParser = new TypeParser(this);
        
        createHandlersAndLookups();
        createTypeHandlersAndLookups();
    }

    public Ast.Ast parse(List<Token> toParse) {
        tokens = [.. toParse.Where(token => token.type != TokenType.Whitespace && token.type != TokenType.SingleLineComment && token.type != TokenType.MultilineComment)];
        position = 0;

        List<Statement> statements = [];

        while (hasTokens()) 
            statements.Add(parseStatement());
        
        return new Ast.Ast { statements = statements };
    }


    protected internal Statement parseStatement() => statementsParser.parseStatement();
    protected internal Expression parseExpression(BindingPower bindingPower) => expressionsParser.parseExpression(bindingPower);
    protected internal Type parseType(BindingPower bindingPower) => typeParser.parseType(bindingPower);
    protected internal Token peek(int offset = 1) {
        int index = position + offset;

        return index >= 0 && index < tokens.Count
            ? tokens[index]
            : new Token(TokenType.Eof, new TextSpan(source.charCount - 1, 0), source);
    }
    protected internal TokenType get => getToken.type;
    protected internal Token getToken => peek(0);
    protected internal Token advance() => advance(1);
    protected internal Token advance(int amount) {
        Token token = getToken;
        position += amount;
        return token;
    }
    protected internal bool hasTokens() => position < tokens.Count && get != TokenType.Eof;
    protected internal bool expect(TokenType type, out Token token, bool addDiagnostic = true, int advance = 1) {
        token = this.advance(advance);
        if (token.type == type) return true;
        if (addDiagnostic) diagnostics.add(currentLocation, DiagnosticDescriptor.AnotherTokenExpected, [$"{type}", $"{peek(-1).type}"], filePath: source.path);
        return false;
    }
    protected internal TextLocation currentLocation => source.getLocation(getToken.span);

    private void createHandlersAndLookups() {
        led(TokenType.LogicalAnd, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.And, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.LogicalOr, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.Or, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.LogicalNot, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.Not, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.Range, BindingPower.Logical, expressionsParser.parseBinaryExpression);
        led(TokenType.InclusiveRange, BindingPower.Logical, expressionsParser.parseBinaryExpression);

        led(TokenType.LessThan, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        led(TokenType.LessThanOrEqual, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        led(TokenType.GreaterThan, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        led(TokenType.GreaterThanOrEqual, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        led(TokenType.EqualsEquals, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        led(TokenType.NotEquals, BindingPower.Relational, expressionsParser.parseBinaryExpression);
        
        led(TokenType.Plus, BindingPower.Additive, expressionsParser.parseBinaryExpression);
        led(TokenType.Minus, BindingPower.Additive, expressionsParser.parseBinaryExpression);
        
        led(TokenType.Star, BindingPower.Multiplicative, expressionsParser.parseBinaryExpression);
        led(TokenType.Slash, BindingPower.Multiplicative, expressionsParser.parseBinaryExpression);
        led(TokenType.Percent, BindingPower.Multiplicative, expressionsParser.parseBinaryExpression);
        
        led(TokenType.Power, BindingPower.Exponential, expressionsParser.parseBinaryExpression);
        
        led(TokenType.Equals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.PlusEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.MinusEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.StarEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.SlashEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.PercentEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        led(TokenType.PowerEquals, BindingPower.Assignment, expressionsParser.parseAssignmentExpression);
        
        nud(TokenType.IntegerLiteral, expressionsParser.parsePrimaryExpression);
        nud(TokenType.FloatingPointLiteral, expressionsParser.parsePrimaryExpression);
        nud(TokenType.StringLiteral, expressionsParser.parsePrimaryExpression);
        nud(TokenType.Identifier, expressionsParser.parsePrimaryExpression);
        
        nud(TokenType.OpenParenthesis, expressionsParser.parseGroupedExpression);
        
        nud(TokenType.Minus, expressionsParser.parsePrefixExpression);
        nud(TokenType.Plus, expressionsParser.parsePrefixExpression);
        
        statement(TokenType.OpenBrace, statementsParser.parseBlockStatement);
        statement(TokenType.Const, statementsParser.parseVariableDeclaration);
        statement(TokenType.Readonly, statementsParser.parseVariableDeclaration);
        statement(TokenType.Identifier, statementsParser.parseVariableDeclaration);
        statement(TokenType.If, statementsParser.parseIfStatement);
    }

    private void createTypeHandlersAndLookups() {
        typeNud(TokenType.Identifier, typeParser.parseSymbolType);
        typeNud(TokenType.Identifier, typeParser.parseSymbolType);
        typeNud(TokenType.I8, typeParser.parsePrimitiveType);
        typeNud(TokenType.Byte, typeParser.parsePrimitiveType);
        typeNud(TokenType.I16, typeParser.parsePrimitiveType);
        typeNud(TokenType.Short, typeParser.parsePrimitiveType);
        typeNud(TokenType.I32, typeParser.parsePrimitiveType);
        typeNud(TokenType.Int, typeParser.parsePrimitiveType);
        typeNud(TokenType.I64, typeParser.parsePrimitiveType);
        typeNud(TokenType.Long, typeParser.parsePrimitiveType);
        typeNud(TokenType.U8, typeParser.parsePrimitiveType);
        typeNud(TokenType.UByte, typeParser.parsePrimitiveType);
        typeNud(TokenType.U16, typeParser.parsePrimitiveType);
        typeNud(TokenType.UShort, typeParser.parsePrimitiveType);
        typeNud(TokenType.U32, typeParser.parsePrimitiveType);
        typeNud(TokenType.UInt, typeParser.parsePrimitiveType);
        typeNud(TokenType.U64, typeParser.parsePrimitiveType);
        typeNud(TokenType.ULong, typeParser.parsePrimitiveType);
        typeNud(TokenType.F32, typeParser.parsePrimitiveType);
        typeNud(TokenType.Float, typeParser.parsePrimitiveType);
        typeNud(TokenType.F64, typeParser.parsePrimitiveType);
        typeNud(TokenType.Double, typeParser.parsePrimitiveType);
        typeNud(TokenType.Bool, typeParser.parsePrimitiveType);
        typeNud(TokenType.Char, typeParser.parsePrimitiveType);
        typeNud(TokenType.String, typeParser.parsePrimitiveType);
        typeLed(TokenType.OpenBracket, BindingPower.Default, typeParser.parseArrayType);
    }
    
    public delegate Statement StatementHandler();

    private void statement(TokenType type, StatementHandler handler) {
        bindingPowerLookup[type] = BindingPower.Default;
        statementHandlers[type] = handler;
    }
    public delegate Expression LedHandler(Expression left, BindingPower bindingPower);

    private void led(TokenType type, BindingPower bindingPower, LedHandler handler) {
        bindingPowerLookup[type] = bindingPower;
        ledHandlers[type] = handler;
    }

    public delegate Expression NudHandler();

    private void nud(TokenType type, NudHandler handler) 
        => nudHandlers[type] = handler;
    
    public delegate Type TypeLedHandler(Type left, BindingPower bindingPower);
    private void typeLed(TokenType type, BindingPower bindingPower, TypeLedHandler handler) {
        typeBindingPowerLookup[type] = bindingPower;
        typeLedHandlers[type] = handler;
    }
    
    public delegate Type TypeNudHandler();
    private void typeNud(TokenType type, TypeNudHandler handler) 
        => typeNudHandlers[type] = handler;
}
