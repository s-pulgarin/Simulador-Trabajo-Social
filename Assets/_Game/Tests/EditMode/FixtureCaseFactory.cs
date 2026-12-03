using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    internal static class FixtureCaseFactory
    {
        internal static CaseDefinition Create()
        {
            var definition = new CaseDefinition
            {
                id = "fixture_case", title = "FIXTURE - no es contenido final",
                startMinuteOfDay = 480, durationMinutes = 480, startLocationId = "FIXTURE_ROOM"
            };
            definition.locations.Add(new LocationDef { id = "FIXTURE_ROOM", name = "FIXTURE room" });
            definition.characters.Add(new CharacterDef { id = "FIXTURE_PERSON", name = "FIXTURE person", initialTrust = 50 });
            definition.facts.Add(new FactDef { id = "FIXTURE_FACT", text = "FIXTURE fact", kind = FactKinds.Testimony, sourceId = "FIXTURE_PERSON" });
            definition.risks.Add(new RiskDef { id = "FIXTURE_RISK", label = "FIXTURE risk" });
            definition.commitments.Add(new CommitmentDef { id = "FIXTURE_COMMITMENT", actorId = "FIXTURE_PERSON", initialStatus = Statuses.Pending });
            definition.resources.Add(new ResourceDef { id = "FIXTURE_RESOURCE", initialStatus = Statuses.Conditional });
            definition.recommendations.Add(new RecommendationDef { id = "FIXTURE_RECOMMENDATION", label = "FIXTURE recommendation" });
            definition.actions.Add(new ActionDef { id = "INV03", title = "FIXTURE action", locationId = "FIXTURE_ROOM", dialogueId = "FIXTURE_DIALOGUE", costMinutes = 20 });
            var dialogue = new DialogueDef { id = "FIXTURE_DIALOGUE", characterId = "FIXTURE_PERSON", entryNodeId = "FIXTURE_ROOT" };
            var node = new NodeDef { id = "FIXTURE_ROOT", text = "FIXTURE text" };
            node.choices.Add(new ChoiceDef { id = "FIXTURE_EXIT", text = "FIXTURE exit", endDialogue = true });
            dialogue.nodes.Add(node);
            definition.dialogues.Add(dialogue);
            foreach (var id in new[] { Dimensions.Safety, Dimensions.Care, Dimensions.Autonomy, Dimensions.Analysis, Dimensions.Intervention })
            {
                var dimension = new DimensionDef { dimensionId = id };
                dimension.rules.Add(new RuleDef { result = Results.Insufficient, feedback = "FIXTURE fallback - no es rubrica final" });
                definition.rubric.Add(dimension);
            }
            return definition;
        }
    }
}
