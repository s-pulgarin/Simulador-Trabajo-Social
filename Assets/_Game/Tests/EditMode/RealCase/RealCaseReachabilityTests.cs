using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseReachabilityTests
    {
        private static readonly string[] ActionIds =
        {
            "INV01", "INV02", "INV03", "INV04", "INV05", "INV05_MEET", "INV06", "INV07",
            "INV08", "INV08_HOME", "INV09", "INV09_TALK", "MOVE_RETURN", "OBS_FRIDGE",
            "OBS_KITCHEN", "OBS_CANE", "OBS_BATH", "OBS_BED", "INT01", "INT02", "INT03",
            "INT03_HOME", "INT04", "INT05", "INT05_HOMECARE", "INT05_TEMP", "INT06", "INT07", "INT08",
            "WAIT", "INV05_TAXI"
        };

        [Test]
        public void KnownUnlockRoutes_CoverEveryActionAndDialogueInRealCatalog()
        {
            var player = new RealCasePlayer();
            Assert.That(ActionIds, Is.EquivalentTo(player.Definition.actions.Select(a => a.id)),
                "CONTENIDO: actualizar rutas conocidas para cubrir el catalogo completo de acciones.");
            Assert.That(player.Definition.actions.Select(a => a.dialogueId).Where(id => !string.IsNullOrEmpty(id)),
                Is.EquivalentTo(player.Definition.dialogues.Select(d => d.id)),
                "CONTENIDO: hay un dialogo sin accion de entrada o con entradas duplicadas.");
        }

        [TestCaseSource(nameof(ActionIds))]
        public void EachAction_HasAnExecutableUnlockRouteAndDialogueCanAlwaysEnd(string actionId)
        {
            var player = new RealCasePlayer();
            if (actionId != "INV01")
            {
                player.Do("INV01");
                RealCaseRoutes.InterviewElena(player);
                RealCaseRoutes.ConsultJoaquin(player);
                player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
                player.Talk("INV02", "D_DOCTOR_Q004");
            }

            var action = player.Definition.actions.Single(a => a.id == actionId);
            if (actionId == "INV05_MEET")
            {
                if (player.State.ElapsedMinutes < 240)
                {
                    player.AdvanceWithDoctorTo(240);
                }
            }

            if (actionId == "INV05_TAXI" && player.State.ElapsedMinutes < 120)
            {
                player.AdvanceWithDoctorTo(120);
            }

            if (action.locationId == "home")
            {
                player.Do("INV09");
            }

            player.Do(actionId);
            Assert.That(player.State.CompletedActions.ContainsKey(actionId), Is.True);
            if (!string.IsNullOrEmpty(player.State.ActiveDialogueId))
            {
                Assert.That(player.Services.Dialogue.GetView(player.State, player.Definition).CanExit, Is.True);
                var minute = player.State.ElapsedMinutes;
                player.End();
                Assert.That(player.State.ActiveDialogueId, Is.Null);
                Assert.That(player.State.ElapsedMinutes, Is.EqualTo(minute));
            }
        }

        [Test]
        public void EveryDialogueNode_HasAnUnconditionalExitCommand()
        {
            var player = new RealCasePlayer();
            foreach (var dialogue in player.Definition.dialogues)
            {
                foreach (var start in dialogue.nodes)
                {
                    // v3 exposes an unconditional EndDialogue command, including at auto FIN nodes.
                    var session = V3TestNavigation.AtNode(player.Session, player.Definition, dialogue.id, start.id);
                    var before = session.GetSnapshot();
                    var view = player.Services.Dialogue.GetView(before, player.Definition);
                    Assert.That(view.CanExit, Is.True, dialogue.id + "/" + start.id);
                    var result = session.Execute(new TrabajoSocial.Application.EndDialogueCommand());
                    Assert.That(result.Success, Is.True, "CONTENIDO: sin salida en " + dialogue.id + "/" + start.id);
                    Assert.That(result.Snapshot.ActiveDialogueId, Is.Null);
                    Assert.That(result.Snapshot.ElapsedMinutes, Is.EqualTo(before.ElapsedMinutes));
                    Assert.That(result.Snapshot.Facts, Is.EquivalentTo(before.Facts));
                }
            }
        }
    }
}
