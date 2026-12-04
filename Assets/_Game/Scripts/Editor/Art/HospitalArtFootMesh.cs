using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public sealed class HospitalArtFootMesh
    {
        sealed class Samples
        {
            public SkinnedMeshRenderer Skin;
            public int[] Left;
            public int[] Right;
        }

        readonly List<Samples> samples = new List<Samples>();

        public HospitalArtFootMesh(GameObject model)
        {
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var bones = skin.bones;
                var weights = skin.sharedMesh.boneWeights;
                int[] Indices(string side)
                {
                    var foot = HospitalArtPose.FindBone(model.transform, side + "Foot");
                    if (foot == null) return Array.Empty<int>();
                    var selected = bones.Select(bone => bone != null &&
                        (bone == foot || bone.IsChildOf(foot))).ToArray();
                    float Weight(int index, float value)
                    {
                        return index >= 0 && index < selected.Length && selected[index] ? value : 0f;
                    }
                    return Enumerable.Range(0, weights.Length).Where(index =>
                    {
                        var weight = weights[index];
                        return Weight(weight.boneIndex0, weight.weight0) +
                            Weight(weight.boneIndex1, weight.weight1) +
                            Weight(weight.boneIndex2, weight.weight2) +
                            Weight(weight.boneIndex3, weight.weight3) >= 0.25f;
                    }).ToArray();
                }
                samples.Add(new Samples { Skin = skin, Left = Indices("Left"), Right = Indices("Right") });
            }
        }

        public Vector2 MinimumHeights()
        {
            var result = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            foreach (var sample in samples)
            {
                if (sample.Left.Length + sample.Right.Length == 0) continue;
                var mesh = new Mesh();
                try
                {
                    sample.Skin.BakeMesh(mesh);
                    var vertices = mesh.vertices;
                    foreach (var index in sample.Left)
                        result.x = Mathf.Min(result.x, sample.Skin.transform.TransformPoint(vertices[index]).y);
                    foreach (var index in sample.Right)
                        result.y = Mathf.Min(result.y, sample.Skin.transform.TransformPoint(vertices[index]).y);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
            }
            return result;
        }

        public static float Violation(float minimum, float mattress)
        {
            return float.IsPositiveInfinity(minimum) ? 0f : Mathf.Max(0f, mattress + 0.001f - minimum);
        }
    }
}
