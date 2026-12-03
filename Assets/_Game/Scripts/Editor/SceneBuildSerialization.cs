using System;
using System.Collections.Generic;
using TrabajoSocial.Presentation.Scenes;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor
{
    internal static class SceneBuildSerialization
    {
        public static void Set(UnityEngine.Object target, string field, object value)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(field);
            if (property == null) throw new InvalidOperationException(target.GetType().Name + "." + field);
            if (value is string text) property.stringValue = text;
            else if (value is int number) property.intValue = number;
            else if (value is UnityEngine.Object reference) property.objectReferenceValue = reference;
            else if (value is IEnumerable<MonoBehaviour> behaviours)
                Objects(property, behaviours);
            else if (value is IEnumerable<SpawnPoint> spawns)
                Objects(property, spawns);
            else if (value is string[] strings)
            {
                property.arraySize = strings.Length;
                for (var i = 0; i < strings.Length; i++)
                    property.GetArrayElementAtIndex(i).stringValue = strings[i];
            }
            else if (value is IList<LocationRoute> routes)
            {
                property.arraySize = routes.Count;
                for (var i = 0; i < routes.Count; i++)
                {
                    var item = property.GetArrayElementAtIndex(i);
                    item.FindPropertyRelative("locationId").stringValue = routes[i].locationId;
                    item.FindPropertyRelative("sceneName").stringValue = routes[i].sceneName;
                    item.FindPropertyRelative("spawnPointId").stringValue = routes[i].spawnPointId;
                }
            }
            else throw new ArgumentException("Unsupported serialized value: " + field);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        static void Objects<T>(SerializedProperty property, IEnumerable<T> values) where T : UnityEngine.Object
        {
            var list = new List<T>(values);
            property.arraySize = list.Count;
            for (var i = 0; i < list.Count; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
        }
    }
}
