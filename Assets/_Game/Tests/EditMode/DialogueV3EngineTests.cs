using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class DialogueV3EngineTests
    {
        const string DialogueId = "FIXTURE_DIALOGUE";
        const string RootId = "FIXTURE_ROOT";
        const string ChoiceId = "FIXTURE_CHOICE";
        const string ActionId = "FIXTURE_ACTION";

        static CaseDefinition Fixture(string repeat = "onceSession")
        {
            var definition = new CaseDefinition
            {
                id = "FIXTURE_V3",
                title = "FIXTURE_V3 synthetic content",
                startLocationId = "FIXTURE_ROOM",
                durationMinutes = 480
            };
            definition.locations.Add(new LocationDef { id = "FIXTURE_ROOM" });
            definition.characters.Add(new CharacterDef
            {
                id = "elena",
                name = "FIXTURE_ELENA",
                initialTrust = 50
            });
            definition.facts.Add(new FactDef
            {
                id = "F_ABUSE",
                text = "FIXTURE_ABUSE",
                sourceId = "elena",
                kind = FactKinds.Testimony
            });
            definition.actions.Add(new ActionDef
            {
                id = ActionId,
                title = "FIXTURE_ACTION",
                locationId = "FIXTURE_ROOM",
                repeatable = true,
                costMinutes = 1,
                dialogueId = DialogueId
            });
            var dialogue = new DialogueDef
            {
                id = DialogueId,
                characterId = "elena",
                entryNodeId = RootId
            };
            var root = new NodeDef { id = RootId, text = "FIXTURE_ROOT_TEXT" };
            root.choices.Add(Choice(ChoiceId, repeat, RootId));
            dialogue.nodes.Add(root);
            definition.dialogues.Add(dialogue);
            foreach (var dimension in new[]
            {
                Dimensions.Safety, Dimensions.Care, Dimensions.Autonomy, Dimensions.Analysis, Dimensions.Intervention
            })
            {
                definition.rubric.Add(new DimensionDef
                {
                    dimensionId = dimension,
                    rules = new List<RuleDef>
                    {
                        new RuleDef { result = Results.Insufficient, feedback = "FIXTURE_FALLBACK" }
                    }
                });
            }
            return definition;
        }

        static ChoiceDef Choice(string id, string repeat, string to)
        {
            return new ChoiceDef
            {
                id = id,
                text = "FIXTURE_OPTION_" + id,
                repeat = repeat,
                branches = new List<BranchDef> { new BranchDef { to = to } }
            };
        }

        static CaseSession Session(CaseDefinition definition)
        {
            var evaluator = new ConditionEvaluator();
            return new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
        }

        static DialogueViewModel View(CaseSession session, CaseDefinition definition)
        {
            return new DialogueService(new ConditionEvaluator()).GetView(session.GetSnapshot(), definition);
        }

        static void Open(CaseSession session)
        {
            var result = session.Execute(new PerformActionCommand(ActionId));
            Assert.That(result.Success, Is.True, result.Error);
        }

        static void Pick(CaseSession session, string id = ChoiceId)
        {
            var result = session.Execute(new SelectChoiceCommand(id));
            Assert.That(result.Success, Is.True, result.Error);
        }

        static void End(CaseSession session)
        {
            var result = session.Execute(new EndDialogueCommand());
            Assert.That(result.Success, Is.True, result.Error);
        }

        static ConditionDef Flag(bool negate = false)
        {
            return new ConditionDef
            {
                op = ConditionOps.FlagEquals,
                targetId = "FIXTURE_FLAG",
                valueString = "FIXTURE_YES",
                negate = negate
            };
        }

        static EffectDef SetFlag()
        {
            return new EffectDef
            {
                op = EffectOps.SetFlag,
                targetId = "FIXTURE_FLAG",
                valueString = "FIXTURE_YES"
            };
        }

        static EffectDef Trust(int delta)
        {
            return new EffectDef { op = EffectOps.ChangeTrust, targetId = "elena", valueInt = delta };
        }

        static void AddStateChange(CaseDefinition definition)
        {
            var root = definition.dialogues[0].nodes[0];
            var change = Choice("FIXTURE_CHANGE", "always", RootId);
            change.branches[0].effects.Add(SetFlag());
            root.choices.Add(change);
            root.choices[0].branches.Add(new BranchDef
            {
                to = RootId,
                conditions = new List<ConditionDef> { Flag() }
            });
        }

        [Test]
        public void FirstEligibleBranchWinsAndSignatureUsesBeforeStateAndAllBits()
        {
            var definition = Fixture();
            var choice = definition.dialogues[0].nodes[0].choices[0];
            choice.branches[0].conditions.Add(Flag());
            choice.branches.Add(new BranchDef
            {
                to = "FIXTURE_SECOND",
                effects = new List<EffectDef> { SetFlag(), Trust(-7) }
            });
            choice.branches.Add(new BranchDef
            {
                to = "FIXTURE_THIRD",
                effects = new List<EffectDef> { Trust(20) }
            });
            definition.dialogues[0].nodes.Add(new NodeDef { id = "FIXTURE_SECOND", @auto = "FIN" });
            definition.dialogues[0].nodes.Add(new NodeDef { id = "FIXTURE_THIRD", @auto = "FIN" });
            var session = Session(definition);
            Open(session);
            Pick(session);
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.ActiveNodeId, Is.EqualTo("FIXTURE_SECOND"));
            Assert.That(snapshot.TrustByCharacter["elena"], Is.EqualTo(43));
            Assert.That(snapshot.TakenChoices[DialogueId + "/" + ChoiceId], Is.EqualTo("1:011"));
            Assert.That(snapshot.SessionTakenChoices, Does.Contain(DialogueId + "/" + ChoiceId));
            Assert.That(snapshot.SessionVisitedNodes, Does.Contain("FIXTURE_SECOND"));
            Assert.That(snapshot.TrustLossCharacters, Does.Contain("elena"));
            Assert.That(snapshot.History.Last().ActionId, Is.EqualTo(ActionId));
            Assert.That(snapshot.History.Last().NodeId, Is.EqualTo(RootId));
            Assert.That(snapshot.History.Last().ChoiceId, Is.EqualTo(ChoiceId));
            Assert.That(snapshot.ElapsedMinutes, Is.EqualTo(1));
        }

        [Test]
        public void NoEligibleBranchesHideChoiceRejectSelectionAndAllowClosing()
        {
            var definition = Fixture();
            definition.dialogues[0].nodes[0].choices[0].branches[0].conditions.Add(Flag());
            var session = Session(definition);
            Open(session);
            var view = View(session, definition);
            Assert.That(view.Options, Is.Empty);
            Assert.That(view.AutoClose, Is.True);
            Assert.That(view.CanExit, Is.True);
            var result = session.Execute(new SelectChoiceCommand(ChoiceId));
            Assert.That(result.Error, Is.EqualTo("ChoiceUnavailable: " + ChoiceId));
            Assert.That(result.Snapshot.TakenChoices, Is.Empty);
            End(session);
        }

        [Test]
        public void OnceSessionStaysHiddenInSessionEvenIfSignatureChangesAndReturnsNextSession()
        {
            var definition = Fixture();
            AddStateChange(definition);
            var session = Session(definition);
            Open(session);
            Pick(session);
            Pick(session, "FIXTURE_CHANGE");
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.False);
            Assert.That(session.Execute(new SelectChoiceCommand(ChoiceId)).Success, Is.False);
            End(session);
            Open(session);
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.True);
            Pick(session);
            Assert.That(session.GetSnapshot().TakenChoices[DialogueId + "/" + ChoiceId], Is.EqualTo("0:11"));
            End(session);
            Open(session);
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.False);
        }

        [TestCase("onceSession")]
        [TestCase("stateChange")]
        public void UnchangedSignatureStaysHiddenAcrossSessionsDespiteClockAndRawTrustChanges(string repeat)
        {
            var definition = Fixture(repeat);
            definition.actions[0].effects.Add(Trust(1));
            var session = Session(definition);
            Open(session);
            Pick(session);
            End(session);
            Open(session);
            var view = View(session, definition);
            Assert.That(view.Options, Is.Empty);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(52));
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.EqualTo(2));
        }

        [Test]
        public void StateChangeRepeatsInSameSessionOnlyWhenAnyEligibilityBitChanges()
        {
            var definition = Fixture("stateChange");
            AddStateChange(definition);
            var session = Session(definition);
            Open(session);
            Pick(session);
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.False);
            Pick(session, "FIXTURE_CHANGE");
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.True);
            Pick(session);
            Assert.That(session.GetSnapshot().TakenChoices[DialogueId + "/" + ChoiceId], Is.EqualTo("0:11"));
            Assert.That(View(session, definition).Options.Any(x => x.ChoiceId == ChoiceId), Is.False);
        }

        [Test]
        public void AlwaysRemainsVisibleButOnceKeysPreventRepeatedEffectsAndStillNavigate()
        {
            var definition = Fixture("always");
            var dialogue = definition.dialogues[0];
            var branch = dialogue.nodes[0].choices[0].branches[0];
            branch.to = "FIXTURE_TOPIC";
            branch.onceKeys.AddRange(new[] { "FIXTURE_ONCE_A", "FIXTURE_ONCE_B" });
            branch.effects.Add(Trust(-5));
            var topic = new NodeDef { id = "FIXTURE_TOPIC" };
            topic.choices.Add(Choice("FIXTURE_BACK", "always", RootId));
            dialogue.nodes.Add(topic);
            var session = Session(definition);
            Open(session);
            Pick(session);
            Pick(session, "FIXTURE_BACK");
            Assert.That(View(session, definition).Options.Single().ChoiceId, Is.EqualTo(ChoiceId));
            Pick(session);
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.ActiveNodeId, Is.EqualTo("FIXTURE_TOPIC"));
            Assert.That(snapshot.TrustByCharacter["elena"], Is.EqualTo(45));
            Assert.That(snapshot.AppliedOnceKeys, Is.SupersetOf(branch.onceKeys));
            Assert.That(snapshot.History.Last().Effects, Is.Empty);
            End(session);
            Open(session);
            Pick(session);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(45));
        }

        [Test]
        public void PartiallyAppliedOnceKeysStillApplyWholeBranchAndMarkRemainingKeys()
        {
            var definition = Fixture("always");
            var root = definition.dialogues[0].nodes[0];
            var branch = root.choices[0].branches[0];
            branch.onceKeys.AddRange(new[] { "FIXTURE_A", "FIXTURE_B" });
            branch.effects.Add(Trust(-5));
            var seed = Choice("FIXTURE_SEED", "always", RootId);
            seed.branches[0].onceKeys.Add("FIXTURE_A");
            root.choices.Add(seed);
            var session = Session(definition);
            Open(session);
            Pick(session, "FIXTURE_SEED");
            Pick(session);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(45));
            Assert.That(session.GetSnapshot().AppliedOnceKeys, Does.Contain("FIXTURE_B"));
            Pick(session);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(45));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void EntryReentrySessionResetAndViewIdentifiers(bool hasReentry)
        {
            var definition = Fixture("always");
            var dialogue = definition.dialogues[0];
            dialogue.reentryNodeId = hasReentry ? "FIXTURE_REENTRY" : "";
            dialogue.nodes.Add(new NodeDef { id = "FIXTURE_REENTRY", @auto = "FIN" });
            var session = Session(definition);
            var initial = session.GetSnapshot();
            Open(session);
            Assert.That(View(session, definition).IsReentry, Is.False);
            Pick(session);
            var firstInterview = session.GetSnapshot();
            End(session);
            Assert.That(session.GetSnapshot().SessionVisitedNodes, Is.Empty);
            Assert.That(session.GetSnapshot().SessionTakenChoices, Is.Empty);
            Open(session);
            var snapshot = session.GetSnapshot();
            var view = View(session, definition);
            Assert.That(view.DialogueId, Is.EqualTo(DialogueId));
            Assert.That(view.NodeId, Is.EqualTo(hasReentry ? "FIXTURE_REENTRY" : RootId));
            Assert.That(view.IsReentry, Is.EqualTo(hasReentry));
            Assert.That(snapshot.DialogueSessions[DialogueId], Is.EqualTo(2));
            Assert.That(snapshot.SessionVisitedNodes.Count, Is.EqualTo(1));
            Assert.That(snapshot.SessionTakenChoices, Is.Empty);
            Assert.That(firstInterview.SessionTakenChoices.Count, Is.EqualTo(1));
            Assert.That(initial.DialogueSessions, Is.Empty);
            Assert.Throws<NotSupportedException>(() => snapshot.SessionVisitedNodes.Add("FIXTURE_MUTATE"));
            Assert.Throws<NotSupportedException>(() => snapshot.SessionTakenChoices.Clear());
            Assert.Throws<NotSupportedException>(() => snapshot.TrustLossCharacters.Clear());
            session.Restart();
            Assert.That(session.GetSnapshot().DialogueSessions, Is.Empty);
            Assert.That(session.GetSnapshot().TakenChoices, Is.Empty);
        }

        [Test]
        public void AutoFinShowsNpcTextWithoutOptionsAndEndsOnlyOnCommand()
        {
            var definition = Fixture("always");
            var root = definition.dialogues[0].nodes[0];
            root.@auto = "FIN";
            var session = Session(definition);
            Open(session);
            var view = View(session, definition);
            Assert.That(view.Text, Is.EqualTo("FIXTURE_ROOT_TEXT"));
            Assert.That(view.Options, Is.Empty);
            Assert.That(view.AutoClose, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand(ChoiceId)).Success, Is.False);
            Assert.That(session.GetSnapshot().ActiveDialogueId, Is.EqualTo(DialogueId));
            End(session);
            Assert.That(View(session, definition), Is.Null);
        }

        [Test]
        public void VariantsUseFirstMatchingTextAfterEffectsForNodeAndChoiceAndVisibleIndices()
        {
            var definition = Fixture("always");
            var root = definition.dialogues[0].nodes[0];
            root.textVariants.Add(new TextVariantDef
            {
                text = "FIXTURE_FIRST_NODE",
                conditions = new List<ConditionDef> { Flag() }
            });
            root.textVariants.Add(new TextVariantDef
            {
                text = "FIXTURE_SECOND_NODE",
                conditions = new List<ConditionDef> { Flag() }
            });
            var choice = root.choices[0];
            choice.branches[0].effects.Add(SetFlag());
            choice.textVariants.Add(new TextVariantDef
            {
                text = "FIXTURE_NEGATED",
                conditions = new List<ConditionDef> { Flag(true) }
            });
            choice.textVariants.Add(new TextVariantDef
            {
                text = "FIXTURE_FIRST_OPTION",
                conditions = new List<ConditionDef>
                {
                    new ConditionDef
                    {
                        anyOf = new List<AnyOfItemDef>
                        {
                            new AnyOfItemDef { op = ConditionOps.HasFact, targetId = "F_ABUSE" },
                            new AnyOfItemDef
                            {
                                op = ConditionOps.FlagEquals,
                                targetId = "FIXTURE_FLAG",
                                valueString = "FIXTURE_YES"
                            }
                        }
                    },
                    Flag()
                }
            });
            choice.textVariants.Add(new TextVariantDef { text = "FIXTURE_LATER_OPTION" });
            var hidden = Choice("FIXTURE_HIDDEN", "always", RootId);
            hidden.branches[0].conditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact,
                targetId = "F_ABUSE"
            });
            root.choices.Insert(0, hidden);
            root.choices.Add(Choice("FIXTURE_OTHER", "always", RootId));
            var session = Session(definition);
            Open(session);
            Assert.That(View(session, definition).Text, Is.EqualTo(root.text));
            Assert.That(View(session, definition).Options[0].Text, Is.EqualTo("FIXTURE_NEGATED"));
            Pick(session);
            var view = View(session, definition);
            Assert.That(view.Text, Is.EqualTo("FIXTURE_FIRST_NODE"));
            Assert.That(view.Options[0].Text, Is.EqualTo("FIXTURE_FIRST_OPTION"));
            Assert.That(view.Options[1].Text, Is.EqualTo("FIXTURE_OPTION_FIXTURE_OTHER"));
            Assert.That(view.Options.Select(x => x.Index), Is.EqualTo(new[] { 0, 1 }));
        }

        [TestCase("destinationNotVisitedEver")]
        [TestCase("destinationNotVisitedSession")]
        public void DestinationGuardsDistinguishInterviewAndLifetimeVisits(string guard)
        {
            var definition = Fixture("always");
            var dialogue = definition.dialogues[0];
            var branch = dialogue.nodes[0].choices[0].branches[0];
            branch.to = "FIXTURE_TOPIC";
            branch.guard = guard;
            var topic = new NodeDef { id = "FIXTURE_TOPIC" };
            topic.choices.Add(Choice("FIXTURE_BACK", "always", RootId));
            dialogue.nodes.Add(topic);
            var session = Session(definition);
            Open(session);
            Assert.That(View(session, definition).Options.Count, Is.EqualTo(1));
            Pick(session);
            Pick(session, "FIXTURE_BACK");
            Assert.That(View(session, definition).Options, Is.Empty);
            End(session);
            Open(session);
            Assert.That(View(session, definition).Options.Count,
                Is.EqualTo(guard == "destinationNotVisitedSession" ? 1 : 0));
        }

        [Test]
        public void AbuseAndTrustLossGuardsReadFactsAndPriorDecisions()
        {
            var definition = Fixture("always");
            var branch = definition.dialogues[0].nodes[0].choices[0].branches[0];
            branch.effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "F_ABUSE" });
            branch.effects.Add(Trust(-1));
            var session = Session(definition);
            Open(session);
            var before = session.GetSnapshot();
            Assert.That(Guard("notAbuseKnown", before), Is.True);
            Assert.That(Guard("priorElenaTrustLoss", before), Is.False);
            Pick(session);
            Assert.That(Guard("notAbuseKnown", session.GetSnapshot()), Is.False);
            Assert.That(Guard("priorElenaTrustLoss", session.GetSnapshot()), Is.True);
            Assert.That(before.TrustLossCharacters, Is.Empty);
        }

        [Test]
        public void SkippedNegativeTrustEffectDoesNotRecordTrustLoss()
        {
            var definition = Fixture("always");
            var branch = definition.dialogues[0].nodes[0].choices[0].branches[0];
            var seed = SetFlag();
            seed.onceKey = "FIXTURE_EFFECT_ONCE";
            var loss = Trust(-3);
            loss.onceKey = seed.onceKey;
            branch.effects.Add(seed);
            branch.effects.Add(loss);
            var session = Session(definition);
            Open(session);
            Pick(session);
            Assert.That(session.GetSnapshot().TrustLossCharacters, Is.Empty);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(50));
        }

        [Test]
        public void InitialElenaTopicsRequireAllFiveLifetimeVisits()
        {
            var definition = Fixture("always");
            var dialogue = definition.dialogues[0];
            dialogue.id = "D_ELENA";
            definition.actions[0].dialogueId = dialogue.id;
            var topics = new[] { "EL_010", "EL_020", "EL_030", "EL_050", "EL_PRIV" };
            dialogue.nodes[0].choices[0].branches[0].to = topics[0];
            for (var i = 0; i < topics.Length; i++)
            {
                var node = new NodeDef { id = topics[i], text = "FIXTURE_TOPIC" };
                node.choices.Add(Choice("FIXTURE_NEXT_" + i, "always",
                    i + 1 < topics.Length ? topics[i + 1] : RootId));
                dialogue.nodes.Add(node);
            }
            var session = Session(definition);
            Open(session);
            Assert.That(Guard("initialElenaTopicsPending", session.GetSnapshot()), Is.True);
            Assert.That(Guard("initialElenaTopicsComplete", session.GetSnapshot()), Is.False);
            Pick(session);
            for (var i = 0; i < topics.Length - 1; i++)
            {
                Assert.That(Guard("initialElenaTopicsPending", session.GetSnapshot()), Is.True);
                Pick(session, "FIXTURE_NEXT_" + i);
            }
            Assert.That(Guard("initialElenaTopicsPending", session.GetSnapshot()), Is.False);
            Assert.That(Guard("initialElenaTopicsComplete", session.GetSnapshot()), Is.True);
            End(session);
            Open(session);
            Assert.That(Guard("initialElenaTopicsComplete", session.GetSnapshot()), Is.True);
        }

        [Test]
        public void JoaquinVisitAndDisclosureGuardsUseSpecificSessionAndChoiceKeys()
        {
            var definition = Fixture("always");
            var dialogue = definition.dialogues[0];
            dialogue.id = "D_JOAQUIN";
            definition.actions[0].dialogueId = dialogue.id;
            dialogue.nodes[0].choices[0].id = "JO_003_R03";
            var session = Session(definition);
            Assert.That(Guard("earlyJoaquinVisit", session.GetSnapshot()), Is.True);
            Open(session);
            Assert.That(Guard("earlyJoaquinVisit", session.GetSnapshot()), Is.True);
            Assert.That(Guard("notEarlyJoaquinVisit", session.GetSnapshot()), Is.False);
            Assert.That(Guard("joaquinNotToldFear", session.GetSnapshot()), Is.True);
            Assert.That(Guard("joaquinAlreadyToldFear", session.GetSnapshot()), Is.False);
            Pick(session, "JO_003_R03");
            Assert.That(Guard("joaquinAlreadyToldFear", session.GetSnapshot()), Is.True);
            Assert.That(Guard("joaquinNotToldFear", session.GetSnapshot()), Is.False);
            End(session);
            Open(session);
            Assert.That(Guard("earlyJoaquinVisit", session.GetSnapshot()), Is.False);
            Assert.That(Guard("notEarlyJoaquinVisit", session.GetSnapshot()), Is.True);
            Assert.That(Guard("joaquinAlreadyToldFear", session.GetSnapshot()), Is.True);
        }

        static bool Guard(string guard, CaseSnapshot snapshot)
        {
            return DialogueGuards.IsMet(guard, snapshot.ActiveDialogueId, RootId, snapshot);
        }

        [Test]
        public void UnknownGuardIsRejectedByValidationAndRuntimeEvenWithFalseConditions()
        {
            var definition = Fixture();
            var branch = definition.dialogues[0].nodes[0].choices[0].branches[0];
            branch.guard = "FIXTURE_UNKNOWN";
            branch.conditions.Add(Flag());
            var errors = new ContentValidator().Validate(definition);
            Assert.That(errors.Any(d => d.Severity == DiagnosticSeverity.Error &&
                d.Path.EndsWith(".guard") && d.Message == "UnknownGuard: FIXTURE_UNKNOWN"), Is.True);
            var session = Session(definition);
            Open(session);
            var error = Assert.Throws<InvalidOperationException>(() => View(session, definition));
            Assert.That(error.Message, Is.EqualTo("UnknownGuard: FIXTURE_UNKNOWN"));
            var result = session.Execute(new SelectChoiceCommand(ChoiceId));
            Assert.That(result.Error, Is.EqualTo("UnknownGuard: FIXTURE_UNKNOWN"));
            Assert.That(result.Snapshot.TakenChoices, Is.Empty);
        }

        [Test]
        public void InvalidDestinationFailsAtomicallyWithoutEffectsOrHistoryChanges()
        {
            var definition = Fixture();
            var branch = definition.dialogues[0].nodes[0].choices[0].branches[0];
            branch.to = "FIXTURE_MISSING";
            branch.effects.Add(Trust(-5));
            var session = Session(definition);
            Open(session);
            var before = session.GetSnapshot();
            var result = session.Execute(new SelectChoiceCommand(ChoiceId));
            Assert.That(result.Error, Is.EqualTo("UnknownDialogueNode: FIXTURE_MISSING"));
            Assert.That(result.Snapshot.TakenChoices, Is.Empty);
            Assert.That(result.Snapshot.TrustLossCharacters, Is.Empty);
            Assert.That(result.Snapshot.TrustByCharacter["elena"], Is.EqualTo(50));
            Assert.That(result.Snapshot.History.Count, Is.EqualTo(before.History.Count));
        }

        [Test]
        public void FailureAfterEffectsRollsBackNewCollectionsAndTrustLoss()
        {
            var definition = Fixture();
            definition.commitments.Add(new CommitmentDef
            {
                id = "FIXTURE_COMMITMENT",
                actorId = "elena",
                initialStatus = Statuses.Pending,
                requirements = new List<ConditionDef> { Flag() }
            });
            var branch = definition.dialogues[0].nodes[0].choices[0].branches[0];
            branch.to = "FIXTURE_DESTINATION";
            definition.dialogues[0].nodes.Add(new NodeDef
            {
                id = "FIXTURE_DESTINATION",
                @auto = "FIN"
            });
            branch.onceKeys.Add("FIXTURE_ONCE");
            branch.effects.Add(Trust(-5));
            branch.effects.Add(new EffectDef
            {
                op = EffectOps.SetCommitmentStatus,
                targetId = "FIXTURE_COMMITMENT",
                valueString = Statuses.Confirmed
            });
            var session = Session(definition);
            Open(session);
            Assert.That(session.Execute(new SelectChoiceCommand(ChoiceId)).Success, Is.False);
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.TrustByCharacter["elena"], Is.EqualTo(50));
            Assert.That(snapshot.TrustLossCharacters, Is.Empty);
            Assert.That(snapshot.TakenChoices, Is.Empty);
            Assert.That(snapshot.SessionTakenChoices, Is.Empty);
            Assert.That(snapshot.AppliedOnceKeys, Is.Empty);
            Assert.That(snapshot.SessionVisitedNodes, Is.EquivalentTo(new[] { RootId }));
            Assert.That(snapshot.DialogueProgress[DialogueId], Is.EquivalentTo(new[] { RootId }));
            Assert.That(snapshot.ActiveNodeId, Is.EqualTo(RootId));
        }

        [TestCase("reentry", ".reentryNodeId")]
        [TestCase("destination", ".to")]
        [TestCase("auto", ".auto")]
        [TestCase("repeat", ".repeat")]
        [TestCase("duplicate", ".id")]
        [TestCase("condition", ".op")]
        [TestCase("effect", ".op")]
        [TestCase("variant", ".op")]
        public void ContentValidationRejectsMalformedV3(string kind, string suffix)
        {
            var definition = Fixture();
            var dialogue = definition.dialogues[0];
            var root = dialogue.nodes[0];
            var choice = root.choices[0];
            switch (kind)
            {
                case "reentry": dialogue.reentryNodeId = "FIXTURE_MISSING"; break;
                case "destination": choice.branches[0].to = "FIXTURE_MISSING"; break;
                case "auto": root.@auto = "FIXTURE_AUTO"; break;
                case "repeat": choice.repeat = "FIXTURE_REPEAT"; break;
                case "duplicate": root.choices.Add(Choice(ChoiceId, "always", RootId)); break;
                case "condition":
                    choice.branches[0].conditions.Add(new ConditionDef { op = "FIXTURE_UNKNOWN" });
                    break;
                case "effect":
                    choice.branches[0].effects.Add(new EffectDef { op = "FIXTURE_UNKNOWN" });
                    break;
                case "variant":
                    choice.textVariants.Add(new TextVariantDef
                    {
                        conditions = new List<ConditionDef> { new ConditionDef { op = "FIXTURE_UNKNOWN" } }
                    });
                    break;
            }
            Assert.That(new ContentValidator().Validate(definition).Any(d =>
                d.Severity == DiagnosticSeverity.Error && d.Path.EndsWith(suffix)), Is.True);
        }

        [Test]
        public void ReachabilityIncludesReentryAndUnreachableOrDeadEndNodesOnlyWarn()
        {
            var definition = Fixture();
            var dialogue = definition.dialogues[0];
            dialogue.reentryNodeId = "FIXTURE_REENTRY";
            dialogue.nodes.Add(new NodeDef { id = "FIXTURE_REENTRY", @auto = "FIN" });
            dialogue.nodes.Add(new NodeDef { id = "FIXTURE_ORPHAN" });
            var diagnostics = new ContentValidator().Validate(definition);
            Assert.That(diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error), Is.False);
            Assert.That(diagnostics.Any(d => d.Severity == DiagnosticSeverity.Warning &&
                d.Path.Contains("FIXTURE_ORPHAN")), Is.True);
            Assert.That(diagnostics.Any(d => d.Path.Contains("FIXTURE_REENTRY")), Is.False);
        }

        [Test]
        public void RepositoryDeserializesV3FieldsWithExistingJsonUtilityPipeline()
        {
            var definition = Fixture("stateChange");
            var dialogue = definition.dialogues[0];
            dialogue.reentryNodeId = RootId;
            var root = dialogue.nodes[0];
            root.textVariants.Add(new TextVariantDef { text = "FIXTURE_VARIANT" });
            var choice = root.choices[0];
            choice.sourceChoices.Add("FIXTURE_TRACE");
            choice.branches[0].guard = "notAbuseKnown";
            choice.branches[0].onceKeys.Add("FIXTURE_ONCE");
            dialogue.nodes.Add(new NodeDef { id = "FIXTURE_FIN", @auto = "FIN" });
            var repository = new JsonCaseRepository(new FixtureTextSource(JsonUtility.ToJson(definition)),
                new ContentValidator());
            var loaded = repository.Load(definition.id);
            Assert.That(loaded.dialogues[0].reentryNodeId, Is.EqualTo(RootId));
            Assert.That(loaded.dialogues[0].nodes[1].@auto, Is.EqualTo("FIN"));
            Assert.That(loaded.dialogues[0].nodes[0].textVariants[0].text, Is.EqualTo("FIXTURE_VARIANT"));
            var loadedChoice = loaded.dialogues[0].nodes[0].choices[0];
            Assert.That(loadedChoice.repeat, Is.EqualTo("stateChange"));
            Assert.That(loadedChoice.branches[0].guard, Is.EqualTo("notAbuseKnown"));
            Assert.That(loadedChoice.branches[0].onceKeys, Does.Contain("FIXTURE_ONCE"));
            Assert.That(loadedChoice.sourceChoices, Does.Contain("FIXTURE_TRACE"));
        }

        sealed class FixtureTextSource : ICaseTextSource
        {
            readonly string json;
            internal FixtureTextSource(string json)
            {
                this.json = json;
            }
            public string GetJson(string caseId) => json;
        }

        [Test]
        public void LegacyDialogueKeepsNavigationImplicitReturnAndOnceKeyEffects()
        {
            var definition = Fixture();
            var dialogue = definition.dialogues[0];
            var root = dialogue.nodes[0];
            root.choices.Clear();
            root.choices.Add(new ChoiceDef
            {
                id = ChoiceId,
                text = "FIXTURE_LEGACY_MANAGEMENT",
                nextNodeId = "FIXTURE_TOPIC",
                onceKey = "FIXTURE_LEGACY_ONCE",
                effects = new List<EffectDef>
                {
                    new EffectDef
                    {
                        op = EffectOps.SetPreference,
                        targetId = "FIXTURE_PREFERENCE",
                        valueString = "FIXTURE_YES"
                    },
                    Trust(-2)
                }
            });
            root.choices.Add(new ChoiceDef { id = "FIXTURE_EXIT", endDialogue = true });
            var topic = new NodeDef { id = "FIXTURE_TOPIC", text = "FIXTURE_TOPIC_TEXT" };
            topic.choices.Add(new ChoiceDef { id = "FIXTURE_BACK", nextNodeId = RootId });
            dialogue.nodes.Add(topic);
            var session = Session(definition);
            Open(session);
            Pick(session);
            var view = View(session, definition);
            Assert.That(view.Text, Is.EqualTo("FIXTURE_TOPIC_TEXT"));
            Assert.That(view.Options.Select(x => x.ChoiceId), Does.Contain(ChoiceId));
            Pick(session);
            Assert.That(session.GetSnapshot().TrustByCharacter["elena"], Is.EqualTo(48));
            Assert.That(session.GetSnapshot().History.Last().Effects, Is.Empty);
            Pick(session, "FIXTURE_EXIT");
            Assert.That(View(session, definition), Is.Null);
            Assert.That(new ContentValidator().Validate(definition).Any(d =>
                d.Severity == DiagnosticSeverity.Error), Is.False);
        }
    }
}
