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
        Transition
    }

    public interface IAudioService
    {
        void PlayEffect(AudioCueId cue);
        void SetAmbience(AudioAmbience ambience);
    }

    public interface IAudioConsumer
    {
        void BindAudio(IAudioService audio);
    }

    public sealed class NullAudioService : IAudioService
    {
        public void PlayEffect(AudioCueId cue)
        {
        }

        public void SetAmbience(AudioAmbience ambience)
        {
        }
    }
}
