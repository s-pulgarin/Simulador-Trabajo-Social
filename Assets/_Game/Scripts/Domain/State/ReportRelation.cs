namespace TrabajoSocial.Domain
{
    public sealed class ReportRelation
    {
        public string FromId
        {
            get;
        }
        public string ToId
        {
            get;
        }
        public ReportRelation(string fromId, string toId)
        {
            FromId=fromId;
            ToId=toId;
        }
    }
}

