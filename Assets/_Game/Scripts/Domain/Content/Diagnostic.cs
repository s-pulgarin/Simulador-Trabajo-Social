namespace TrabajoSocial.Domain
{
    public sealed class Diagnostic
    {
        public DiagnosticSeverity Severity { get; }
        public string Path { get; }
        public string Message { get; }

        public Diagnostic(DiagnosticSeverity severity, string path, string message)
        {
            Severity = severity;
            Path = path ?? string.Empty;
            Message = message ?? string.Empty;
        }

        public override string ToString() => $"{Severity}: {Path}: {Message}";
    }
}
