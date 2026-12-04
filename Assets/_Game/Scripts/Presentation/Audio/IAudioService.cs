namespace TrabajoSocial.Presentation.Audio
{
    public enum AudioAmbience
    {
        None,
        Hospital,
        Home
    }

    public enum AudioCueId
    {
        Step1,
        Step2,
        Step3,
        Step4,
        UiClick,
        UiConfirm,
        DocOpen,
        DocClose,
        Notify,
        Event,
        PhoneRing,
        PhonePickup,
        Interact,
        Transition,
        PhoneRingback,
        PhoneConnect,
        PhoneHangup,
        NotifyProgress
    }

    public interface IAudioService
    {
        void PlayEffect(AudioCueId cue);
        void SetAmbience(AudioAmbience ambience);
        void PlayBlip(string speakerId);
        void StopBlips();
        void StartRingback();
        void StopRingback();
    }

    public interface IAudioConsumer
    {
        void BindAudio(IAudioService audio);
    }

    public sealed class NullAudioService : IAudioService
    {
        public void PlayBlip(string speakerId)
        {
        }

        public void StopBlips()
        {
        }

        public void StartRingback()
        {
        }

        public void StopRingback()
        {
        }

        public void PlayEffect(AudioCueId cue)
        {
        }

        public void SetAmbience(AudioAmbience ambience)
        {
        }
    }
}
