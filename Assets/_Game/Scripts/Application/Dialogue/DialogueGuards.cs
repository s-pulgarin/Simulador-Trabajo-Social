using System;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public static class DialogueGuards
    {
        static readonly string[] InitialElenaTopics = { "EL_010", "EL_020", "EL_030", "EL_050", "EL_PRIV" };

        public static bool IsKnown(string guard)
        {
            switch (guard ?? string.Empty)
            {
                case "":
                case "destinationNotVisitedEver":
                case "destinationNotVisitedSession":
                case "notAbuseKnown":
                case "priorElenaTrustLoss":
                case "initialElenaTopicsPending":
                case "initialElenaTopicsComplete":
                case "earlyJoaquinVisit":
                case "notEarlyJoaquinVisit":
                case "joaquinAlreadyToldFear":
                case "joaquinNotToldFear":
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsMet(string guard, string dialogueId, string destination, CaseSnapshot snapshot,
            bool freshInterview = false)
        {
            switch (guard ?? string.Empty)
            {
                case "": return true;
                case "destinationNotVisitedEver":
                    return !snapshot.DialogueProgress.TryGetValue(dialogueId, out var visited) ||
                        !visited.Contains(destination);
                case "destinationNotVisitedSession":
                    return freshInterview || !snapshot.SessionVisitedNodes.Contains(destination);
                case "notAbuseKnown": return !snapshot.Facts.ContainsKey("F_ABUSE");
                case "priorElenaTrustLoss": return snapshot.TrustLossCharacters.Contains("elena");
                case "initialElenaTopicsPending": return !ElenaTopicsComplete(snapshot);
                case "initialElenaTopicsComplete": return ElenaTopicsComplete(snapshot);
                case "earlyJoaquinVisit":
                    return !snapshot.DialogueSessions.TryGetValue("D_JOAQUIN", out var early) || early <= 1;
                case "notEarlyJoaquinVisit":
                    return snapshot.DialogueSessions.TryGetValue("D_JOAQUIN", out var later) && later > 1;
                case "joaquinAlreadyToldFear": return snapshot.TakenChoices.ContainsKey("D_JOAQUIN/JO_003_R03");
                case "joaquinNotToldFear": return !snapshot.TakenChoices.ContainsKey("D_JOAQUIN/JO_003_R03");
                default: throw new InvalidOperationException("UnknownGuard: " + guard);
            }
        }

        static bool ElenaTopicsComplete(CaseSnapshot snapshot)
        {
            return snapshot.DialogueProgress.TryGetValue("D_ELENA", out var visited) &&
                InitialElenaTopics.All(visited.Contains);
        }
    }
}
