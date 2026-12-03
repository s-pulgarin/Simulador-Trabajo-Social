using System.Collections.Generic;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public sealed class ContentValidator
    {
        public IReadOnlyList<Diagnostic> Validate(CaseDefinition definition)
        {
            return new ContentValidation().Validate(definition);
        }

        public IReadOnlyList<Diagnostic> ValidateReport(CaseDefinition definition, FinalReport report)
        {
            return new ContentValidation().ValidateReport(definition, report);
        }
    }
}
