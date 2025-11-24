using UnityEngine;


namespace ArrowheadInteractive.Sound {
    public class SoundManager : MonoBehaviour {
        [SerializeField] private SoundStorageScr sysStorage;

        public static SoundManager Instance;
        
        private static SoundPlayer _soundPlayer;
        public static SoundPlayer SoundPlayer => _soundPlayer;
        

        private static bool _inited;
        
        private void Awake() {
            if (Instance) {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            {
                Debug.Log("Instantiate SoundPlayer");
                GameObject go = new("SoundPlayer");
                Object.DontDestroyOnLoad(go);
                _soundPlayer = go.AddComponent<SoundPlayer>();
                //Debug.Log($"Game Object: {go.IsNull()}, sound Player: {_soundPlayer.IsNull()}, storage: {storage?.sounds.Print() ?? "null"}");
                _soundPlayer.Init(sysStorage.sounds);
            }
            
            

            _inited = true;
        }

        public static void Bleh() => Debug.Log("Bleh");

        public static void PlaySound(SysSoundKey soundKey) {
            if (soundKey == SysSoundKey.None)
                return;
            _soundPlayer.PlaySound((int) soundKey - 1);
        }

        public static void PlaySoundPooled(SysSoundKey soundKey, float modulation = 0f, float customPitch = -1) {
            if (soundKey == SysSoundKey.None)
                return;
            _soundPlayer.PlaySoundPooled((int) soundKey - 1, modulation, customPitch);
        }

        public static void PlaySound(SysSoundKey soundKey, float modulationDelta) {
            if (soundKey == SysSoundKey.None)
                return;
            _soundPlayer.PlaySound((int) soundKey - 1, modulationDelta);
        }
    }
}