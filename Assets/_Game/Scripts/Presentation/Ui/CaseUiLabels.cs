using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Presentation.Ui
{
    public static class CaseUiLabels
    {
        public static string FactSourceLabel(string kind, string characterName)
        {
            return kind == FactKinds.Observation ? "Observación directa en vivienda" : characterName;
        }

        public static string Dimension(string id)
        {
            switch (id)
            {
                case "safety": return "Seguridad";
                case "care": return "Cuidados";
                case "autonomy": return "Autonomía";
                case "analysis": return "Análisis";
                case "intervention": return "Intervención";
                default: return id;
            }
        }

        public static string Result(string value)
        {
            switch (value)
            {
                case "satisfactory": return "Satisfactorio";
                case "partial": return "Parcial";
                case "insufficient": return "Insuficiente";
                default: return value;
            }
        }

        public static string Status(string value)
        {
            switch (value)
            {
                case "pending": return "Pendiente";
                case "conditional": return "Condicionado";
                case "confirmed": return "Confirmado";
                case "rejected": return "Rechazado";
                default: return value;
            }
        }

        public static string FactKind(string value)
        {
            switch (value)
            {
                case "testimony": return "Testimonio";
                case "observation": return "Observación";
                case "record": return "Registro";
                default: return value;
            }
        }

        public static string OutcomeLabel(Outcome value) => value == Outcome.Favorable ? "Favorable" :
            value == Outcome.Partial ? "Parcial" : "Insuficiente";

        public static bool CanCloseCase(CaseStatus status) => status == CaseStatus.Closing;

        public static IReadOnlyList<string> MovePriority(IReadOnlyList<string> ids, int index, int offset)
        {
            var result = ids.ToList();
            var destination = index + offset;
            if (index < 0 || index >= result.Count || destination < 0 || destination >= result.Count)
                return result.AsReadOnly();
            var item = result[index];
            result[index] = result[destination];
            result[destination] = item;
            return result.AsReadOnly();
        }
    }
}
