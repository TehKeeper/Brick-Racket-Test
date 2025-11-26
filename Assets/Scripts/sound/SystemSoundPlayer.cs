using System.Collections.Generic;
using UnityEngine;

//This sound manager system was written by me, Teh_Keeper, in another project and was taken from there
//Since it's my own intellectual property and can be considered as independent package
//I'd prefer to leave it's code style as it is
//Feel free to explore ;-)

namespace ArrowheadInteractive.Sound {
    public class SystemSoundPlayer : SoundPlayerBase {
        private readonly List<AudioSource> _sources = new List<AudioSource>();
        private SoundStorageData[] _datas;
        private GameObject _go;
        private AudioSource _cachedAudioSource;
        private float _deltaToUse;
        private GameObject _poolGo;
        private readonly List<AudioSource> _soundPool = new();
        private readonly Queue<AudioSource> _audPool = new();

        protected override string GetMixerName => "System";

        public void Init(SoundStorageData[] datas) {
            _datas = datas;
            _go = gameObject;
            SoundStorageData dat;
            for (int i = 0; i < _datas.Length; i++) {
                dat = _datas[i];
                AudioSource src = _go.AddComponent<AudioSource>();
                src.outputAudioMixerGroup = Mixer;
                src.playOnAwake = false;
                src.clip = dat.clip;
                src.volume = dat.volume;
                src.pitch = dat.pitch;
                src.loop = dat.loop;
                _sources.Add(src);
            }

            _poolGo = new GameObject("Sound Pool");
            _poolGo.transform.parent = gameObject.transform;
        }
        

        private void Update() {
            if (_soundPool.Count == 0)
                return;


            for (int i = _soundPool.Count - 1; i >= 0; i--) {
                _cachedAudioSource = _soundPool[i];
                if (_cachedAudioSource.time < _cachedAudioSource.clip.length)
                    continue;

                _cachedAudioSource.Stop();
                _cachedAudioSource.clip = null;
                _audPool.Enqueue(_cachedAudioSource);
                _soundPool.RemoveAt(i);
            }
        }

        public void PlaySound(int i, float modulationDelta = 0f) {
            //Debug.Log($"Try Play Sound {i}, sources: {sources.Count}, modulation: {modulationDelta}");

            if (_sources.Count <= i ) {
                Debug.Log($"Cached sound with index {i} not found!");
                return;
            }

            _cachedAudioSource = _sources[i];

            if (_cachedAudioSource.isPlaying && !_datas[i].interupt)
                return;


            _cachedAudioSource.Stop();

            _cachedAudioSource.pitch = GetPitch(i, modulationDelta);

            _cachedAudioSource.Play();
        }

        public void PlaySoundPooled(int i, float modulationDelta = 0f, float customPitch = -1) {
            if (_audPool.Count == 0) {
                _cachedAudioSource = _poolGo.AddComponent<AudioSource>();
                _cachedAudioSource.playOnAwake = false;
                _cachedAudioSource.loop = false;
                
                _cachedAudioSource.outputAudioMixerGroup = Mixer;
            }
            else {
                _cachedAudioSource = _audPool.Dequeue();
            }

            _cachedAudioSource.clip = _sources[i].clip;
            _cachedAudioSource.volume = _sources[i].volume;
            _cachedAudioSource.pitch = customPitch < 0 ? GetPitch(i, modulationDelta) : customPitch;

            _cachedAudioSource.Play();
            _soundPool.Add(_cachedAudioSource);
        }

        private float GetPitch(int i, float modulationDelta) {
            _deltaToUse = modulationDelta <= 0 ? _datas[i].modulationDelta : modulationDelta;
            if (_deltaToUse > 0) {
                return _datas[i].pitch + UnityEngine.Random.Range(-_deltaToUse, _deltaToUse);
            }

            return _datas[i].pitch;
        }
    }
}