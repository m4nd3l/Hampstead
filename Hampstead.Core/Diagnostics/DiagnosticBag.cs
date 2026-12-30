using Hampstead.Core.Text;

namespace Hampstead.Core.Diagnostics;

public class DiagnosticBag {
    private List<Diagnostic> diagnostics { get; }
    
    public IReadOnlyList<Diagnostic> diagnosticsList => diagnostics;
    public Diagnostic this[int index] => diagnostics[index];
    public int count => diagnostics.Count;
    
    public DiagnosticBag(params List<Diagnostic> diagnostics)
        => this.diagnostics = [.. diagnostics];
    
    public void add(Diagnostic toAdd) => diagnostics.Add(toAdd);
    public void addAll(params List<Diagnostic> toAdd) => toAdd.AddRange(toAdd);
    public void add(TextLocation location, DiagnosticDescriptor? descriptor = null, List<string>? descriptorArguments = null,
        string? otherNotes = null, string? filePath = null) => add(new Diagnostic(location, descriptor, descriptorArguments, otherNotes, filePath));

    public T add<T>(T toReturn, TextLocation location, DiagnosticDescriptor? descriptor = null, List<string>? descriptorArguments = null,
        string? otherNotes = null, string? filePath = null) where T : class {
        add(location, descriptor, descriptorArguments, otherNotes, filePath);
        return toReturn;
    }
    
    public void clear() => diagnostics.Clear();
}
