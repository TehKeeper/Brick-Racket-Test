using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

//This sound manager system was written by me, Teh_Keeper, in another project and was taken from there
//Since it's my own intellectual property and can be considered as independent package
//I'd prefer to leave it's code style as it is
//Feel free to explore ;-)

namespace ArrowheadInteractive.Sound {
    [CreateAssetMenu(fileName = "Sound_Storage", menuName = "ScriptableObjects/Storage/Sound", order = 1)]
    public class SoundStorageScr : ScriptableObject {
        public SoundStorageData[] sounds;

        [ContextMenu("Auto-set key based on name (exclude brackets info)")]
        public void AutoSetKeyNoBrakcs() {
            SoundStorageData soundStorageData;
            for (int i = 0; i < sounds.Length; i++) {
                soundStorageData = sounds[i];
                if (string.IsNullOrEmpty(soundStorageData.key))
                    continue;

                if (!soundStorageData.clip) {
                    Debug.LogError($"Sound storage element [{i}] has no sound!");
                    continue;
                }


                soundStorageData.key = Regex.Replace(soundStorageData.clip.name, @"[(](\w|\s|\d)*[)]$", "");
            }

            HashSet<string> _sdKeys = new();
            for (int i = 0; i < sounds.Length; i++) {
                if (!_sdKeys.Add(sounds[i].key)) {
                    sounds[i].key += $" {i}";
                }
            }
        }

        [ContextMenu("Set Volume and Pitch to 1")]
        public void VolumeAndPitch1() {
            for (int i = 0; i < sounds.Length; i++) {
                sounds[i].volume = 1;
                sounds[i].pitch = 1;
            }
        }
    }
}