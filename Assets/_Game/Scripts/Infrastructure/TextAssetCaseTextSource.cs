using System;

namespace TrabajoSocial.Infrastructure
{
    public sealed class TextAssetCaseTextSource : ICaseTextSource
    {
        private readonly CaseCatalog catalog;

        public TextAssetCaseTextSource(CaseCatalog catalog)
        {
            this.catalog = catalog != null ? catalog : throw new ArgumentNullException(nameof(catalog));
        }

        public string GetJson(string caseId) => catalog.GetJson(caseId);
    }
}
