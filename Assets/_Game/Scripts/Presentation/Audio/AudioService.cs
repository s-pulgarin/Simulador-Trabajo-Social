using System;
using UnityEngine;

namespace TrabajoSocial.Presentation.Audio
{
    [DisallowMultipleComponent]
    public sealed class AudioService : MonoBehaviour, IAudioService
    {
        const float AmbienceVolume = 0.35f;
        const float FadeHalfDuration = 0.25f;
        static readonly string[] EffectNames =
        {
            "step_1", "step_2", "step_3", "step_4", "ui_click", "ui_confirm", "doc_open", "doc_close",
            "notify", "event", "phone_ring", "phone_pickup", "interact", "transition",
            "phone_ringback", "phone_connect", "phone_hangup", "notify_progress"
        };
        readonly AudioClip[] effects = new AudioClip[EffectNames.Length];
        AudioSource ambienceSource;
        AudioSource effectSource;
        AudioSource stepSource;
        AudioSource blips;
        AudioSource ringback;
        readonly AudioClip[] blipClips = new AudioClip[3];
        AudioClip hospital;
        AudioClip home;
        AudioClip pendingClip;
        bool fadingOut;

        void Awake() => EnsureSources();

        public void Initialize(Func<string, AudioClip> loadClip)
        {
            EnsureSources();
            ambienceSource.Stop();
            ambienceSource.clip = null;
            ambienceSource.volume = 0f;
            pendingClip = null;
            fadingOut = false;
            for (var i = 0; i < effects.Length; i++) effects[i] = loadClip?.Invoke("Audio/" + EffectNames[i]);
            StopBlips();
            StopRingback();
            for (var i = 0; i < blipClips.Length; i++)
                blipClips[i] = loadClip?.Invoke("Audio/blip_" + (i + 1));
            hospital = loadClip?.Invoke("Audio/amb_hospital");
            home = loadClip?.Invoke("Audio/amb_home");
        }

        void EnsureSources()
        {
            if (ambienceSource != null) return;
            ambienceSource = CreateSource(true);
            ambienceSource.volume = 0f;
            effectSource = CreateSource(false);
            stepSource = CreateSource(false);
            blips = CreateSource(false);
            blips.volume = 0.35f;
            ringback = CreateSource(false);
        }

        AudioSource CreateSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        public void PlayEffect(AudioCueId cue)
        {
            var index = (int)cue;
            if (!isActiveAndEnabled || index < 0 || index >= effects.Length || effects[index] == null) return;
            var footstep = index <= (int)AudioCueId.Step4;
            var source = footstep ? stepSource : effectSource;
            source.pitch = footstep ? UnityEngine.Random.Range(0.95f, 1.05f) : 1f;
            source.PlayOneShot(effects[index]);
        }

        public void PlayBlip(string speakerId)
        {
            if (!isActiveAndEnabled) return;
            EnsureSources();
            uint hash = 2166136261;
            foreach (var c in speakerId ?? string.Empty) hash = unchecked((hash ^ c) * 16777619);
            var pitch = 0.82f + hash % 10001 / 10000f * 0.4f;
            blips.pitch = pitch * UnityEngine.Random.Range(0.97f, 1.03f);
            var clip = blipClips[UnityEngine.Random.Range(0, blipClips.Length)];
            if (clip != null) blips.PlayOneShot(clip);
        }

        public void StopBlips()
        {
            if (blips != null) blips.Stop();
        }

        public void StartRingback()
        {
            EnsureSources();
            ringback.clip = effects[(int)AudioCueId.PhoneRingback];
            ringback.loop = true;
            if (isActiveAndEnabled && ringback.clip != null) ringback.Play();
        }

        public void StopRingback()
        {
            if (ringback == null) return;
            ringback.Stop();
            ringback.loop = false;
        }

        public void SetAmbience(AudioAmbience ambience)
        {
            EnsureSources();
            var clip = ambience == AudioAmbience.Hospital ? hospital :
                ambience == AudioAmbience.Home ? home : null;
            if (pendingClip == clip) return;
            pendingClip = clip;
            fadingOut = true;
            if (!UnityEngine.Application.isPlaying || !isActiveAndEnabled)
            {
                SwapAmbience();
                ambienceSource.volume = clip != null ? AmbienceVolume : 0f;
            }
        }

        void Update()
        {
            var delta = Time.unscaledDeltaTime * AmbienceVolume / FadeHalfDuration;
            ambienceSource.volume = Mathf.MoveTowards(ambienceSource.volume,
                fadingOut || pendingClip == null ? 0f : AmbienceVolume, delta);
            if (fadingOut && ambienceSource.volume <= 0f) SwapAmbience();
        }

        void SwapAmbience()
        {
            ambienceSource.Stop();
            ambienceSource.clip = pendingClip;
            fadingOut = false;
            if (pendingClip != null && isActiveAndEnabled) ambienceSource.Play();
        }

        void OnEnable()
        {
            if (ambienceSource != null && pendingClip != null) ambienceSource.Play();
        }

        void OnDisable()
        {
            if (ambienceSource == null) return;
            ambienceSource.Stop();
            effectSource.Stop();
            stepSource.Stop();
            StopBlips();
            StopRingback();
            ambienceSource.clip = pendingClip;
            ambienceSource.volume = pendingClip != null ? AmbienceVolume : 0f;
            fadingOut = false;
        }
    }
}
