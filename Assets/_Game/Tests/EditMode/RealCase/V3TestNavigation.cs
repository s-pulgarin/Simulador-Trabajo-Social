using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    internal static class V3TestNavigation
    {
        const int SearchLimit = 2500;
        static readonly FieldInfo SessionState = typeof(CaseSession).GetField("state",
            BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly MethodInfo CloneState = typeof(CaseState).GetMethod("Clone",
            BindingFlags.Instance | BindingFlags.NonPublic);

        // Test-only fork: preserve engine semantics without exposing internals or mutating the live session.
        static CaseSession Fork(CaseSession source, CaseDefinition definition)
        {
            Assert.That(SessionState, Is.Not.Null, "TEST: update fork after CaseSession.state changed.");
            Assert.That(CloneState, Is.Not.Null, "TEST: update fork after CaseState.Clone changed.");
            var fork = GameServicesFactory.Create(definition).Session;
            SessionState.SetValue(fork, CloneState.Invoke(SessionState.GetValue(source), null));
            return fork;
        }

        internal static string Describe(CaseSnapshot state, string original)
        {
            return "CONTENIDO: dialogo=" + state.ActiveDialogueId + " nodo=" + state.ActiveNodeId +
                " ID original=" + original;
        }

        internal static bool Covers(ChoiceDef choice, string id)
        {
            return choice.id == id || choice.sourceChoices.Contains(id);
        }

        internal static CaseSession AtNode(CaseSession source, CaseDefinition definition,
            string dialogueId, string nodeId)
        {
            var fork = Fork(source, definition);
            var state = SessionState.GetValue(fork);
            typeof(CaseState).GetField("ActiveDialogueId", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(state, dialogueId);
            typeof(CaseState).GetField("ActiveNodeId", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(state, nodeId);
            return fork;
        }

        internal static BranchDef FirstEligible(ChoiceDef choice, string dialogueId, CaseSnapshot state)
        {
            var evaluator = new ConditionEvaluator();
            return choice.branches.FirstOrDefault(b => evaluator.AreAllMet(b.conditions, state) &&
                DialogueGuards.IsMet(b.guard, dialogueId, b.to, state));
        }

        internal static bool IsVisible(ChoiceDef choice, DialogueDef dialogue, CaseSnapshot state)
        {
            var source = dialogue.nodes.Single(n => n.choices.Contains(choice));
            return IsVisible(choice, dialogue, state, new HashSet<string> { source.id });
        }

        static bool IsVisible(ChoiceDef choice, DialogueDef dialogue, CaseSnapshot state, HashSet<string> seen)
        {
            var dialogueId = dialogue.id;
            var evaluator = new ConditionEvaluator();
            var eligible = choice.branches.Select(b => evaluator.AreAllMet(b.conditions, state) &&
                DialogueGuards.IsMet(b.guard, dialogueId, b.to, state)).ToList();
            var first = eligible.FindIndex(value => value);
            if (first < 0) return false;
            if (choice.repeat == "always") return true;
            var key = dialogueId + "/" + choice.id;
            if (choice.repeat == "onceSession" && state.SessionTakenChoices.Contains(key)) return false;
            var signature = first + ":" + string.Concat(eligible.Select(value => value ? "1" : "0"));
            if (!state.TakenChoices.TryGetValue(key, out var previous) || previous != signature) return true;
            if (state.SessionTakenChoices.Contains(key)) return false;
            var branch = choice.branches[first];
            if (branch.effects.Count > 0) return false;
            var node = dialogue.nodes.Single(n => n.id == branch.to);
            if (node.@auto == "FIN" || !seen.Add(node.id)) return false;
            try
            {
                return node.choices.Any(c => c.repeat != "always" && IsVisible(c, dialogue, state, seen));
            }
            finally
            {
                seen.Remove(node.id);
            }
        }

        internal static ChoiceDef VisibleTarget(CaseSession session, CaseDefinition definition, string id)
        {
            var state = session.GetSnapshot();
            var view = new DialogueService(new ConditionEvaluator()).GetView(state, definition);
            if (view == null) return null;
            var choices = definition.dialogues.Single(d => d.id == state.ActiveDialogueId)
                .nodes.SelectMany(n => n.choices).ToList();
            var visible = view.Options.Select(o => choices.Single(c => c.id == o.ChoiceId)).ToList();
            return visible.FirstOrDefault(c => c.id == id) ?? visible.FirstOrDefault(c => Covers(c, id) &&
                V3BranchSourceCoverage.Covers(state.ActiveDialogueId, c.id,
                    c.branches.IndexOf(FirstEligible(c, state.ActiveDialogueId, state)), id));
        }

        internal static List<string> Plan(CaseSession session, CaseDefinition definition, string id)
        {
            return Search(session, definition, id, false, false) ?? Search(session, definition, id, true, false);
        }

        static List<string> Search(CaseSession session, CaseDefinition definition, string id,
            bool allowEffects, bool farewell, string reopenAction = null)
        {
            var initial = session.GetSnapshot();
            if (string.IsNullOrEmpty(initial.ActiveDialogueId)) return null;
            var dialogue = definition.dialogues.Single(d => d.id == initial.ActiveDialogueId);
            var useful = new HashSet<string>(dialogue.nodes.Where(n => farewell
                ? n.@auto == "FIN" : n.choices.Any(c => Covers(c, id))).Select(n => n.id));
            var changed = true;
            while (changed)
            {
                changed = false;
                foreach (var node in dialogue.nodes)
                {
                    if (node.choices.SelectMany(c => c.branches).Any(b => useful.Contains(b.to)))
                        changed |= useful.Add(node.id);
                }
            }
            if (!useful.Contains(initial.ActiveNodeId)) return null;
            var queue = new Queue<Tuple<CaseSession, List<string>>>();
            var seen = new HashSet<string>();
            var service = new DialogueService(new ConditionEvaluator());
            queue.Enqueue(Tuple.Create(session, new List<string>()));
            while (queue.Count > 0)
            {
                var item = queue.Dequeue();
                var state = item.Item1.GetSnapshot();
                if (!seen.Add(Key(state))) continue;
                Assert.That(seen.Count, Is.LessThanOrEqualTo(SearchLimit),
                    Describe(state, id) + "; limite de busqueda (no implica contenido inalcanzable).");
                var view = service.GetView(state, definition);
                if (view == null) continue;
                var node = definition.dialogues.Single(d => d.id == state.ActiveDialogueId)
                    .nodes.Single(n => n.id == state.ActiveNodeId);
                if (farewell && node.@auto == "FIN")
                {
                    var reopened = Fork(item.Item1, definition);
                    if (reopened.Execute(new EndDialogueCommand()).Success &&
                        reopened.Execute(new PerformActionCommand(reopenAction)).Success &&
                        Plan(reopened, definition, id) != null) return item.Item2;
                }
                var target = farewell ? null : VisibleTarget(item.Item1, definition, id);
                if (target != null) return new List<string>(item.Item2) { target.id };
                if (view.AutoClose) continue;
                foreach (var option in view.Options)
                {
                    var fork = Fork(item.Item1, definition);
                    var result = fork.Execute(new SelectChoiceCommand(option.ChoiceId));
                    Assert.That(result.Success, Is.True, Describe(state, id) +
                        "; opcion visible rechazada " + option.ChoiceId + ": " + result.Error);
                    var next = fork.GetSnapshot();
                    if (!useful.Contains(next.ActiveNodeId ?? string.Empty)) continue;
                    if (!allowEffects && next.History.Last().Effects.Count > 0) continue;
                    queue.Enqueue(Tuple.Create(fork, new List<string>(item.Item2) { option.ChoiceId }));
                }
            }
            return null;
        }

        internal static List<string> ReopenPath(CaseSession session, CaseDefinition definition,
            string actionId, string id)
        {
            // The engine validates repeatability, location, conditions, status and remaining time.
            return Search(session, definition, id, false, true, actionId) ??
                Search(session, definition, id, true, true, actionId);
        }

        internal static string Next(CaseSession session, CaseDefinition definition, string id)
        {
            var route = Plan(session, definition, id);
            var view = new DialogueService(new ConditionEvaluator()).GetView(session.GetSnapshot(), definition);
            Assert.That(route, Is.Not.Null, Describe(session.GetSnapshot(), id) +
                (view != null && view.AutoClose ? "; AutoClose antes del tema." : "; tema no alcanzable."));
            return route[0];
        }

        internal static void Select(CaseSession session, CaseDefinition definition, string id)
        {
            var seen = new HashSet<string>();
            while (true)
            {
                Assert.That(seen.Add(Key(session.GetSnapshot())), Is.True,
                    Describe(session.GetSnapshot(), id) + "; ciclo al reevaluar la ruta.");
                var target = VisibleTarget(session, definition, id);
                var step = target?.id ?? Next(session, definition, id);
                var result = session.Execute(new SelectChoiceCommand(step));
                Assert.That(result.Success, Is.True, Describe(session.GetSnapshot(), id) + ": " + result.Error);
                if (target != null) return;
            }
        }

        static string Key(CaseSnapshot s)
        {
            return string.Join("|", new[]
            {
                s.ActiveDialogueId, s.ActiveNodeId, s.Status.ToString(), s.ElapsedMinutes.ToString(),
                string.Join(",", s.Facts.Keys.OrderBy(x => x)),
                string.Join(",", s.TrustByCharacter.OrderBy(x => x.Key)),
                string.Join(",", s.Preferences.OrderBy(x => x.Key)),
                string.Join(",", s.Flags.OrderBy(x => x.Key)),
                string.Join(",", s.Commitments.OrderBy(x => x.Key).Select(x => x.Key + ":" + x.Value.Status)),
                string.Join(",", s.Resources.OrderBy(x => x.Key).Select(x => x.Key + ":" + x.Value.Status)),
                string.Join(",", s.TakenChoices.OrderBy(x => x.Key)),
                string.Join(",", s.DialogueSessions.OrderBy(x => x.Key)),
                string.Join(",", s.DialogueProgress.OrderBy(x => x.Key)
                    .Select(x => x.Key + ":" + string.Join("/", x.Value.OrderBy(v => v)))),
                string.Join(",", s.SessionTakenChoices.OrderBy(x => x)),
                string.Join(",", s.SessionVisitedNodes.OrderBy(x => x)),
                string.Join(",", s.AppliedOnceKeys.OrderBy(x => x)),
                string.Join(",", s.TrustLossCharacters.OrderBy(x => x))
            });
        }
    }
}
