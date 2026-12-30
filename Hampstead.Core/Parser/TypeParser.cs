using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast.Types;
using Type = Hampstead.Core.Parser.Ast.Type;

namespace Hampstead.Core.Parser;

public class TypeParser : ParserFunctionalities {
    public TypeParser(Parser parser) : base(parser) { }

    public Type parseType(BindingPower bindingPower) {
        TokenType type = get;

        if (!parser.typeNudHandlers.TryGetValue(type, out Parser.TypeNudHandler? nudHandler)) {
            parser.diagnostics.add(currentLocation, DiagnosticDescriptor.UnexpectedToken, [$"{get}"], filePath: parser.source.path);
            return new InvalidType();
        }

        Type left = nudHandler.Invoke();

        while (parser.typeLedHandlers.TryGetValue(get, out Parser.TypeLedHandler? handler) && parser.typeBindingPowerLookup.TryGetValue(get, out BindingPower power) && power > bindingPower)
            left = handler.Invoke(left, power);
        
        return left;
    }
    
    public Type parsePrimitiveType() {
        PrimitiveType main = new() { primitiveType = advance().type };
        
        parser.typeLedHandlers.TryGetValue(get, out Parser.TypeLedHandler? handler);
        parser.typeBindingPowerLookup.TryGetValue(get, out BindingPower power);
        return handler == null ? main : handler.Invoke(main, power);
    }

    public Type parseSymbolType() {
        List<SymbolType> types = [];
        
        expect(TokenType.Identifier, out Token firstToken);
        types.Add(new SymbolType { name = firstToken.value?.ToString() ?? "" });

        if (get is TokenType.Dot) 
            while (get is TokenType.Dot) {
                expect(TokenType.Dot);
                expect(TokenType.Identifier, out Token token);
                types.Add(new SymbolType { name = token.value?.ToString() ?? "" });
            }

        Type main = types.Count switch {
            0 => new InvalidType(), 
            1 => types[0], 
            _ => new NestedSymbolType { symbols = types }
        };
        
        parser.typeLedHandlers.TryGetValue(get, out Parser.TypeLedHandler? handler);
        parser.typeBindingPowerLookup.TryGetValue(get, out BindingPower power);
        return handler == null ? main : handler.Invoke(main, power);
    }
    
    public Type parseArrayType(Type left, BindingPower bindingPower) {
        List<int> ranks = [];

        while (get is TokenType.OpenBracket) {
            advance();
            int rank = 1;
            while (get is TokenType.Comma) {
                rank++;
                advance();
            }
            expect(TokenType.CloseBracket);
            ranks.Add(rank);
        }
        
        for (int i = ranks.Count - 1; i >= 0; i--) 
            left = new ArrayType { underlyingType = left, rank = ranks[i] };

        return left;
    }
}
