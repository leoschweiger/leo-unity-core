using leoschweiger.Core.Components;
using UnityEngine;

namespace leoschweiger.Core.Audio
{
    public class SoundEffectManager : Singleton<SoundEffectManager>
    {
        public void PlaySoundEffect(SoundEffect soundEffect)
        {
            var instance = new GameObject("Sound Effect").AddComponent<AudioSource>();
            instance.transform.SetParent(transform);
            instance.outputAudioMixerGroup = soundEffect.mixerGroup;
            var soundDuration = instance.PlaySoundEffectOneShot(soundEffect);
            Destroy(instance.gameObject, soundDuration);
        }
    }
}
