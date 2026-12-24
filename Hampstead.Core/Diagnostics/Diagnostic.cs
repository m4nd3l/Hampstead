using Hampstead.Core.Text;

namespace Hampstead.Core.Diagnostics;

public class Diagnostic {
    public DiagnosticDescriptor descriptor { get; }
    public List<string> descriptorArguments { get; }
    public string? otherNotes { get; }
    public TextLocation location { get; }
    public string? fileName { get; }
    public string? filePath { get; }

    public DiagnosticCode code => descriptor.code;
    public DiagnosticSeverity severity => descriptor.severity;
    public string formattedText => string.Format(descriptor.description, [.. descriptorArguments]);

    public Diagnostic(TextLocation location, DiagnosticDescriptor? descriptor = null, List<string>? descriptorArguments = null,
        string? otherNotes = null, string? filePath = null) {
        this.descriptor = descriptor ?? DiagnosticDescriptor.UnknownError;
        this.descriptorArguments = descriptorArguments ?? [];
        this.otherNotes = otherNotes;
        this.location = location;
        this.filePath = filePath;
        fileName = filePath is null ? null : Path.GetFileName(filePath);
    }

    public override string ToString() => $"HS{(int) code:D4}: {formattedText}";
}
