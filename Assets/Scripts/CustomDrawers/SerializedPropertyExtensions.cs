using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MiniIT.CustomDrawers {
#if UNITY_EDITOR
    public static class SerializedPropertyExtensions {
        public static object GetValue(this SerializedProperty property) {
            object obj = property.serializedObject.targetObject;
            string path = property.propertyPath.Replace(".Array.data[", "[");
            string[] elements = path.Split('.');

            foreach (var element in elements) {
                if (element.Contains("[")) {
                    string elementName = element.Substring(0, element.IndexOf("["));
                    int index = Convert.ToInt32(
                        element.Substring(element.IndexOf("[")).Replace("[", "").Replace("]", "")
                    );

                    obj = GetFieldOrPropertyValue(obj, elementName);
                    if (obj is IEnumerable enumerable) {
                        var enumerator = enumerable.GetEnumerator();
                        for (int i = 0; i <= index; i++)
                            enumerator.MoveNext();
                        obj = enumerator.Current;
                    }
                }
                else {
                    obj = GetFieldOrPropertyValue(obj, element);
                }
            }

            return obj;
        }

        private static object GetFieldOrPropertyValue(object source, string name) {
            if (source == null) return null;

            var type = source.GetType();

            // Try field first
            FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (field != null)
                return field.GetValue(source);

            // Then property
            PropertyInfo prop =
                type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (prop != null)
                return prop.GetValue(source);

            return null;
        }

        public static void ExecuteCommand(this SerializedProperty property, string command, System.Reflection.BindingFlags binding = BindingFlags.Instance | BindingFlags.Public, params object[] parameters) {
            object target = property.GetValue();
            
            if (target == null)
                return;
                
            var method = target.GetType().GetMethod(command, binding);

            if (method == null)
                return;

            method.Invoke(target, parameters);
            
            EditorUtility.SetDirty(property.serializedObject.targetObject);
        }
        
        public static void InsertButton(this SerializedProperty property, string key, ref float height, Rect position,System.Reflection.BindingFlags binding = BindingFlags.Instance | BindingFlags.Public, params object[] parameters) {
            Rect buttonRect = new Rect(position.x, height + 2, position.width, EditorGUIUtility.singleLineHeight);
            if (GUI.Button(buttonRect, key)) {
                property.ExecuteCommand(key.Replace(" ",""), binding, parameters);
            }
            
            height += EditorGUIUtility.singleLineHeight + 4;
        }
    }
#endif
}