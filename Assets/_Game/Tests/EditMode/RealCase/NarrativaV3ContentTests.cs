using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TrabajoSocial.Application;

namespace TrabajoSocial.Tests
{
    public sealed class NarrativaV3ContentTests
    {
        [Test]
        public void PlanningOriginalDoctorChoiceDoesNotMutateTheSession()
        {
            var player = new RealCasePlayer();
            player.Do("INV02");
            var before = player.State;
            var route = V3TestNavigation.Plan(player.Session, player.Definition, "D_DOCTOR_Q002");
            Assert.That(route, Is.Not.Null.And.Not.Empty);
            Assert.That(player.State.ActiveNodeId, Is.EqualTo(before.ActiveNodeId));
            Assert.That(player.State.History.Count, Is.EqualTo(before.History.Count));
            Assert.That(player.State.Facts, Is.EquivalentTo(before.Facts));
            Assert.That(player.State.TakenChoices, Is.EquivalentTo(before.TakenChoices));
            player.Topic("D_DOCTOR_Q002");
            Assert.That(player.State.Facts.Keys, Is.SupersetOf(new[] { "F_001", "F_002", "F_003" }));
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(before.ElapsedMinutes));
        }

        [Test]
        public void VisibleV3ChoiceIsExecutedDirectly()
        {
            var player = new RealCasePlayer();
            player.Do("INV02");
            var choice = player.Services.Dialogue.GetView(player.State, player.Definition).Options[0].ChoiceId;
            var count = player.State.History.Count;
            player.Choose(choice);
            Assert.That(player.State.History.Count, Is.EqualTo(count + 1));
            Assert.That(player.State.History.Last().ChoiceId, Is.EqualTo(choice));
        }

        [Test]
        public void FinReportsOriginalIdInsteadOfSearchingThroughFarewell()
        {
            var player = new RealCasePlayer();
            player.Do("INV02");
            player.Choose("MED_001_R01");
            player.Choose("MED_002_R03");
            Assert.That(player.Services.Dialogue.GetView(player.State, player.Definition).AutoClose, Is.True);
            var error = Assert.Throws<AssertionException>(() => player.Topic("D_DOCTOR_Q002"));
            Assert.That(error.Message, Does.Contain("CONTENIDO").And.Contain("D_DOCTOR")
                .And.Contain("BYE").And.Contain("D_DOCTOR_Q002").And.Contain("AutoClose"));
        }

        [Test]
        public void OriginalLaterVisitConfirmationUsesTheLaterBranchAndPaysForReopening()
        {
            var player = new RealCasePlayer();
            player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            var before = player.State.ElapsedMinutes;
            player.Talk("INV04", "D_JOAQUIN_Q001", "D_JOAQUIN_Q012");
            Assert.That(player.State.Flags["visit_permission"], Is.EqualTo("yes"));
            Assert.That(player.State.AppliedOnceKeys, Does.Contain("D_JOAQUIN_Q012_ONCE"));
            Assert.That(player.State.AppliedOnceKeys, Does.Not.Contain("D_JOAQUIN_Q003_ONCE"));
            Assert.That(player.State.DialogueSessions["D_JOAQUIN"], Is.EqualTo(2));
            // Q012 is authored only for a later call; both interviews legitimately cost 15 minutes.
            Assert.That(player.State.ElapsedMinutes - before, Is.EqualTo(30));
        }

        [Test]
        public void AllTwentyTwoDialoguesHaveValidEntryAndReentry()
        {
            var definition = new RealCasePlayer().Definition;
            Assert.That(definition.dialogues.Count, Is.EqualTo(22));
            Assert.That(definition.dialogues.Select(d => d.id).Distinct().Count(), Is.EqualTo(22));
            foreach (var dialogue in definition.dialogues)
            {
                var ids = dialogue.nodes.Select(n => n.id).ToArray();
                Assert.That(ids, Does.Contain(dialogue.entryNodeId), dialogue.id + "/entry");
                if (!string.IsNullOrEmpty(dialogue.reentryNodeId))
                    Assert.That(ids, Does.Contain(dialogue.reentryNodeId), dialogue.id + "/reentry");
            }
        }

        [TestCaseSource(typeof(NarrativaV3SourceCoverage), nameof(NarrativaV3SourceCoverage.Entries))]
        public void EveryOriginalFunctionalChoiceIsCovered(string entry)
        {
            var parts = entry.Split('/');
            var dialogue = new RealCasePlayer().Definition.dialogues.Single(d => d.id == parts[0]);
            Assert.That(dialogue.nodes.SelectMany(n => n.choices).SelectMany(c => c.sourceChoices),
                Does.Contain(parts[1]), "CONTENIDO: sourceCoverage sin sourceChoices: " + entry);
        }

        [Test]
        public void EveryNodeIsReachableFromEntryOrReentryIgnoringConditions()
        {
            foreach (var dialogue in new RealCasePlayer().Definition.dialogues)
            {
                var visited = new HashSet<string>();
                var queue = new Queue<string>(new[] { dialogue.entryNodeId, dialogue.reentryNodeId }
                    .Where(id => !string.IsNullOrEmpty(id)));
                while (queue.Count > 0)
                {
                    var id = queue.Dequeue();
                    if (!visited.Add(id)) continue;
                    var node = dialogue.nodes.Single(n => n.id == id);
                    foreach (var branch in node.choices.SelectMany(c => c.branches)) queue.Enqueue(branch.to);
                }
                Assert.That(visited, Is.EquivalentTo(dialogue.nodes.Select(n => n.id)),
                    "CONTENIDO: nodos inalcanzables en " + dialogue.id);
            }
        }

        [Test]
        public void OnlyFinNodesMayHaveNoChoicesAndAllGuardsAreKnown()
        {
            foreach (var dialogue in new RealCasePlayer().Definition.dialogues)
            {
                foreach (var node in dialogue.nodes)
                {
                    var path = dialogue.id + "/" + node.id;
                    if (node.choices.Count == 0) Assert.That(node.@auto, Is.EqualTo("FIN"), path);
                    foreach (var choice in node.choices)
                    {
                        Assert.That(choice.branches, Is.Not.Empty, path + "/" + choice.id);
                        foreach (var branch in choice.branches)
                            Assert.That(DialogueGuards.IsKnown(branch.guard), Is.True,
                                path + "/" + choice.id + ": guard=" + branch.guard);
                    }
                }
            }
        }

        [Test]
        public void OptionsHaveDistinctNonemptyConversationalText()
        {
            foreach (var dialogue in new RealCasePlayer().Definition.dialogues)
            {
                foreach (var node in dialogue.nodes)
                {
                    var path = dialogue.id + "/" + node.id;
                    var texts = node.choices.Select(c => Normalize(c.text)).ToArray();
                    Assert.That(texts.All(t => t.Length > 0), Is.True, path + ": opcion vacia");
                    Assert.That(texts.Distinct().Count(), Is.EqualTo(texts.Length), path + ": texto duplicado");
                    foreach (var choice in node.choices)
                    {
                        foreach (var text in new[] { choice.text }.Concat(choice.textVariants.Select(v => v.text)))
                        {
                            var normalized = Normalize(text);
                            Assert.That(normalized, Is.Not.Empty, path + "/" + choice.id);
                            Assert.That(Regex.IsMatch(normalized.Trim('¿', '¡', '?', '!', '.', '…'),
                                @"^(volver (a|al|a los) (temas|men[uú]( de temas)?)|men[uú] de temas|" +
                                @"elegir tema|seleccionar tema|de qu[eé] (quiere|quieres|desea) hablar|" +
                                @"qu[eé] tema (quiere|quieres|desea) (tratar|hablar))$"),
                                Is.False, path + "/" + choice.id + ": menu generico");
                        }
                    }
                }
            }
        }

        static string Normalize(string text)
        {
            return Regex.Replace((text ?? string.Empty).Trim().ToLowerInvariant(), @"\s+", " ");
        }
    }
}
