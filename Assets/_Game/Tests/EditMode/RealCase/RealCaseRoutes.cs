using NUnit.Framework;
using TrabajoSocial.Application;

namespace TrabajoSocial.Tests
{
    internal static class RealCaseRoutes
    {
        internal static void InterviewElena(RealCasePlayer player, string privacyChoice = "D_ELENA_Q028")
        {
            // Narrativa v3: la entrevista es un flujo ramificado sin menu de temas. Q007/Q020 -> miedo en casa,
            // DISCLOSE_F -> revelacion sensible (requiere confianza), Q028 -> explicar privacidad, Q011 -> expectativas.
            // Q022 (hablar con el equipo, aporta F_E_WANTS_SUPPORT) conduce a la revelacion; Q020 es la via alternativa.
            player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004", "D_ELENA_Q005",
                "D_ELENA_Q006", "D_ELENA_Q007", "D_ELENA_Q022", "D_ELENA_Q_DISCLOSE_F",
                privacyChoice, "D_ELENA_Q011");
        }

        internal static void ConsultJoaquin(RealCasePlayer player)
        {
            player.Talk("INV04", "D_JOAQUIN_Q001", "D_JOAQUIN_Q011", "D_JOAQUIN_Q006",
                "D_JOAQUIN_Q007", "D_JOAQUIN_Q008", "D_JOAQUIN_Q009", "D_JOAQUIN_Q010",
                "D_JOAQUIN_Q012");
        }

        internal static RealCasePlayer ReviewPlan(bool visit = false, string elenaPrivacyChoice = "D_ELENA_Q028")
        {
            var player = new RealCasePlayer();
            player.Do("INV01");
            InterviewElena(player, elenaPrivacyChoice);
            ConsultJoaquin(player);
            if (visit)
            {
                Visit(player);
            }

            player.Talk("INT03", "D_NEIGHBOR_SUPPORT_Q001");
            player.Talk("INT04", "D_PROTECTION_Q001");
            player.Talk("INT05", "D_MUNICIPAL_Q001");
            player.Talk("INT07", "D_MEDICAL_PLAN_Q001", "D_MEDICAL_PLAN_Q002", "D_MEDICAL_PLAN_Q003");
            player.Talk("INT06", "D_ELENA_PLAN_Q001", "D_ELENA_PLAN_Q010");
            player.Talk("INT08", "D_FOLLOW_Q001", "D_FOLLOW_Q002");
            FillReport(player);
            return player;
        }

        internal static void Visit(RealCasePlayer player)
        {
            var before = player.State.ElapsedMinutes;
            player.Do("INV09");
            Assert.That(player.State.CurrentLocationId, Is.EqualTo("home"));
            Assert.That(player.State.ElapsedMinutes - before, Is.EqualTo(30));
            var reopenedBefore = player.ReopenedMinutes;
            // v3: lo ya conocido por la llamada previa (F_J_MOB_SELF, F_J_LIMIT...) no se repite en la visita.
            player.TalkAvailable("INV09_TALK", "D_JOAQUIN_HOME_Q001", "D_JOAQUIN_HOME_Q003",
                "D_JOAQUIN_HOME_Q004", "D_JOAQUIN_HOME_Q005", "D_JOAQUIN_HOME_Q006",
                "D_JOAQUIN_HOME_Q007", "D_JOAQUIN_HOME_Q008", "D_JOAQUIN_HOME_Q009");
            foreach (var observation in new[] { "OBS_FRIDGE", "OBS_KITCHEN", "OBS_CANE", "OBS_BATH", "OBS_BED" })
            {
                player.Do(observation);
            }

            var returnMinute = player.State.ElapsedMinutes;
            player.Do("MOVE_RETURN");
            Assert.That(player.State.ElapsedMinutes - returnMinute, Is.EqualTo(30));
            // v3 may require paid interviews after BYE; the two journeys must still total exactly 60.
            Assert.That(player.State.ElapsedMinutes - before - 20 - 5 * 4 -
                (player.ReopenedMinutes - reopenedBefore), Is.EqualTo(60));
            Assert.That(player.State.CurrentLocationId, Is.EqualTo("hospital_office"));
        }

        internal static void FillReport(RealCasePlayer player)
        {
            foreach (var id in new[] { "F_ABUSE", "F_001", "F_J_FOOD", "F_PENSION",
                "F_E_MONEY", "F_E_NEAR", "F_J_NEAR", "F_DISTRESS" })
            {
                player.SelectFact(id);
            }

            foreach (var id in new[] { "R_ABUSE", "R_E_CARE", "R_J_CARE", "R_ECON", "R_DISTRESS" })
            {
                player.SelectRisk(id);
            }

            player.SelectSupport(SupportKind.Commitment, "C_N_FOOD");
            foreach (var id in new[] { "RE_PROTECTION", "RE_REVIEW", "RE_FOOD", "RE_PSYCH" })
            {
                player.SelectSupport(SupportKind.Resource, id);
            }

            player.SelectFollowUp("S_ELENA");
            player.SelectFollowUp("S_JOAQUIN");
            player.SelectFollowUp("S_PROTECTION");
            player.Relate("F_ABUSE", "R_ABUSE");
            player.Relate("F_J_FOOD", "R_J_CARE");
            player.Prioritize("R_ABUSE", "R_J_CARE", "R_ECON");
            player.SelectRecommendation("REC_REVIEW");
        }

        internal static void ArrangeDaughterMeeting(RealCasePlayer player)
        {
            player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            // INV05 cuesta 15; INV02 cuesta 20. Esta ruta alcanza 240 sin modificar el reloj.
            while (player.State.ElapsedMinutes % 20 != 0)
            {
                player.Talk("INV05");
            }

            // v3: las llamadas completas consumen mas tiempo real de caso; la reunion solo exige >= 240.
            if (player.State.ElapsedMinutes < 240)
            {
                player.AdvanceWithDoctorTo(240);
            }
        }
    }
}
