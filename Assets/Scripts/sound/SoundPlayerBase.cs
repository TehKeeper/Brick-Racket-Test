using System;
using UnityEngine;
using UnityEngine.Audio;

//This sound manager system was written by me, Teh_Keeper, in another project and was taken from there
//Since it's my own intellectual property and can be considered as independent package
//I'd prefer to leave it's code style as it is
//Feel free to explore ;-)

namespace ArrowheadInteractive.Sound {
    [Serializable]
    public abstract class SoundPlayerBase : MonoBehaviour {
        private AudioMixerGroup _mixer;
        protected AudioMixerGroup Mixer => _mixer ??= GetMixerByName(GetMixerName);

        private bool hasMixer = false;
        [Range(0, 1f)]
        [SerializeField] protected float volume = 1f;

        [SerializeField] protected bool mute;
        public bool Mute { get; protected set; }


        protected string VolumeKey => $"{GetMixerName}Volume";

        protected abstract string GetMixerName { get; }

        private AudioMixerGroup GetMixerByName(string mixerName) {
            AudioMixerGroup[] audioMixerGroups = Resources.LoadAll<AudioMixerGroup>("Sounds/MainAudioMixer");
            if (audioMixerGroups.Length == 0) {
                Debug.LogError("Cannot load mixer at Sounds/MainAudioMixer");
                return null;
            }

            for (int i = 0; i < audioMixerGroups.Length; i++) {
                if (audioMixerGroups[i].name == mixerName) {
                    hasMixer = true;
                    return audioMixerGroups[i];
                }
            }

            Debug.LogError( $"Cannot find mixer with name {mixerName}");
            return null;
        }

        public void SetMixerVolume(float t) {
            if (!hasMixer) {
                Debug.LogError("Cannot apply mixer volume, for mixer is null");
                return;
            }


            Mixer.audioMixer.SetFloat(VolumeKey, Mathf.Lerp(-80f, 0f, t));


            if (Mixer.audioMixer.GetFloat(VolumeKey, out float f)) {
                Debug.Log($"Mixer volume: {t}, real volume: {f}");
            }
            else {
                Debug.LogError($"Cannot find variable [{VolumeKey}]");
            }
        }

        public void MuteMixer(bool b) {
            if (!hasMixer) {
                Debug.LogError("Cannot apply mixer volume, for mixer is null");
                return;
            }

            Mute = b;
            Mixer.audioMixer.SetFloat(VolumeKey, b ? -80f : (volume - 1) * 80);
        }
    }
}