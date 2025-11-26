#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using ArrowheadInteractive.Sound;
using UnityEditor;
using UnityEngine;
#endif

namespace ArrowheadInteractive.CustomDrawers {
#if UNITY_EDITOR
    [CustomEditor(typeof(SoundManager))]
    public class SoundManagerCustomDrawer : Editor {
        private float height;

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            
            if (GUILayout.Button("Generate System sounds")) {
                GenerateSystemSounds();
            }

        }

        private static void GenerateSystemSounds() {
            AssetDatabase.Refresh();

            SoundStorageScr storage = AssetDatabase.LoadAssetAtPath<SoundStorageScr>(
                "Assets/Sounds/SoundUtility/Sound_Storage_System.asset");

            List<string> strKeys = storage.sounds.Select(ss => Regex.Replace(ss.key, "[^a-zA-Z0-9]", "_"))
                .Select(scr => FormatToCapital(scr)).ToList();


            List<string> fileKeys = new List<string>(new[] {"None"});
            fileKeys.AddRange(strKeys);
            fileKeys = fileKeys.Select((fkm, i) => $"       {fkm} = {i}").ToList();
            string middlePart = string.Join(",\n", fileKeys);

            var soundKeysPath = $"{Application.dataPath}/Scripts/Sound/SysSoundKey.cs";
            RewriteFileMiddlePart(soundKeysPath, middlePart, "GeneratedKeys");
            AssetDatabase.Refresh();
        }

        public static string FormatToCapital(string inp, char splitChar = '_') {
            string[] parts = inp.Split(splitChar).ToArray();
            return string.Join("",
                parts.Select(pt => {
                    if (string.IsNullOrEmpty(pt) )
                        return "";
                    string upper = pt[0].ToString().ToUpper() + pt.Substring(1).ToLower();
                    return upper;
                }));
        }
        
        private static void RewriteFileMiddlePart(string filePath, string middlePart, string regKey) {
            if (!File.Exists(filePath)) {
                return;
            }

            string loadedEnum = File.ReadAllText(filePath);

            Tuple<string,string> fileParts = SplitFileByRegionName(loadedEnum, regKey);

            string fullText = fileParts.Item1 + "        #region GeneratedKeys\n" + middlePart +
                              "\n        #endregion" +
                              fileParts.Item2;

            File.WriteAllText(filePath, fullText);
        }
        
        private static Tuple<string, string> SplitFileByRegionName(string fileText, string regKey) {
            var leStart = fileText.Split(new string[] {$"#region {regKey}"}, StringSplitOptions.None)[0];
            var leEnd = fileText.Split(new string[] {"#endregion"}, StringSplitOptions.None)[1];
            return new Tuple<string, string>(leStart, leEnd);
        }
    }
#endif
}