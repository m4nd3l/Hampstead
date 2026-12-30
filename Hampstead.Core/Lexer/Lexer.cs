using Hampstead.Core.Diagnostics;
using Hampstead.Core.Text;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Hampstead.Core.Lexer;

public class Lexer {
    public TextSource source { get; }
    public DiagnosticBag diagnostics { get; }
    private Stack<Context> contexts { get; }
    private Context currentContext => contexts.Peek();
    private int position { get; set; }
    private int start { get; set; }

    public Lexer(TextSource source) {
        this.source = source;
        diagnostics = new DiagnosticBag();
        contexts = new Stack<Context>();
    }

    public List<Token> lex() {
        position = 0;
        start = 0;

        diagnostics.clear();
        
        contexts.Clear();
        contexts.Push(new Context(ContextType.Normal));

        List<Token> tokens = [];

        Token token;

        do {
            token = lexToken();
            tokens.Add(token);
        } while (token.type != TokenType.Eof);

        return tokens;
    }

    private Token lexToken() {
        start = position;

        if (position < source.charCount)
            return currentContext.type switch {
                ContextType.Normal                 => lexNormal(),
                ContextType.InterpolatedString     => lexInterpolatedString(),
                ContextType.InterpolatedExpression => lexInterpolatedExpression(),
                _                                  => throw new InvalidOperationException()
            };
        
        if (currentContext.type == ContextType.Normal) return createToken(TokenType.Eof);
        diagnostics.add(
            source.getLocation(TextSpan.fromBounds(start, position)),
            currentContext.type == ContextType.InterpolatedString
                ? DiagnosticDescriptor.UnterminatedInterpolatedString
                : DiagnosticDescriptor.UnterminatedInterpolatedExpression, 
            filePath: source.path
        );

        while (contexts.Count > 1) contexts.Pop();

        return createToken(TokenType.Eof);
    }

    private Token lexNormal() {
        start = position;

        if (isDigit(get) || (get == '.' && isDigit(peek())))
            return lexNumber();
        
        switch (get) {
            case ' ' or '\t' or '\n' or '\r' or '\u0085' or '\u2028' or '\u2029': 
                advance(get is '\r' && peek() is '\n' ? 2 : 1);
                return createToken(TokenType.Whitespace);
            case '(': return createToken(TokenType.OpenParenthesis, action: advance);
            case ')': return createToken(TokenType.CloseParenthesis, action: advance);
            case '[': return createToken(TokenType.OpenBracket, action: advance);
            case ']': return createToken(TokenType.CloseBracket, action: advance);
            case '{': return createToken(TokenType.OpenBrace, action: advance);
            case '}': return createToken(TokenType.CloseBrace, action: advance);
            case ';': return createToken(TokenType.Semicolon, action: advance);
            case ',': return createToken(TokenType.Comma, action: advance);
            case '~': return createToken(TokenType.BitwiseNot, action: advance);
            case '"': return lexQuotedLiteral('"', TokenType.StringLiteral);
            case '\'': return lexQuotedLiteral('\'', TokenType.CharLiteral);
            case '$' when peek() == '"':
                contexts.Push(new Context(ContextType.InterpolatedString));
                return createToken(TokenType.InterpolatedStringStart, action: () => advance(2));
            case '+':
                return checkOperators(
                    ("++", TokenType.PlusPlus), 
                    ("+=", TokenType.PlusEquals), 
                    ("+", TokenType.Plus))!;
            case '-':
                return checkOperators(
                    ("--", TokenType.MinusMinus), 
                    ("-=", TokenType.MinusEquals), 
                    ("->", TokenType.ThinArrow), 
                    ("-", TokenType.Minus))!;
            case '*':
                return checkOperators(
                    ("**=", TokenType.PowerEquals), 
                    ("*=", TokenType.StarEquals), 
                    ("**", TokenType.Power), 
                    ("*", TokenType.Star))!;
            case '/' when peek() is '*':
                advance(2);

                while (position < source.charCount && !(get == '*' && peek() == '/'))
                    advance();

                if (position >= source.charCount)
                    diagnostics.add(source.getLocation(TextSpan.fromBounds(start, position)), DiagnosticDescriptor.UnterminatedComment, filePath: source.path);
                else
                    advance(2);

                return createToken(TokenType.MultilineComment);
            case '/' when peek() is not '/':
                return peek() is '='
                    ? createToken(TokenType.SlashEquals, action: () => advance(2))
                    : createToken(TokenType.Slash, action: advance);
            case '/':
                while (position < source.charCount) {
                    advance();
                    if (!isLineBreak(get)) continue;
                    break;
                }
                return createToken(TokenType.SingleLineComment);
            case '%':
                return checkOperators(
                    ("%=", TokenType.PercentEquals), 
                    ("%", TokenType.Percent))!;
            case '<':
                return checkOperators(
                    ("<<=", TokenType.LeftShiftEquals), 
                    ("<<", TokenType.LeftShift), 
                    ("<=", TokenType.LessThanOrEqual), 
                    ("<", TokenType.LessThan))!;
            case '>':
                return checkOperators(
                    (">>>=", TokenType.UnsignedRightShiftEquals),
                    (">>>", TokenType.UnsignedRightShift),
                    (">>=", TokenType.RightShiftEquals),
                    (">>", TokenType.RightShift),
                    (">=", TokenType.GreaterThanOrEqual),
                    (">", TokenType.GreaterThan))!;
            case '=':
                return checkOperators(
                    ("==", TokenType.EqualsEquals), 
                    ("=>", TokenType.FatArrow), 
                    ("=", TokenType.Equals))!;
            case '!':
                return checkOperators(
                    ("!=", TokenType.NotEquals), 
                    ("!", TokenType.LogicalNot))!;
            case '&':
                return checkOperators(
                    ("&&", TokenType.LogicalAnd), 
                    ("&=", TokenType.BitwiseAndEquals), 
                    ("&", TokenType.BitwiseAnd))!;
            case '|':
                return checkOperators(
                    ("||", TokenType.LogicalOr), 
                    ("|=", TokenType.BitwiseOrEquals), 
                    ("|>", TokenType.Pipeline), 
                    ("|", TokenType.BitwiseOr))!;
            case '^':
                return checkOperators(
                    ("^=", TokenType.BitwiseXorEquals), 
                    ("^", TokenType.BitwiseXor))!;
            case ':':
                return checkOperators(
                    (":=", TokenType.ColonEquals), 
                    (":", TokenType.Colon))!;
            case '.':
                return checkOperators(
                    ("..=", TokenType.InclusiveRange), 
                    ("..", TokenType.Range), 
                    (".", TokenType.Dot))!;
            case '?':
                return checkOperators(
                    ("??=", TokenType.NullCoalescingEquals), 
                    ("??", TokenType.NullCoalescing),
                    ("?.", TokenType.NullConditional),
                    ("?", TokenType.QuestionMark))!;
        }
        
        if (char.IsLetter(get) || get == '_' || get == '@')
            return lexIdentifier();
        
        advance();
        diagnostics.add(source.getLocation(TextSpan.fromBounds(start, position)), DiagnosticDescriptor.UnknownToken, [$"{peek(-1)}"], filePath: source.path);
        return createToken(TokenType.BadToken, peek(-1));
    }
    
    private Token lexInterpolatedString() {
        switch (get) {
            case '"':
                contexts.Pop();
                return createToken(TokenType.InterpolatedStringEnd, action: advance);
            case '{':
                contexts.Push(new Context(ContextType.InterpolatedExpression));
                return createToken(TokenType.OpenBrace, action: advance);
        }

        if (isLineBreak(get)) {
            diagnostics.add(source.getLocation(TextSpan.fromBounds(start, position)), DiagnosticDescriptor.UnterminatedInterpolatedString, filePath: source.path);
            contexts.Pop();
            return lexToken();
        }

        StringBuilder builder = new();

        while (position < source.charCount && get is not ('"' or '{') && !isLineBreak(get)) {
            switch (get) {
                case '\\':
                    builder.Append(readEscapeSequence(interpolated: true));
                    continue;
                case '}':
                    diagnostics.add(source.getLocation(TextSpan.fromBounds(position, position + 1)), DiagnosticDescriptor.UnexpectedInterpolationBrace, filePath: source.path);
                    break;
            }

            builder.Append(get);
            advance();
        }

        return createToken(TokenType.InterpolatedStringText, builder.ToString());
    }
    
    private Token lexInterpolatedExpression() {
        switch (get) {
            case '{':
                contexts.Push(new Context(ContextType.InterpolatedExpression));
                return createToken(TokenType.OpenBrace, action: advance);

            case '}':
                contexts.Pop();
                return createToken(TokenType.CloseBrace, action: advance);

            default: return lexNormal();
        }
    }
    
    private Token lexNumber() {
        int radix = 10;
        bool floatingPoint = false;
        bool invalid;
        
        if (get == '0') 
            radix = peek() switch {
                'b' or 'B' => 2,
                'o' or 'O' => 8,
                'x' or 'X' => 16,
                _ => 10
            };
        
    
        if (radix != 10) {
            advance(2);
    
            if (readDigits(radix, out invalid) == 0)
                invalid = true;
            
            while (position < source.charCount && (char.IsLetterOrDigit(get) || get == '_')) {
                invalid = true;
                advance();
            }
        } else {
            readDigits(10, out invalid);

            if (get == '.' && peek() != '.') {
                char next = peek();
    
                bool exponentFollows = next is 'e' or 'E' &&
                                       (isDigit(peek(2)) || peek(2) is '+' or '-');
    
                bool memberAccess = char.IsLetter(next) || next is '_' or '@';
    
                if (!memberAccess || exponentFollows) {
                    floatingPoint = true;
                    advance();
                    readDigits(10, out invalid);
                }
            }
            
            if (get is 'e' or 'E') {
                floatingPoint = true;
                advance();
    
                if (get is '+' or '-') advance();
    
                if (readDigits(10, out invalid) == 0) invalid = true;
            }
        }
    
        string text = source.code.Substring(start, position - start);
        string cleaned = text.Replace("_", "");
    
        if (invalid) return invalidNumber(text);
    
        if (floatingPoint) 
            return !double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) 
                ? invalidNumber(text) 
                : createToken(TokenType.FloatingPointLiteral, value);
        
        BigInteger integer = BigInteger.Zero;
    
        for (int i = radix == 10 ? 0 : 2; i < cleaned.Length; i++)
            integer = integer * radix + digitValue(cleaned[i]);
    
        return createToken(TokenType.IntegerLiteral, integer);
    }
    
    private Token lexQuotedLiteral(char quote, TokenType type) {
        advance();

        StringBuilder builder = new();

        while (position < source.charCount && get != quote && !isLineBreak(get)) {

            if (get == '\\') builder.Append(readEscapeSequence());
            else {
                builder.Append(get);
                advance();
            }
        }

        if (get == quote) advance();
        
        else {
            diagnostics.add(
                source.getLocation(TextSpan.fromBounds(start, position)),
                type == TokenType.StringLiteral
                    ? DiagnosticDescriptor.UnterminatedStringLiteral
                    : DiagnosticDescriptor.UnterminatedCharacterLiteral,
                filePath: source.path
            );
        }

        string value = builder.ToString();
        if (type != TokenType.CharLiteral) return createToken(type, value);
        if (value.Length == 1) return createToken(type, value[0]);
        
        diagnostics.add(source.getLocation(TextSpan.fromBounds(start, position)), DiagnosticDescriptor.InvalidCharacterLiteral, filePath: source.path);

        return createToken(type);
    }
    
    private Token lexIdentifier() {
        advance();
        while (char.IsLetterOrDigit(get) || get == '_') advance();
        string identifier = source.code.Substring(start, position - start);
        return Keywords.keywords.TryGetValue(identifier, out TokenType keyword)
            ? createToken(keyword)
            : createToken(TokenType.Identifier, identifier);
    }

    private Token? checkOperators(params (string @operator, TokenType type)[] operators) {
        foreach ((string symbol, TokenType type) in operators) {
            bool matches = true;

            for (int i = 0; i < symbol.Length; i++) {
                if (peek(i) == symbol[i]) continue;
                matches = false;
                break;
            }

            if (matches) return createToken(type, action: () => advance(symbol.Length));
        }

        return null;
    }

    private Token createToken(TokenType type, object? value = null, Action? action = null) {
        action?.Invoke();
        return new Token(type, TextSpan.fromBounds(start, position), source, value);;
    }

    private char peek(int offset = 1) {
        int index = position + offset;

        return index >= 0 && index < source.charCount
            ? source.code[index]
            : '\0';
    }
    private char get => peek(0);
    private void advance() => advance(1);
    private void advance(int amount) => position += amount;
    private static bool isDigit(char c) => c is >= '0' and <= '9';
    private int readDigits(int numberBase, out bool invalid) {
        int count = 0;
        bool previousWasDigit = false;
        invalid = false;
        
        while (position < source.charCount) {
            if (isDigitForBase(get, numberBase)) {
                previousWasDigit = true;
                count++;
                advance();
            } else if (get == '_') {
                if (!previousWasDigit ||
                    !isDigitForBase(peek(), numberBase))
                    invalid = true;
                previousWasDigit = false;
                advance();
            } else break;
        }

        return count;
    }
    private Token invalidNumber(string text) {
        diagnostics.add(source.getLocation(TextSpan.fromBounds(start, position)), DiagnosticDescriptor.InvalidNumericLiteral, [text], filePath: source.path);
        return createToken(TokenType.BadToken, text);
    }
    
    private static int digitValue(char c) => c switch {
        >= '0' and <= '9' => c - '0',
        >= 'a' and <= 'f' => c - 'a' + 10,
        >= 'A' and <= 'F' => c - 'A' + 10,
        _                 => -1
    };

    private static bool isDigitForBase(char c, int radix) {
        int value = digitValue(c);
        return value >= 0 && value < radix;
    }
    
    private static bool isLineBreak(char c) => c is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029';
    
    private string readEscapeSequence(bool interpolated = false) {
        int escapeStart = position;

        advance();

        if (position >= source.charCount || isLineBreak(get))
            return invalidEscape(escapeStart);

        char escaped = get;
        advance();

        return escaped switch {
            '0'  => "\0",
            'a'  => "\a",
            'b'  => "\b",
            'f'  => "\f",
            'n'  => "\n",
            'r'  => "\r",
            't'  => "\t",
            'v'  => "\v",
            '\\' => "\\",
            '"'  => "\"",
            '\'' => "'",

            'x' => readHexEscape(escapeStart, 2),
            'u' => readHexEscape(escapeStart, 4),
            'U' => readHexEscape(escapeStart, 8, scalar: true),

            '{' or '}' when interpolated => escaped.ToString(),

            _ => invalidEscape(escapeStart)
        };
    }

    private string readHexEscape(int escapeStart, int count, bool scalar = false) {
        uint value = 0;

        for (int i = 0; i < count; i++) {
            int digit = digitValue(get);

            if (digit < 0)
                return invalidEscape(escapeStart);

            value = (value << 4) | (uint)digit;
            advance();
        }

        if (!scalar)
            return ((char)value).ToString();

        if (value > 0x10FFFF ||
            value is >= 0xD800 and <= 0xDFFF)
            return invalidEscape(escapeStart);

        return char.ConvertFromUtf32((int)value);
    }

    private string invalidEscape(int escapeStart) {
        string sequence = source.code.Substring(escapeStart, position - escapeStart);
        diagnostics.add(source.getLocation(TextSpan.fromBounds(escapeStart, position)), DiagnosticDescriptor.InvalidEscapeSequence, [sequence], filePath: source.path);
        return "\uFFFD";
    }
}
