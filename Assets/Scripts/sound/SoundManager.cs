using UnityEngine;


namespace ArrowheadInteractive.Sound {
    public class SoundManager : MonoBehaviour {
        [SerializeField] private SoundStorageScr sysStorage = null;

        public static SoundManager Instance = null;

        private static SystemSoundPlayer _systemSoundPlayer = null;
        public static SystemSoundPlayer SystemSoundPlayer => _systemSoundPlayer;

        private static bool initialized = false;

        private void Awake() {
            if (Instance) {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);


            Debug.Log("Instantiate SoundPlayer");
            GameObject go = new("SoundPlayer");
            DontDestroyOnLoad(go);

            _systemSoundPlayer = go.AddComponent<SystemSoundPlayer>();
            _systemSoundPlayer.Init(sysStorage.sounds);
            
            initialized = true;
        }

        public static void PlaySound(SysSoundKey soundKey) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            _systemSoundPlayer.PlaySound((int) soundKey - 1);
        }

        public static void PlaySoundPooled(SysSoundKey soundKey, float modulation = 0f, float customPitch = -1) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            _systemSoundPlayer.PlaySoundPooled((int) soundKey - 1, modulation, customPitch);
        }

        public static void PlaySound(SysSoundKey soundKey, float modulationDelta) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            _systemSoundPlayer.PlaySound((int) soundKey - 1, modulationDelta);
        }
    }
}