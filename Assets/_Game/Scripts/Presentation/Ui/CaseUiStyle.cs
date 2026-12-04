using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    // Color e iconografía semántica del caso: tipo de evidencia, estado de apoyos y desempeño.
    public static class CaseUiStyle
    {
        public static Color FactKind(string kind)
        {
            switch (kind)
            {
                case "testimony": return UiTheme.Secondary;
                case "observation": return UiTheme.AccentDeep;
                default: return UiTheme.PrimarySoft;
            }
        }

        public static Color FactKindStrip(string kind)
        {
            switch (kind)
            {
                case "testimony": return UiTheme.Secondary;
                case "observation": return UiTheme.Accent;
                default: return UiTheme.PrimarySoft;
            }
        }

        public static Color FactKindTint(string kind)
        {
            switch (kind)
            {
                case "testimony": return UiTheme.SecondaryTint;
                case "observation": return UiTheme.AccentTint;
                default: return UiTheme.PaperDark;
            }
        }

        public static Color Status(string status)
        {
            switch (status)
            {
                case "confirmed": return UiTheme.Secondary;
                case "conditional": return UiTheme.AccentDeep;
                case "rejected": return UiTheme.Alert;
                default: return UiTheme.InkSoft;
            }
        }

        public static Color StatusTint(string status)
        {
            switch (status)
            {
                case "confirmed": return UiTheme.SecondaryTint;
                case "conditional": return UiTheme.AccentTint;
                case "rejected": return UiTheme.AlertTint;
                default: return UiTheme.PaperDark;
            }
        }

        public static UiIcon StatusIcon(string status)
        {
            switch (status)
            {
                case "confirmed": return UiIcon.Check;
                case "conditional": return UiIcon.Half;
                case "rejected": return UiIcon.Cross;
                default: return UiIcon.Clock;
            }
        }

        public static Color Level(string result)
        {
            switch (result)
            {
                case "satisfactory": return UiTheme.Secondary;
                case "partial": return UiTheme.AccentDeep;
                default: return UiTheme.Alert;
            }
        }

        public static Color LevelStrip(string result)
        {
            switch (result)
            {
                case "satisfactory": return UiTheme.Secondary;
                case "partial": return UiTheme.Accent;
                default: return UiTheme.Alert;
            }
        }

        public static UiIcon LevelIcon(string result)
        {
            switch (result)
            {
                case "satisfactory": return UiIcon.Check;
                case "partial": return UiIcon.Half;
                default: return UiIcon.Exclaim;
            }
        }

        public static string OutcomeKey(Outcome outcome) => outcome == Outcome.Favorable ? "satisfactory" :
            outcome == Outcome.Partial ? "partial" : "insufficient";
    }
}
