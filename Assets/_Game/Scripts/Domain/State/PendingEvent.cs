namespace TrabajoSocial.Domain
{
    public sealed class PendingEvent
    {
        public string Id
        {
            get;
        }
        public string Title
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
        public PendingEvent(string id, string text, int minute, string title = null)
        {
            Id=id;
            Title = title ?? string.Empty;
            Text=text;
            ElapsedMinutes=minute;
        }
    }
}

