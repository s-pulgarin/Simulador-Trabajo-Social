namespace TrabajoSocial.Domain
{
    public sealed class FactRecord
    {
        public string Id
        {
            get;
        }
        public string Text
        {
            get;
        }
        public string SourceId
        {
            get;
        }
        public string Kind
        {
            get;
        }
        public int DiscoveredAt
        {
            get;
        }
        public FactRecord(FactDef f, int minute)
        {
            Id=f.id;
            Text=f.text;
            SourceId=f.sourceId;
            Kind=f.kind;
            DiscoveredAt=minute;
        }
    }
}

