using System;
using UnityEngine;

namespace ArrowheadInteractive.Sound {
    [Serializable]
    public class SoundStorageData {
        public string key;
        public AudioClip clip;

        [Range(0, 1)]
        public float volume = 1;

        [Header("Pitch")]
        [Range(-3, 3)]
        public float pitch = 1;

        [Range(0, 1)]
        public float modulationDelta = 0;

        [Space]
        public bool loop;

        public bool interupt = true;
    }
}