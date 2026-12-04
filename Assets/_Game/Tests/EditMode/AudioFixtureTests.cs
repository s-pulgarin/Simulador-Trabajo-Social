using System;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Presentation.Audio;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Tests
{
    public sealed class AudioFixtureTests
    {
        GameObject fixtureRoot;

        [TearDown]
        public void TearDownFixture()
        {
            if (fixtureRoot != null) UnityEngine.Object.DestroyImmediate(fixtureRoot);
        }

        [TestCase("amb_hospital")]
        [TestCase("amb_home")]
        [TestCase("step_1")]
        [TestCase("step_2")]
        [TestCase("step_3")]
        [TestCase("step_4")]
        [TestCase("ui_click")]
        [TestCase("ui_confirm")]
        [TestCase("doc_open")]
        [TestCase("doc_close")]
        [TestCase("notify")]
        [TestCase("event")]
        [TestCase("phone_ring")]
        [TestCase("phone_pickup")]
        [TestCase("interact")]
        [TestCase("transition")]
        public void ResourceClipFixtureExistsAndHasDuration(string name)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + name);
            Assert.That(clip, Is.Not.Null, name);
            Assert.That(clip.length, Is.GreaterThan(0f), name);
            var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
            Assert.That(importer.defaultSampleSettings.loadType, Is.EqualTo(name.StartsWith("amb_",
                StringComparison.Ordinal) ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad));
        }

        [TestCase(AudioAmbience.Hospital, "amb_hospital")]
        [TestCase(AudioAmbience.Home, "amb_home")]
        public void AmbienceFixtureLoopsAndLastsAtLeastTenSeconds(AudioAmbience ambience, string name)
        {
            var clip = Resources.Load<AudioClip>("Audio/" + name);
            Assert.That(clip, Is.Not.Null);
            Assert.That(clip.length, Is.GreaterThanOrEqualTo(10f));
            var service = CreateFixture();
            service.Initialize(path => Resources.Load<AudioClip>(path));
            service.SetAmbience(ambience);
            var source = fixtureRoot.GetComponents<AudioSource>().Single(item => item.loop);
            Assert.That(source.clip, Is.SameAs(clip));
            Assert.That(source.playOnAwake, Is.False);
        }

        [Test]
        public void MissingClipsFixtureDoesNotThrow()
        {
            var service = CreateFixture();
            Assert.DoesNotThrow(() =>
            {
                foreach (AudioCueId cue in Enum.GetValues(typeof(AudioCueId))) service.PlayEffect(cue);
                service.Initialize(_ => null);
                foreach (AudioCueId cue in Enum.GetValues(typeof(AudioCueId))) service.PlayEffect(cue);
                service.PlayEffect((AudioCueId)(-1));
                service.SetAmbience(AudioAmbience.Hospital);
                service.SetAmbience(AudioAmbience.Home);
                service.SetAmbience(AudioAmbience.None);
                service.Initialize(null);
                IAudioService absent = new NullAudioService();
                absent.PlayEffect(AudioCueId.Notify);
                absent.SetAmbience(AudioAmbience.Hospital);
            });
            Assert.That(fixtureRoot.GetComponents<AudioSource>().Count(item => item.clip != null), Is.Zero);
        }

        [Test]
        public void RepeatedAmbienceChangesFixtureReuseOneSource()
        {
            var service = CreateFixture();
            service.Initialize(path => Resources.Load<AudioClip>(path));
            service.SetAmbience(AudioAmbience.Hospital);
            service.SetAmbience(AudioAmbience.Home);
            service.SetAmbience(AudioAmbience.Hospital);
            service.SetAmbience(AudioAmbience.Hospital);
            var sources = fixtureRoot.GetComponents<AudioSource>();
            Assert.That(sources.Count(item => item.loop && item.enabled), Is.EqualTo(1));
            Assert.That(sources.Count(item => item.clip != null), Is.EqualTo(1));
            Assert.That(sources.Single(item => item.loop).clip,
                Is.SameAs(Resources.Load<AudioClip>("Audio/amb_hospital")));
            Assert.That(fixtureRoot.GetComponents<AudioService>(), Has.Length.EqualTo(1));
            service.SetAmbience(AudioAmbience.None);
            Assert.That(sources.Single(item => item.loop).clip, Is.Null);
            Assert.That(sources.Single(item => item.loop).isPlaying, Is.False);
        }

        AudioService CreateFixture()
        {
            fixtureRoot = new GameObject("FIXTURE Audio");
            return fixtureRoot.AddComponent<AudioService>();
        }
    }
}
