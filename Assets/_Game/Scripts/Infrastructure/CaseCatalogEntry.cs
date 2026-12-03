using System;
using UnityEngine;

namespace TrabajoSocial.Infrastructure
{
    [Serializable]
    public sealed class CaseCatalogEntry
    {
        [SerializeField] private string caseId = string.Empty;
        [SerializeField] private TextAsset textAsset;

        public string CaseId => caseId;
        public TextAsset TextAsset => textAsset;

        public CaseCatalogEntry(string caseId, TextAsset textAsset)
        {
            this.caseId = caseId;
            this.textAsset = textAsset;
        }
    }
}
