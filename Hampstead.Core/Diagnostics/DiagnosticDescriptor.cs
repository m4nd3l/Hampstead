namespace Hampstead.Core.Diagnostics;

public class DiagnosticDescriptor {
    public static DiagnosticDescriptor UnknownError = new();
    
    public DiagnosticCode code { get; }
    public DiagnosticSeverity severity { get; }
    public string description { get; }

    public DiagnosticDescriptor(DiagnosticCode code = DiagnosticCode.Unknown, DiagnosticSeverity severity = DiagnosticSeverity.Error, string description = "Unknown error") {
        this.code = code;
        this.severity = severity;
        this.description = description;
    }
}
