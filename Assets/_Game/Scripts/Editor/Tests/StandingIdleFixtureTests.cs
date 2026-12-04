using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEditor.Animations;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class StandingIdleFixtureTests
    {
        static GameObject Build(HospitalLayoutData layout, int characterIndex, out GameObject root)
        {
            var item = layout.elements.First(element => element.type == "character" &&
                element.characterIndex == characterIndex);
            root = new GameObject("FIXTURE_Idle");
            HospitalArtCharacters.Build(item, layout, root.transform, root.transform);
            return root.transform.Find("Npc_" + item.id).GetChild(0).gameObject;
        }

        [TestCase(6)]
        [TestCase(4)]
        public void StandingHospitalCharactersLoopIdleWithoutRootMotionFixture(int index)
        {
            GameObject root = null;
            try
            {
                var model = Build(HospitalLayoutLoader.Load(), index, out root);
                var animator = model.GetComponent<Animator>();
                Assert.That(animator, Is.Not.Null);
                Assert.That(animator.applyRootMotion, Is.False);
                Assert.That(animator.avatar != null && animator.avatar.isValid, Is.True);
                var controller = (AnimatorController)animator.runtimeAnimatorController;
                var state = controller.layers[0].stateMachine.defaultState;
                Assert.That(state.motion.name, Is.EqualTo("Idle"));
                Assert.That(((AnimationClip)state.motion).isLooping, Is.True);
            }
            finally
            {
                if (root != null) Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ReclinedElenaKeepsStaticPoseFixture()
        {
            var layout = HospitalLayoutLoader.Load();
            var root = new GameObject("FIXTURE_IdleElena");
            try
            {
                var bed = layout.elements.Single(item => item.asset.EndsWith("/hospital_bed.fbx"));
                var anchor = HospitalArtGeometry.Group("Prop_" + bed.id, root.transform);
                HospitalArtGeometry.Instantiate(bed.asset, anchor, "Visual",
                    bed.Position, bed.Rotation, bed.scale);
                var elena = layout.elements.Single(item => item.anchorKey == "Npc_elena");
                HospitalArtCharacters.Build(elena, layout, root.transform, root.transform);
                var model = root.transform.Find("Npc_" + elena.id).GetChild(0).gameObject;
                Assert.That(model.GetComponent<Animator>(), Is.Null);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
