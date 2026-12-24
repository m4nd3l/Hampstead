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
    UnexpectedInterpolationBrace
}
