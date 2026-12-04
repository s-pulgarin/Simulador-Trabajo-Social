using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrabajoSocial.Presentation.Characters
{
    public static class BreathingMath
    {
        // Phase is expressed in radians; non-positive periods disable the oscillation.
        public static float Offset01(float time, float phase, float periodSeconds)
        {
            return periodSeconds > 0f ? Mathf.Sin(time / periodSeconds * 2f * Mathf.PI + phase) : 0f;
        }
    }

    [DisallowMultipleComponent]
    public sealed class BreathingIdle : MonoBehaviour
    {
        [Min(0.1f)] public float PeriodSeconds = 4.8f;
        public float Phase;

        sealed class BonePose
        {
            public Transform Bone;
            public Quaternion BaseLocal;
            public float Amplitude;
        }

        readonly List<BonePose> poses = new List<BonePose>();
        Animator animator;

        void OnEnable()
        {
            poses.Clear();
            animator = GetComponentInChildren<Animator>(true);
            AddBone(HumanBodyBones.Spine, 0.5f, "Spine");
            AddBone(HumanBodyBones.Chest, 0.9f, "Spine1", "Chest");
            AddBone(HumanBodyBones.UpperChest, 0.9f, "Spine2", "UpperChest");
            AddBone(HumanBodyBones.LeftShoulder, -0.4f, "LeftShoulder");
            AddBone(HumanBodyBones.RightShoulder, -0.4f, "RightShoulder");
        }

        void AddBone(HumanBodyBones humanoidBone, float amplitude, params string[] names)
        {
            Transform bone = null;
            if (animator != null && animator.avatar != null && animator.avatar.isValid && animator.isHuman)
                bone = animator.GetBoneTransform(humanoidBone);
            if (bone == null)
            {
                foreach (var candidate in GetComponentsInChildren<Transform>(true))
                {
                    var name = candidate.name.Substring(candidate.name.LastIndexOf(':') + 1);
                    if (!Array.Exists(names, alias => string.Equals(name, alias, StringComparison.OrdinalIgnoreCase)))
                        continue;
                    bone = candidate;
                    break;
                }
            }
            if (bone == null || poses.Exists(pose => pose.Bone == bone)) return;
            poses.Add(new BonePose { Bone = bone, BaseLocal = bone.localRotation, Amplitude = amplitude });
        }

        void LateUpdate()
        {
            var offset = BreathingMath.Offset01(Time.time, Phase, PeriodSeconds);
            var animated = animator != null && animator.isActiveAndEnabled &&
                animator.runtimeAnimatorController != null;
            foreach (var pose in poses)
            {
                if (pose.Bone == null) continue;
                // An active controller supplies this frame's pose; otherwise use the baked scene pose.
                var baseLocal = animated ? pose.Bone.localRotation : pose.BaseLocal;
                pose.Bone.localRotation = baseLocal * Quaternion.Euler(offset * pose.Amplitude, 0f, 0f);
            }
        }

        void OnDisable()
        {
            foreach (var pose in poses)
                if (pose.Bone != null) pose.Bone.localRotation = pose.BaseLocal;
        }
    }
}
