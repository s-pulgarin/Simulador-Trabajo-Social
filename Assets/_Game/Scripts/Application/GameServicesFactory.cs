using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public static class GameServicesFactory
    {
        public static GameServices Create(CaseDefinition definition)
        {
            var evaluator = new ConditionEvaluator();
            return new GameServices(definition,
                () => new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock()),
                new ActionService(evaluator), new DialogueService(evaluator), new DossierService(evaluator),
                new EvaluationService(evaluator));
        }
    }
}
