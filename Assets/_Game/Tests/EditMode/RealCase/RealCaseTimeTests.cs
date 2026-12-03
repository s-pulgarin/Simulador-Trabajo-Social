using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseTimeTests
    {
        [Test]
        public void S10_SixteenWaits_ReachClosingAndAllowEmptyReport()
        {
            var player = new RealCasePlayer();
            for (var index = 1; index <= 16; index++)
            {
                player.Do("WAIT");
                Assert.That(player.State.ElapsedMinutes, Is.EqualTo(index * 30), "CONTENIDO: WAIT repetible");
            }

            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Closing));
            Assert.That(player.Session.Execute(new PerformActionCommand("WAIT")).Success, Is.False);
            player.Submit();
            Assert.That(player.Evaluate().Outcome, Is.EqualTo(Outcome.Insufficient));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void TaxiVariants_FireOnceAt120_WithAndWithoutJump(bool meeting, bool jump)
        {
            var player = new RealCasePlayer();
            if (meeting)
            {
                player.Talk("INV02", "D_DOCTOR_Q003");
                player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            }

            player.AdvanceTo(jump ? 110 : 100);
            Assert.That(player.State.FiredEvents, Is.Empty);
            if (jump)
            {
                player.Do("WAIT");
            }
            else
            {
                player.Talk("INV02");
            }

            var eventId = meeting ? "EV_TAXI_MEET" : "EV_TAXI";
            Assert.That(player.State.FiredEvents, Is.EquivalentTo(new[] { eventId }));
            Assert.That(player.State.PendingEvents.Count(e => e.Id == eventId), Is.EqualTo(1));
            player.Talk("INV05_TAXI", "D_TAXI_REPLY_Q002");
            Assert.That(player.State.Flags["taxi_replied"], Is.EqualTo("yes"));
            player.Do("WAIT");
            Assert.That(player.State.FiredEvents.Count, Is.EqualTo(1));
            Assert.That(player.State.PendingEvents.Count(e => e.Id == eventId), Is.EqualTo(1));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void DischargeAt300_FiresOnceUnlessReviewConfirmed(bool review, bool jump)
        {
            var player = new RealCasePlayer();
            player.Talk("INV02", "D_DOCTOR_Q002", "D_DOCTOR_Q004");
            if (review)
            {
                player.Talk("INT07", "D_MEDICAL_PLAN_Q001");
            }

            player.AdvanceTo(jump ? 290 : 280);
            Assert.That(player.State.FiredEvents, Does.Not.Contain("EV_DISCHARGE"));
            if (jump)
            {
                player.Do("WAIT");
            }
            else
            {
                player.Talk("INV02");
            }

            player.Do("WAIT");
            Assert.That(player.State.FiredEvents.Count(id => id == "EV_DISCHARGE"), Is.EqualTo(review ? 0 : 1));
            Assert.That(player.State.PendingEvents.Count(e => e.Id == "EV_DISCHARGE"),
                Is.EqualTo(review ? 0 : 1));
            Assert.That(player.State.Facts.ContainsKey("F_DISCHARGE_PRESSURE"), Is.EqualTo(!review));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void S16_TemporaryReservation_AlsoExpiresBeforeMedicalConfirmation(bool expired)
        {
            var player = RealCaseRoutes.ReviewPlan();
            player.Talk("INT05_TEMP", "D_TEMP_Q001");
            player.Talk("INT06", "D_ELENA_PLAN_Q004", "D_ELENA_PLAN_Q002", "D_ELENA_PLAN_Q013");
            player.AdvanceTo(expired ? 340 : 330);
            player.Talk("INT07", expired ? "D_MEDICAL_PLAN_Q006" : "D_MEDICAL_PLAN_Q005");
            Assert.That(player.State.Resources["RE_TEMP"].Status,
                Is.EqualTo(expired ? Statuses.Rejected : Statuses.Confirmed),
                "CONTENIDO: confirmacion medica de RE_TEMP en minuto " + player.State.ElapsedMinutes);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void S16_AvailabilityWindows_ApplyAtBoundary(bool expired)
        {
            var food = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(food);
            RealCaseRoutes.ConsultJoaquin(food);
            food.AdvanceTo(expired ? 270 : 260);
            food.Talk("INT05", expired ? "D_MUNICIPAL_Q002" : "D_MUNICIPAL_Q001");
            Assert.That(food.State.Resources["RE_FOOD"].Status,
                Is.EqualTo(expired ? Statuses.Conditional : Statuses.Confirmed),
                "CONTENIDO: ventana RE_FOOD en minuto " + food.State.ElapsedMinutes);
            var temporary = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(temporary);
            temporary.AdvanceTo(expired ? 330 : 320);
            temporary.Talk("INT05_TEMP", expired ? "D_TEMP_Q002" : "D_TEMP_Q001");
            Assert.That(temporary.State.Resources["RE_TEMP"].Status,
                Is.EqualTo(expired ? Statuses.Rejected : Statuses.Conditional),
                "CONTENIDO: reserva RE_TEMP en minuto " + temporary.State.ElapsedMinutes);
            var neighbor = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(neighbor);
            RealCaseRoutes.ConsultJoaquin(neighbor);
            neighbor.AdvanceTo(expired ? 405 : 395);
            neighbor.Talk("INT03", expired ? "D_NEIGHBOR_SUPPORT_Q002" : "D_NEIGHBOR_SUPPORT_Q001");
            Assert.That(neighbor.State.Commitments["C_N_FOOD"].Status,
                Is.EqualTo(expired ? Statuses.Conditional : Statuses.Confirmed),
                "CONTENIDO: ventana C_N_FOOD en minuto " + neighbor.State.ElapsedMinutes);
        }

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
            player.Talk("INV02", "D_DOCTOR_Q002");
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
            Assert.That(boundary.State.ElapsedMinutes, Is.EqualTo(260), "CONTENIDO: reunion cuesta 20");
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
                player.AdvanceWithDoctorTo(110);
            }
            else
            {
                player.AdvanceWithDoctorTo(100);
            }

            Assert.That(player.State.FiredEvents, Is.Empty);
            Assert.That(player.State.Facts.ContainsKey("F_TAXI"), Is.False);
            player.Talk(jump ? "INT05_HOMECARE" : "INV02");
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(jump ? 140 : 120));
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
