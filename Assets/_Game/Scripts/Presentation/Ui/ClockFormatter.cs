using System.Globalization;

namespace TrabajoSocial.Presentation.Ui
{
    public static class ClockFormatter
    {
        public static string Format(int minuteOfDay)
        {
            var minute = ((minuteOfDay % 1440) + 1440) % 1440;
            return (minute / 60).ToString("D2", CultureInfo.InvariantCulture) + ":" +
                (minute % 60).ToString("D2", CultureInfo.InvariantCulture);
        }
    }
}
