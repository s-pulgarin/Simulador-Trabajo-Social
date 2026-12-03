using System;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class CommitmentTransitionFixtureTests
    {
        private const string Commitment = "FIXTURE_COMMITMENT";
        private const string Resource = "FIXTURE_RESOURCE";
        private const string Dependent = "FIXTURE_DEPENDENT";

        private static CaseDefinition Fixture(bool resource)
        {
            var definition = FixtureCaseFactory.Create();
            var requirement = new ConditionDef
            {
                op = ConditionOps.TrustAtLeast, targetId = "FIXTURE_PERSON", valueInt = 45
            };
            if (resource) definition.resources[0].requirements.Add(requirement);
            else definition.commitments[0].requirements.Add(requirement);
            var node = definition.dialogues[0].nodes[0];
            node.choices.Add(new ChoiceDef
            {
                id = "FIXTURE_LOWER_TRUST", endDialogue = true,
                effects =
                {
                    new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = -15 },
                    new EffectDef { op = EffectOps.SetFlag, targetId = "FIXTURE_APPLIED", valueString = "yes" }
                }
            });
            return definition;
        }

        private static CaseSession Session(CaseDefinition definition)
        {
            var evaluator = new ConditionEvaluator();
            var session = new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
            session.Register<FixtureEffectsCommand>((command, context) =>
            {
                context.CostMinutes = command.Cost;
                foreach (var effect in command.Effects) context.Apply(effect);
            });
            return session;
        }

        private static EffectDef Status(bool resource, string status = Statuses.Confirmed)
        {
            return new EffectDef
            {
                op = resource ? EffectOps.SetResourceStatus : EffectOps.SetCommitmentStatus,
                targetId = resource ? Resource : Commitment, valueString = status
            };
        }

        private static string ReadStatus(CaseSnapshot snapshot, bool resource)
        {
            return resource ? snapshot.Resources[Resource].Status : snapshot.Commitments[Commitment].Status;
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_ConfirmedSupportSurvivesUnrelatedChoiceAndStillCounts(bool resource)
        {
            var definition = Fixture(resource);
            var session = Session(definition);
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource))).Success, Is.True);
            Assert.That(session.Execute(new PerformActionCommand("INV03")).Success, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand("FIXTURE_LOWER_TRUST")).Success, Is.True);
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(35));
            Assert.That(snapshot.Flags["FIXTURE_APPLIED"], Is.EqualTo("yes"));
            Assert.That(ReadStatus(snapshot, resource), Is.EqualTo(Statuses.Confirmed));
            var view = new DossierService(new ConditionEvaluator()).GetView(snapshot, definition);
            var support = resource ? view.Resources.Single() : view.Commitments.Single();
            Assert.That(support.CountsAsEffectiveSupport, Is.True);
            Assert.That(support.OutstandingRequirements, Is.Empty);
            definition.rubric[0].rules.Insert(0, new RuleDef
            {
                result = Results.Satisfactory, feedback = "FIXTURE confirmed support",
                conditions =
                {
                    new ConditionDef
                    {
                        op = resource ? ConditionOps.ResourceStatus : ConditionOps.CommitmentStatus,
                        targetId = resource ? Resource : Commitment, valueString = Statuses.Confirmed
                    }
                }
            });
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var evaluation = new EvaluationService(new ConditionEvaluator())
                .Evaluate(session.GetSnapshot(), definition);
            Assert.That(evaluation.Dimensions[0].Result, Is.EqualTo(Results.Satisfactory));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_NewConfirmationWithUnmetRequirementRollsBackWholeTransaction(bool resource)
        {
            var definition = Fixture(resource);
            var session = Session(definition);
            var notifications = 0;
            session.StateChanged += snapshot => notifications++;
            var command = new FixtureEffectsCommand(
                new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = -15 },
                new EffectDef { op = EffectOps.SetFlag, targetId = "FIXTURE_ROLLBACK", valueString = "yes" },
                Status(resource));
            command.Cost = 5;
            var result = session.Execute(command);
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Does.Contain("requirements not met"));
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(50));
            Assert.That(snapshot.Flags.ContainsKey("FIXTURE_ROLLBACK"), Is.False);
            Assert.That(snapshot.ElapsedMinutes, Is.Zero);
            Assert.That(snapshot.History, Is.Empty);
            Assert.That(ReadStatus(snapshot, resource), Is.Not.EqualTo(Statuses.Confirmed));
            Assert.That(notifications, Is.Zero);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_DependencyConfirmedInSameTransactionUsesResultingState(bool resource)
        {
            var definition = Fixture(resource);
            definition.commitments.Add(new CommitmentDef
            {
                id = Dependent, actorId = "FIXTURE_PERSON", initialStatus = Statuses.Pending,
                requirements =
                {
                    new ConditionDef
                    {
                        op = resource ? ConditionOps.ResourceStatus : ConditionOps.CommitmentStatus,
                        targetId = resource ? Resource : Commitment, valueString = Statuses.Confirmed
                    }
                }
            });
            var session = Session(definition);
            Assert.That(session.Execute(new FixtureEffectsCommand(
                new EffectDef
                {
                    op = EffectOps.SetCommitmentStatus, targetId = Dependent, valueString = Statuses.Confirmed
                }, Status(resource))).Success, Is.True);
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource, Statuses.Rejected))).Success,
                Is.True);
            Assert.That(session.GetSnapshot().Commitments[Dependent].Status, Is.EqualTo(Statuses.Confirmed));
            Assert.That(session.Execute(new SetRecommendationCommand("FIXTURE_RECOMMENDATION")).Success, Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_ReconfirmationAfterDegradationRequiresRequirementsAgain(bool resource)
        {
            var session = Session(Fixture(resource));
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource))).Success, Is.True);
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource, Statuses.Conditional),
                new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = -15 }))
                .Success, Is.True);
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource))).Success, Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_InitialConfirmedRequirementsRemainValidatedOnCreationAndRestart(bool resource)
        {
            var definition = Fixture(resource);
            if (resource) definition.resources[0].initialStatus = Statuses.Confirmed;
            else definition.commitments[0].initialStatus = Statuses.Confirmed;
            var session = Session(definition);
            definition.characters[0].initialTrust = 30;
            Assert.Throws<InvalidOperationException>(() => session.Restart());
            Assert.Throws<InvalidOperationException>(() => Session(definition));
            Assert.That(session.GetSnapshot().TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(50));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_InvalidStatusAndUnknownIdStillRejectTransaction(bool resource)
        {
            var session = Session(Fixture(resource));
            Assert.That(session.Execute(new FixtureEffectsCommand(Status(resource, "FIXTURE_INVALID"))).Success,
                Is.False);
            var effect = Status(resource);
            effect.targetId = "FIXTURE_UNKNOWN";
            Assert.That(session.Execute(new FixtureEffectsCommand(effect)).Success, Is.False);
            Assert.That(session.GetSnapshot().History, Is.Empty);
        }

        private sealed class FixtureEffectsCommand : ICaseCommand
        {
            public EffectDef[] Effects { get; }
            public int Cost { get; set; }

            public FixtureEffectsCommand(params EffectDef[] effects)
            {
                Effects = effects;
            }
        }
    }
}
