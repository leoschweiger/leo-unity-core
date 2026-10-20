using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace leoschweiger.Core.Audio
{
    [Serializable]
    public class SoundEffect
    {
        public AudioMixerGroup mixerGroup;

        public List<AudioClip> clips;

        [Range(0f, 1f)]
        public float volume = .75f;

        [Range(0f, 1f)]
        public float volumeVariance = 0f;

        [Range(0f, 1f)]
        public float pitchVariance = 0f;

        [Range(0f, 2f)]
        public float pitch = 1f;

        [Range(0f, 1f)]
        public float probabilityOfPlaying = 1f;
    }

    public static class AudioSourceExtensions
    {
        public static float PlaySoundEffectOneShot(
            this AudioSource source,
            SoundEffect sound,
            float pitchMod = 1.0f
        )
        {
            Assert.IsNotNull(sound.mixerGroup, "SoundEffect is not assigned to a mixer group");

            if (sound.probabilityOfPlaying < Random.Range(0f, 1f))
                return 0;

            Assert.IsTrue(sound.clips.Count > 0, "SoundEffect does not have an assigned AudioClip");

            source.outputAudioMixerGroup = sound.mixerGroup;

            source.volume =
                sound.volume
                * (1f + Random.Range(-sound.volumeVariance / 2f, sound.volumeVariance / 2f));
            source.pitch =
                sound.pitch
                * (1f + Random.Range(-sound.pitchVariance / 2f, sound.pitchVariance / 2f));
            source.pitch *= pitchMod;

            var clip = sound.clips[Random.Range(0, sound.clips.Count)];

            source.PlayOneShot(clip);

            return clip.length / source.pitch;
        }
    }
}
