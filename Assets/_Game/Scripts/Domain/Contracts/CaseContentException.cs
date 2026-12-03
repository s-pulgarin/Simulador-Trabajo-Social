using System;
using System.Collections.Generic;
using System.Linq;

namespace TrabajoSocial.Domain
{
    public sealed class CaseContentException : Exception
    {
        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public CaseContentException(IEnumerable<Diagnostic> diagnostics)
            : this(new List<Diagnostic>(diagnostics ?? throw new ArgumentNullException(nameof(diagnostics)))) { }

        private CaseContentException(List<Diagnostic> diagnostics)
            : base(string.Join(Environment.NewLine, diagnostics.Select(d => d.ToString())))
        {
            Diagnostics = diagnostics.AsReadOnly();
        }
    }
}
