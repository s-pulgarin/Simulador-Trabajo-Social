using TrabajoSocial.Application;

namespace TrabajoSocial.Presentation.Ui
{
    public static class TrustBarMapper
    {
        public static int Segments(TrustLevel level)
        {
            switch (level)
            {
                case TrustLevel.VeryLow: return 1;
                case TrustLevel.Low: return 2;
                case TrustLevel.Medium: return 3;
                case TrustLevel.High: return 4;
                case TrustLevel.VeryHigh: return 5;
                default: return 0;
            }
        }

        public static string Label(TrustLevel level)
        {
            switch (level)
            {
                case TrustLevel.VeryLow: return "Confianza muy baja";
                case TrustLevel.Low: return "Confianza baja";
                case TrustLevel.Medium: return "Confianza media";
                case TrustLevel.High: return "Confianza alta";
                case TrustLevel.VeryHigh: return "Confianza muy alta";
                default: return "Confianza";
            }
        }
    }
}
