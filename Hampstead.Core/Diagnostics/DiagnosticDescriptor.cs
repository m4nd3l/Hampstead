namespace Hampstead.Core.Diagnostics;

public class DiagnosticDescriptor {
    public static DiagnosticDescriptor UnknownError = new();
    
    public static DiagnosticDescriptor UnknownToken = new(DiagnosticCode.UnknownToken, DiagnosticSeverity.Error, "Unknown token '{0}'");
    public static DiagnosticDescriptor UnterminatedComment = new(DiagnosticCode.UnterminatedComment, DiagnosticSeverity.Error, "Unterminated comment");
    public static DiagnosticDescriptor InvalidNumericLiteral = new(DiagnosticCode.InvalidNumericLiteral, DiagnosticSeverity.Error, "Invalid numeric literal");
    public static DiagnosticDescriptor UnterminatedStringLiteral = new(DiagnosticCode.UnterminatedStringLiteral, DiagnosticSeverity.Error, "Unterminated string literal");
    public static DiagnosticDescriptor UnterminatedCharacterLiteral = new(DiagnosticCode.UnterminatedCharacterLiteral, DiagnosticSeverity.Error, "Unterminated character literal");
    public static DiagnosticDescriptor InvalidCharacterLiteral = new(DiagnosticCode.InvalidCharacterLiteral, DiagnosticSeverity.Error, "Invalid character literal");
    public static DiagnosticDescriptor InvalidEscapeSequence = new(DiagnosticCode.InvalidEscapeSequence, DiagnosticSeverity.Error, "Invalid escape sequence '{0}'");
    public static DiagnosticDescriptor UnterminatedInterpolatedString = new(DiagnosticCode.UnterminatedInterpolatedString, DiagnosticSeverity.Error, "Unterminated interpolated string");
    public static DiagnosticDescriptor UnterminatedInterpolatedExpression = new(DiagnosticCode.UnterminatedInterpolatedExpression, DiagnosticSeverity.Error, "Unterminated interpolated expression");
    public static DiagnosticDescriptor UnexpectedInterpolationBrace = new(DiagnosticCode.UnexpectedInterpolationBrace, DiagnosticSeverity.Error, "Unexpected closing brace in interpolated string");
    
    public static DiagnosticDescriptor MissingToken = new(DiagnosticCode.MissingToken, DiagnosticSeverity.Error, "Missing token of type '{0}'");
    public static DiagnosticDescriptor UnexpectedToken = new(DiagnosticCode.UnexpectedToken, DiagnosticSeverity.Error, "Unexpected token of type '{0}'");
    public static DiagnosticDescriptor AnotherTokenExpected = new(DiagnosticCode.AnotherTokenExpected, DiagnosticSeverity.Error, "Expected {0} but received {1}");
    
    public DiagnosticCode code { get; }
    public DiagnosticSeverity severity { get; }
    public string description { get; }

    public DiagnosticDescriptor(DiagnosticCode code = DiagnosticCode.Unknown, DiagnosticSeverity severity = DiagnosticSeverity.Error, string description = "Unknown error") {
        this.code = code;
        this.severity = severity;
        this.description = description;
    }
}
