namespace TrabajoSocial.Domain
{
    public sealed class PendingEvent
    {
        public string Id
        {
            get;
        }
        public string Text
        {
            get;
        }
        public int ElapsedMinutes
        {
            get;
        }
        public PendingEvent(string id, string text, int minute)
        {
            Id=id;
            Text=text;
            ElapsedMinutes=minute;
        }
    }
}

