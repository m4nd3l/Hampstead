using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Parser.Ast.Statements;
using Hampstead.Core.Parser.Ast.Types;
using Type = Hampstead.Core.Parser.Ast.Type;

namespace Hampstead.Core.Parser;

public class StatementsParser : ParserFunctionalities {
    public StatementsParser(Parser parser) : base (parser) { }

    public Statement parseStatement() {
        if (parser.statementHandlers.TryGetValue(get, out Parser.StatementHandler? handler))
            return handler.Invoke();

        Expression expression = parseExpression(BindingPower.Default);
        expect(TokenType.Semicolon);
        return new ExpressionStatement { expression = expression };
    }

    public Statement parseBlockStatement() {
        expect(TokenType.OpenBrace);
        List<Statement> statements = [];
        while (get != TokenType.CloseBrace && get != TokenType.Eof)
            statements.Add(parseStatement());

        expect(TokenType.CloseBrace);
        return new BlockStatement { statements = statements };
    }

    public Statement parseVariableDeclaration() {
        if (get is TokenType.Identifier && peek().type is not (TokenType.Colon or TokenType.ColonEquals)) {
            Expression assignment = parseExpression(BindingPower.Default);
            expect(TokenType.Semicolon);
            return new ExpressionStatement { expression = assignment };
        }
        
        VariableModifiers modifier = get switch {
            TokenType.Const => VariableModifiers.Const,
            TokenType.Readonly => VariableModifiers.Readonly,
            _ => VariableModifiers.None
        };

        if (get is TokenType.Const or TokenType.Readonly) advance();

        expect(TokenType.Identifier, out Token identifierToken);
        string identifier = (string) (identifierToken.value ?? "");
        
        bool inferredType = get is TokenType.ColonEquals;

        Type? type = null;

        if (!inferredType) {
            expect(TokenType.Colon);

            type = parseType(BindingPower.Default);

            if (get is TokenType.Semicolon) {
                advance();
                return new VariableDeclarationStatement { identifier = identifier, inferredType = inferredType, type = type, modifier = modifier, initialized = false, value = null};
            }

            expect(TokenType.Equals);
        } else advance();
        
        Expression expression = parseExpression(BindingPower.Default);
        expect(TokenType.Semicolon);
        return new VariableDeclarationStatement { modifier = modifier, identifier = identifier, inferredType = inferredType, type = type, initialized = true, value = expression };
    }

    public Statement parseIfStatement() {
        expect(TokenType.If);
        
        bool parenthesis = get is TokenType.OpenParenthesis;
        if (parenthesis) expect(TokenType.OpenParenthesis);
        Expression condition = parseExpression(BindingPower.Default);
        if (parenthesis) expect(TokenType.CloseParenthesis);
        
        Statement code = parenthesis ? parseStatement() : parseBlockStatement();

        List<(Expression, Statement)> elifs = [];

        while (get is TokenType.Elif || get is TokenType.Else && peek().type is TokenType.If) {
            if (get is TokenType.Elif) expect(TokenType.Elif);
            else {
                expect(TokenType.Else);
                expect(TokenType.If);
            }
            
            bool elifParenthesis = get is TokenType.OpenParenthesis;
            if (elifParenthesis) expect(TokenType.OpenParenthesis);
            Expression elifCondition = parseExpression(BindingPower.Default);
            if (elifParenthesis) expect(TokenType.CloseParenthesis);
            
            Statement elifCode = elifParenthesis ? parseStatement() : parseBlockStatement();
            elifs.Add((elifCondition, elifCode));
        }
        
        bool @else = get is TokenType.Else;
        if (@else) expect(TokenType.Else);
        Statement elseCode = @else ? parseStatement() : new MeaninglessStatements.EmptyStatement();
        
        return new IfStatement { condition = condition, code = code, elifs = elifs, elseCode = elseCode };
    }
}
