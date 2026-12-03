namespace TrabajoSocial.Domain
{
    public interface ICaseRepository
    {
        CaseDefinition Load(string caseId);
    }
}
