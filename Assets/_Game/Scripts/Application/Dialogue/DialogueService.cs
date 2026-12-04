using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public enum TrustLevel
    {
        VeryLow,
        Low,
        Medium,
        High,
        VeryHigh
    }
    public sealed class TrustLevelScale
    {
        readonly int[] thresholds;
        public TrustLevelScale(int low = 20, int medium = 40, int high = 60, int veryHigh = 80)
        {
            if (low < 0 || low >= medium || medium >= high || high >= veryHigh ||
                veryHigh > 100) throw new ArgumentException("Trust thresholds must increase within 0..100.");
            thresholds = new[]
            {
                low, medium, high, veryHigh
            }
            ;
        }
        public TrustLevel GetLevel(int trust) => (TrustLevel)thresholds.Count(x => trust >= x);
    }
    public sealed class DialogueOptionViewModel
    {
        public string ChoiceId
        {
            get;
        }
        public string Text
        {
            get;
        }
        public int Index
        {
            get;
        }
        internal DialogueOptionViewModel(ChoiceDef choice, string text, int index)
        {
            ChoiceId = choice.id;
            Text = text;
            Index = index;
        }
    }
    public sealed class DialogueViewModel
    {
        public string SpeakerId
        {
            get;
        }
        public string SpeakerName
        {
            get;
        }
        public string Text
        {
            get;
        }
        public TrustLevel TrustLevel
        {
            get;
        }
        public IReadOnlyList<DialogueOptionViewModel> Options
        {
            get;
        }
        public bool CanExit => true;
        public string DialogueId
        {
            get;
        }
        public string NodeId
        {
            get;
        }
        public bool IsReentry
        {
            get;
        }
        public bool AutoClose
        {
            get;
        }
        internal DialogueViewModel(CharacterDef speaker, NodeDef node, TrustLevel level,
            IEnumerable<ChoiceDef> options, DialogueDef dialogue, CaseSnapshot snapshot,
            IConditionEvaluator evaluator, bool usesBranches)
        {
            SpeakerId = speaker.id;
            SpeakerName = speaker.name;
            Text = usesBranches
                ? DialogueBranches.ResolveText(node.text, node.textVariants, snapshot, evaluator) : node.text;
            TrustLevel = level;
            DialogueId = dialogue.id;
            NodeId = node.id;
            IsReentry = usesBranches && !string.IsNullOrEmpty(dialogue.reentryNodeId) &&
                snapshot.DialogueSessions.TryGetValue(dialogue.id, out var sessions) && sessions > 1;
            Options = options.Select((x, index) => new DialogueOptionViewModel(x, usesBranches
                ? DialogueBranches.ResolveText(x.text, x.textVariants, snapshot, evaluator) : x.text, index))
                .ToList().AsReadOnly();
            AutoClose = Options.Count == 0;
        }
    }
    public sealed class DialogueService
    {
        readonly IConditionEvaluator evaluator;
        readonly TrustLevelScale scale;
        public DialogueService(IConditionEvaluator evaluator, TrustLevelScale scale = null)
        {
            this.evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
            this.scale = scale ?? new TrustLevelScale();
        }
        public DialogueViewModel GetView(CaseSnapshot snapshot, CaseDefinition definition)
        {
            if (string.IsNullOrEmpty(snapshot.ActiveDialogueId)) return null;
            var dialogue = definition.dialogues.Single(x => x.id == snapshot.ActiveDialogueId);
            var node = dialogue.nodes.Single(x => x.id == snapshot.ActiveNodeId);
            var speaker = definition.characters.Single(x => x.id == dialogue.characterId);
            var usesBranches = DialogueBranches.UsesBranches(dialogue);
            var options = usesBranches ? DialogueBranches.VisibleChoices(dialogue, node, snapshot, evaluator)
                : new DialogueNavigation(dialogue).VisibleChoices(node, snapshot, evaluator);
            return new DialogueViewModel(speaker, node, scale.GetLevel(snapshot.TrustByCharacter[speaker.id]),
                options, dialogue, snapshot, evaluator, usesBranches);
        }
    }
}
