using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrabajoSocial.Infrastructure
{
    [CreateAssetMenu(fileName = "CaseCatalog", menuName = "Trabajo Social/Case Catalog")]
    public sealed class CaseCatalog : ScriptableObject
    {
        [SerializeField] private List<CaseCatalogEntry> entries = new List<CaseCatalogEntry>();

        internal string GetJson(string caseId)
        {
            if (string.IsNullOrWhiteSpace(caseId)) throw new ArgumentException("Case ID is required.", nameof(caseId));
            CaseCatalogEntry match = null;
            if (entries != null)
            {
                foreach (var entry in entries)
                {
                    if (entry == null || !string.Equals(entry.CaseId, caseId, StringComparison.Ordinal)) continue;
                    if (match != null) throw new InvalidOperationException($"Duplicate catalog case ID '{caseId}'.");
                    match = entry;
                }
            }
            if (match == null || match.TextAsset == null)
                throw new KeyNotFoundException($"Missing TextAsset for case '{caseId}'.");
            return match.TextAsset.text;
        }
    }
}
