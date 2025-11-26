using UnityEngine;

//This sound manager system was written by me, Teh_Keeper, in another project and was taken from there
//Since it's my own intellectual property and can be considered as independent package
//I'd prefer to leave it's code style as it is
//Feel free to explore ;-)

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

        /// <summary>Plays sound from sound player </summary>
        /// <param name="soundKey">Key of sound</param>
        public static void PlaySound(SysSoundKey soundKey) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            _systemSoundPlayer.PlaySound((int) soundKey - 1);
        }

        /// <summary>Plays sound as an independent AudioSource, then when done - silences and disables it until needed again. Used AudioSource pooled in queue </summary>
        /// <param name="soundKey">Key of sound</param>
        /// <param name="modulation">Pitch delta adds to pitch randomly selected between (-modulation) and (modulation)</param>
        /// <param name="customPitch">Custom Default pitch that will be used instead of storage pitch if > 0</param>
        public static void PlaySoundPooled(SysSoundKey soundKey, float modulation = 0f, float customPitch = -1) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            
            _systemSoundPlayer.PlaySoundPooled((int) soundKey - 1, modulation, customPitch);
        }

        /// <summary>Plays sound from sound player </summary>
        /// <param name="soundKey">Key of sound</param>
        /// <param name="modulationDelta">Pitch delta adds to pitch ranomly selected between (-modulation) and (modulation)</param>
        public static void PlaySound(SysSoundKey soundKey, float modulationDelta) {
            if (!initialized || soundKey == SysSoundKey.None)
                return;
            _systemSoundPlayer.PlaySound((int) soundKey - 1, modulationDelta);
        }
    }
}