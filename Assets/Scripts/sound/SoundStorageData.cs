using System;
using UnityEngine;

//This sound manager system was written by me, Teh_Keeper, in another project and was taken from there
//Since it's my own intellectual property and can be considered as independent package
//I'd prefer to leave it's code style as it is
//Feel free to explore ;-)

namespace ArrowheadInteractive.Sound {
    [Serializable]
    public class SoundStorageData {
        public string key;
        public AudioClip clip;

        [Range(0, 1)]
        [Tooltip("Default volume (1)")]
        public float volume = 1;

        [Header("Pitch")]
        [Range(-3, 3)]
        [Tooltip("Default pitch (1)")]
        public float pitch = 1;

        [Range(0, 1)]
        [Tooltip("Pitch delta adds to pitch randomly selected between (-modulation) and (modulation)")]

        public float modulationDelta = 0;

        [Space]
        [Tooltip("Play this sound over and over until stopped?")]
        public bool loop;

        [Tooltip("Can this sound be interrupted? If no, no same sound will be played until this one is done playing.\nIf you need to play same sounds simultaneously, use PlaySoundPooled()")]
        public bool interupt = true;
    }
}