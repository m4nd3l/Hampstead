namespace Hampstead.Core.Diagnostics;

public enum DiagnosticCode {
    Unknown = 0,
    
    // LEXER 0001 - 1000
    UnknownToken,
    UnterminatedComment,
    InvalidNumericLiteral,
    UnterminatedStringLiteral,
    UnterminatedCharacterLiteral,
    InvalidCharacterLiteral,
    InvalidEscapeSequence,
    UnterminatedInterpolatedString,
    UnterminatedInterpolatedExpression,
    UnexpectedInterpolationBrace,
    
    // PARSER 1001 - 1999
    MissingToken = 1001,
    UnexpectedToken,
    AnotherTokenExpected,
}
