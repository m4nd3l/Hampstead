using System.Numerics;
using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Parser.Ast.Expressions;

namespace Hampstead.Core.Parser;

public class ExpressionsParser : ParserFunctionalities {
    public ExpressionsParser(Parser parser) : base (parser) { }
    
    public Expression parseExpression(BindingPower bindingPower) {
        TokenType type = get;

        if (!parser.nudHandlers.TryGetValue(type, out Parser.NudHandler? nudHandler)) {
            parser.diagnostics.add(currentLocation, DiagnosticDescriptor.UnexpectedToken, [$"{get}"], filePath: parser.source.path);
            return new InvalidExpression();
        }

        Expression left = nudHandler.Invoke();

        while (parser.ledHandlers.TryGetValue(get, out Parser.LedHandler? handler) && parser.bindingPowerLookup.TryGetValue(get, out BindingPower power) && power > bindingPower)
            left = handler.Invoke(left, power);
        
        return left;
    }
    
    public Expression parseGroupedExpression() {
        advance();
        Expression expression = parseExpression(BindingPower.Default);
        expect(TokenType.CloseParenthesis);
        return expression;
    }

    public Expression parsePrimaryExpression() 
        => get switch {
            TokenType.IntegerLiteral       => new IntegerExpression { value = (BigInteger) (advance().value ?? BigInteger.Zero) },
            TokenType.FloatingPointLiteral => new FloatingPointExpression { value = (double) (advance().value ?? 0.0) },
            TokenType.StringLiteral        => new StringExpression { value = advance().value?.ToString() ?? "" },
            TokenType.Identifier           => new SymbolExpression { value = advance().value?.ToString() ?? "" },
            _                              => throw new ArgumentException($"Cannot create primary expression from {get}")
        };

    public Expression parseBinaryExpression(Expression left, BindingPower bindingPower) {
        Token @operator = advance();
        Expression right = parseExpression(bindingPower);

        return new BinaryExpression { left = left, @operator = @operator, right = right };
    }

    public Expression parsePrefixExpression() {
        Token @operator = advance();
        Expression expression = parseExpression(BindingPower.Unary);
        return new PrefixExpression { @operator = @operator, expression = expression };
    }

    public Expression parseAssignmentExpression(Expression left, BindingPower bindingPower) {
        Token @operator = advance();
        Expression right = parseExpression(bindingPower);
        return new AssignmentExpression { assigne = left, @operator = @operator, newValue = right };
    }
}
