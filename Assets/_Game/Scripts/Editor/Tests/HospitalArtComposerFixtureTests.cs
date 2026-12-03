using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalArtComposerFixtureTests
    {
        [Test]
        public void LayoutReferencesExistingAssetsWithPositiveInventorySizes()
        {
            var layout = HospitalLayoutLoader.Load();
            foreach (var item in layout.elements.Where(item => !string.IsNullOrEmpty(item.asset)))
            {
                Assert.That(File.Exists(item.asset), Is.True, item.id + ": " + item.asset);
                Assert.That(item.assetSize.x, Is.GreaterThan(0f), item.id);
                Assert.That(item.assetSize.y, Is.GreaterThan(0f), item.id);
                Assert.That(item.assetSize.z, Is.GreaterThan(0f), item.id);
            }
            foreach (var file in new[] { "wall_1.fbx", "wall_column.fbx", "floor_1.fbx" })
            {
                Assert.That(File.Exists(HospitalArtRules.ModelRoot + file), Is.True, file);
            }
            Assert.That(File.Exists(HospitalArtRules.CharacterRoot + "Animations/Idle.anim"), Is.True);
        }

        [Test]
        public void HospitalUsesOnlyApprovedUniqueCharacters()
        {
            var characters = HospitalLayoutLoader.Load().elements.Where(item => item.type == "character").ToArray();
            Assert.That(characters.Length, Is.EqualTo(3));
            Assert.That(characters.Single(item => item.anchorKey == "Npc_elena").characterIndex, Is.EqualTo(9));
            Assert.That(characters.Single(item => item.anchorKey == "Npc_doctor").characterIndex, Is.EqualTo(6));
            Assert.That(characters.Single(item => item.room == "reception").characterIndex, Is.EqualTo(4));
            Assert.That(characters.Select(item => item.characterIndex).Distinct().Count(), Is.EqualTo(3));
            foreach (var character in characters)
            {
                Assert.That(File.Exists(HospitalArtRules.CharacterPath(character.characterIndex)), Is.True);
            }
        }

        [Test]
        public void ClothingMapSelectsGarmentsAndPreservesSkinHairShoesPantsFixture()
        {
            var names = new[]
            {
                "FIXTURE_Shirt", "FIXTURE_Jacket", "FIXTURE_Skin", "FIXTURE_Hair",
                "FIXTURE_Shoes", "FIXTURE_Pants", "FIXTURE_Shirt", "FIXTURE_Head_Coat", null
            };
            var map = HospitalArtRules.DoctorClothingMap(names);
            Assert.That(map.Keys, Is.EquivalentTo(new[] { "FIXTURE_Shirt", "FIXTURE_Jacket" }));
            Assert.That(map["FIXTURE_Shirt"], Is.EqualTo("Character06_Doctor_FIXTURE_Shirt.mat"));
        }

        [Test]
        public void SharedAtlasIsNotMistakenForClothingFixture()
        {
            var map = HospitalArtRules.DoctorClothingMap(new[] { "FIXTURE_Characters Material" });
            Assert.That(map, Is.Empty);
        }

        [Test]
        public void SeatedPoseExtendsLegsOverMattressFixture()
        {
            Assert.That(HospitalArtRules.SeatedAngles(HumanBodyBones.LeftUpperLeg).x, Is.EqualTo(-80f));
            Assert.That(HospitalArtRules.SeatedAngles(HumanBodyBones.RightUpperLeg).x, Is.EqualTo(-80f));
            Assert.That(HospitalArtRules.SeatedAngles(HumanBodyBones.LeftLowerLeg).x, Is.EqualTo(10f));
            Assert.That(HospitalArtRules.SeatedAngles(HumanBodyBones.RightLowerLeg).x, Is.EqualTo(10f));
            Assert.That(HospitalArtRules.SeatedAngles(HumanBodyBones.Spine).x, Is.EqualTo(-12f));
        }
    }
}
