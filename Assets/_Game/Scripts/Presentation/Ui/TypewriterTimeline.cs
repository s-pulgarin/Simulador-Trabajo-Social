using System;
using System.Collections.Generic;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class TypewriterTimeline
    {
        readonly List<char> characters = new List<char>();
        readonly List<char> revealed = new List<char>();
        readonly float interval;
        double remaining;
        public int VisibleCharacters { get; private set; }
        public bool IsComplete => VisibleCharacters == characters.Count;
        public IReadOnlyList<char> NewCharacters => revealed.AsReadOnly();

        public TypewriterTimeline(string text, float charsPerSecond = 35f)
        {
            if (float.IsNaN(charsPerSecond) || float.IsInfinity(charsPerSecond) || charsPerSecond <= 0f)
                throw new ArgumentOutOfRangeException(nameof(charsPerSecond));
            interval = 1f / charsPerSecond;
            remaining = interval;
            // Ignore TMP formatting tags <...>; an unmatched '<' remains visible.
            text = text ?? string.Empty;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == '<')
                {
                    var end = text.IndexOf('>', i + 1);
                    if (end >= 0)
                    {
                        i = end;
                        continue;
                    }
                }
                characters.Add(text[i]);
            }
        }

        public void Advance(float dt)
        {
            revealed.Clear();
            if (IsComplete || float.IsNaN(dt) || float.IsInfinity(dt) || dt <= 0f) return;
            remaining -= dt;
            while (!IsComplete && remaining <= 0.000001)
            {
                var index = VisibleCharacters++;
                revealed.Add(characters[index]);
                remaining += interval + PauseAfter(index);
            }
        }

        float PauseAfter(int index)
        {
            var c = characters[index];
            if (c == '.' || c == '…')
            {
                var start = index;
                while (start > 0 && (characters[start - 1] == '.' || characters[start - 1] == '…')) start--;
                if (index + 1 < characters.Count &&
                    (characters[index + 1] == '.' || characters[index + 1] == '…')) return 0f;
                return c == '…' || index > start ? 0.32f : 0.28f;
            }
            if (c == ',') return 0.12f;
            if (c == ';' || c == ':') return 0.18f;
            if (c == '!' || c == '?')
            {
                if (index + 1 < characters.Count && "!?".IndexOf(characters[index + 1]) >= 0) return 0f;
                return 0.28f;
            }
            if (c == '\n') return 0.2f;
            return 0f;
        }

        public void Complete()
        {
            VisibleCharacters = characters.Count;
            revealed.Clear();
        }
    }
}
