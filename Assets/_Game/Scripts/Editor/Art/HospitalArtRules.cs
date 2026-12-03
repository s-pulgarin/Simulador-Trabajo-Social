using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtRules
    {
        public const string CharacterRoot =
            "Assets/_Art/Imported/Hodaart/HodaartLowPolyCharacterCollection3/";
        public const string ModelRoot = "Assets/_Art/Imported/HospitalAssets_LowPoly/Models/";
        public const float ElenaPelvisMinimum = 0.06f;
        public const float ElenaPelvisMaximum = 0.18f;
        public const float ElenaSupportMinimum = -0.01f;
        public const float ElenaSupportMaximum = 0.06f;
        public const float ElenaBedMargin = 0.02f;
        public const float ElenaPoseTolerance = 0.0001f;
        public const float ElenaFaceTolerance = 35f;
        public const float ElenaTrunkAngle = 27.5f;

        public static string CharacterPath(int index)
        {
            return CharacterRoot + "Prefabs/Character " + index.ToString("00") + ".prefab";
        }

        public static Dictionary<string, string> DoctorClothingMap(IEnumerable<string> names)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            var garments = new[] { "shirt", "jacket", "coat", "torso", "uniform", "camisa", "bata" };
            var excluded = new[] { "skin", "hair", "shoe", "pant", "head", "piel", "pelo" };
            foreach (var name in names.Where(name => !string.IsNullOrEmpty(name)).Distinct())
            {
                var lower = name.ToLowerInvariant();
                if (!garments.Any(lower.Contains) || excluded.Any(lower.Contains))
                {
                    continue;
                }
                var safe = new string(name.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
                result.Add(name, "Character06_Doctor_" + safe + ".mat");
            }
            return result;
        }

        public static Vector3 SeatedAngles(HumanBodyBones bone)
        {
            switch (bone)
            {
                case HumanBodyBones.LeftUpperLeg:
                case HumanBodyBones.RightUpperLeg:
                    return new Vector3(-80f, 0f, 0f);
                case HumanBodyBones.LeftLowerLeg:
                case HumanBodyBones.RightLowerLeg:
                    return new Vector3(10f, 0f, 0f);
                case HumanBodyBones.Spine:
                    return new Vector3(-12f, 0f, 0f);
                default:
                    return Vector3.zero;
            }
        }
    }
}
