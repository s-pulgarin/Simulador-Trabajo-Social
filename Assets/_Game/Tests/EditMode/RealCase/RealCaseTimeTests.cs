using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseTimeTests
    {
        [Test]
        public void ActionExceedingRemainingTime_IsRejectedWithoutChargingOrEffects()
        {
            var player = new RealCasePlayer();
            player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            player.Talk("INV05");
            player.AdvanceWithDoctorTo(475);
            var before = player.State;
            var result = player.Session.Execute(new PerformActionCommand("INV02"));
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo("InsufficientTime"));
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(475));
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Active));
            Assert.That(player.State.History.Count, Is.EqualTo(before.History.Count));
            Assert.That(player.State.CompletedActions, Is.EquivalentTo(before.CompletedActions));
            Assert.That(player.State.Facts.Keys, Is.EquivalentTo(before.Facts.Keys));
            Assert.That(player.State.ActiveDialogueId, Is.Null);
        }

        [Test]
        public void TimeLimit_ClosesButAllowsDossierEditingAndSubmission()
        {
            var player = new RealCasePlayer();
            player.Talk("INV02", "D_DOCTOR_Q003");
            player.AdvanceWithDoctorTo(480);
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Closing));
            Assert.That(player.State.RemainingMinutes, Is.Zero);
            Assert.That(player.State.FinalReport, Is.Null);
            Assert.That(player.Session.Execute(new PerformActionCommand("INV02")).Success, Is.False);
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(480));
            player.SelectFact("F_001");
            player.SelectRisk("R_E_CARE");
            player.SelectFollowUp("S_ELENA");
            player.SelectRecommendation("REC_REVIEW");
            player.Submit();
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Finished));
            Assert.That(player.State.FinalReport.SelectedFactIds, Does.Contain("F_001"));
            Assert.That(player.State.FinalReport.IdentifiedRiskIds, Does.Contain("R_E_CARE"));
            Assert.That(player.State.FinalReport.FollowUpIds, Does.Contain("S_ELENA"));
            Assert.DoesNotThrow(() => player.Evaluate());
        }

        [Test]
        public void DaughterMeeting_RequiresRealAppointmentAndNoon()
        {
            var player = new RealCasePlayer();
            player.At("hospital_office");
            Assert.That(player.Session.Execute(new PerformActionCommand("INV05_MEET")).Success, Is.False);
            player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            Assert.That(player.State.Flags["daughter_meeting"], Is.EqualTo("yes"));
            player.AdvanceWithDoctorTo(235);
            player.At("hospital_office");
            var before = player.State.ElapsedMinutes;
            Assert.That(player.Services.Actions.GetAvailableActions(player.State, player.Definition)
                .Select(a => a.Id), Does.Not.Contain("INV05_MEET"));
            Assert.That(player.Session.Execute(new PerformActionCommand("INV05_MEET")).Success, Is.False);
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(before));
            // Otra sesion alcanza exactamente 240 mediante acciones reales de 15 y 20 minutos.
            var boundary = new RealCasePlayer();
            boundary.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            boundary.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            boundary.Talk("INV05");
            boundary.Talk("INV05");
            boundary.Talk("INV05");
            boundary.AdvanceWithDoctorTo(240);
            boundary.At("hospital_office");
            Assert.That(boundary.State.MinuteOfDay, Is.EqualTo(720));
            Assert.That(boundary.Services.Actions.GetAvailableActions(boundary.State, boundary.Definition)
                .Select(a => a.Id), Does.Contain("INV05_MEET"));
            boundary.Talk("INV05_MEET");
            var noAppointment = new RealCasePlayer();
            noAppointment.AdvanceWithDoctorTo(240);
            noAppointment.At("hospital_office");
            Assert.That(noAppointment.Session.Execute(new PerformActionCommand("INV05_MEET")).Success, Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TaxiEvent_FiresExactlyOnce_AtBoundaryOrAcrossThirtyMinuteJump(bool jump)
        {
            var player = new RealCasePlayer();
            if (jump)
            {
                player.Do("INV01");
                player.AdvanceWithDoctorTo(170);
            }
            else
            {
                player.AdvanceWithDoctorTo(160);
            }

            Assert.That(player.State.FiredEvents, Is.Empty);
            Assert.That(player.State.Facts.ContainsKey("F_TAXI"), Is.False);
            player.Talk(jump ? "INT05_HOMECARE" : "INV02");
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(jump ? 200 : 180));
            Assert.That(player.State.FiredEvents.Count(id => id == "EV_TAXI"), Is.EqualTo(1));
            Assert.That(player.State.PendingEvents.Count(e => e.Id == "EV_TAXI"), Is.EqualTo(1));
            Assert.That(player.State.Facts.Keys.Count(id => id == "F_TAXI"), Is.EqualTo(1));
            Assert.That(player.State.History.SelectMany(h => h.Effects)
                .Count(e => e.StartsWith("addFact:F_TAXI:")), Is.EqualTo(1));
            player.Talk("INV02");
            Assert.That(player.State.FiredEvents.Count, Is.EqualTo(1));
            Assert.That(player.State.PendingEvents.Count, Is.EqualTo(1));
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Active));
            Assert.That(player.State.FinalReport, Is.Null);
            Assert.That(string.IsNullOrEmpty(player.State.ReportDraft.RecommendationId), Is.True);
        }
    }
}
