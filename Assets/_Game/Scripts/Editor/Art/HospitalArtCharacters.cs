using System;
using System.Linq;
using TrabajoSocial.Presentation.Characters;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtCharacters
    {
        public static void Build(HospitalElementData item, HospitalLayoutData layout,
            Transform parent, Transform props)
        {
            var anchor = HospitalArtGeometry.Group("Npc_" + item.id, parent);
            anchor.position = item.Position;
            var model = HospitalArtGeometry.Instantiate(HospitalArtRules.CharacterPath(item.characterIndex),
                anchor, "Character " + item.characterIndex.ToString("00"), item.Position,
                item.Rotation, item.scale);
            var idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(HospitalArtRules.CharacterRoot +
                "Animations/Idle.anim");
            if (idle == null)
            {
                throw new InvalidOperationException("Falta Hodaart/Animations/Idle.anim");
            }
            idle.SampleAnimation(model, idle.length * 0.5f);
            model.transform.rotation = item.Rotation;
            var animator = model.GetComponentInChildren<Animator>(true);
            var avatar = animator != null ? animator.avatar : null;
            var bones = model.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .SelectMany(renderer => renderer.bones).Where(bone => bone != null).Distinct();
            if (HospitalArtPose.VerboseDiagnostics)
            {
                Debug.Log(model.name + ": rig=" + (animator != null && animator.isHuman ? "Humanoid" : "Generic") +
                    "; jerarquía de huesos: " + string.Join(", ", bones.Select(bone =>
                        (bone.parent == null ? "" : bone.parent.name + "/") + bone.name)));
            }
            foreach (var controller in model.GetComponentsInChildren<Animator>(true))
            {
                controller.enabled = false;
                UnityEngine.Object.DestroyImmediate(controller);
            }
            animator = null;
            RelaxArms(model, animator);
            if (item.characterIndex == 4)
            {
                var facing = HospitalArtPose.FaceForward(model);
                var entrance = layout.elements.Single(candidate => candidate.type == "passage" &&
                    candidate.room == item.room);
                var target = entrance.Position - item.Position;
                target.y = 0f;
                if (Vector3.Angle(facing, target) > 15f)
                {
                    throw new InvalidOperationException("Recepcionista: la cara no apunta al vano; revisar yaw.");
                }
                if (HospitalArtPose.VerboseDiagnostics)
                {
                    Debug.Log("Recepcionista: forward facial=" + facing.ToString("F3") + "; yaw=" + item.yaw);
                }
            }
            if (item.pose == "seated" && !string.IsNullOrEmpty(item.seatId))
            {
                var seat = props.Find("Prop_" + item.seatId).Find("Visual").gameObject;
                HospitalArtPose.SeatOnChair(model, seat, item.Position, item.yaw);
            }
            else if (item.characterIndex == 9 && item.room == "elena_room")
            {
                SeatElena(model, animator, item, layout, props);
            }
            else
            {
                HospitalArtGeometry.AlignBase(model, item.Position);
                var capsule = anchor.gameObject.AddComponent<CapsuleCollider>();
                capsule.center = Vector3.up * 0.9f;
                capsule.height = 1.8f;
                capsule.radius = 0.3f;
                capsule.isTrigger = false;
                HospitalArtIdle.Attach(model, avatar, item.characterIndex);
            }
            if ((item.characterIndex == 9 && item.room == "elena_room") ||
                (item.anchorKey == "Npc_joaquin" && item.pose == "seated"))
            {
                var breathing = model.GetComponent<BreathingIdle>();
                if (breathing == null) breathing = model.AddComponent<BreathingIdle>();
                breathing.PeriodSeconds = item.characterIndex == 9 ? 4.8f : 4f;
                breathing.Phase = item.characterIndex == 9 ? 0f : 1.3f;
            }
            if (item.characterIndex == 6)
            {
                HospitalArtMaterials.DressDoctor(model);
            }
            RefreshSkinBounds(model);
            if (item.faceTarget != null)
            {
                var target = new Vector3(item.faceTarget.x - item.x, 0f, item.faceTarget.z - item.z);
                var facing = HospitalArtPose.FaceForward(model);
                var angle = Vector3.Angle(facing, target);
                var tolerance = item.characterIndex == 9 && item.room == "elena_room" ?
                    HospitalArtRules.ElenaFaceTolerance : 15f;
                if (target.sqrMagnitude > 0.000001f && angle > tolerance)
                    Debug.LogWarning(model.name + ": frente facial desviado de faceTarget: " + angle + " grados");
                if (HospitalArtPose.VerboseDiagnostics)
                {
                    Debug.Log(model.name + ": frente=" + facing.ToString("F3") + "; yaw=" + item.yaw +
                        "; faceTarget/desviación=" + angle.ToString("F1"));
                }
            }
            var head = Bone(model, animator, HumanBodyBones.Head, "Head");
            if (HospitalArtPose.VerboseDiagnostics)
            {
                Debug.Log("Character " + item.characterIndex + ": anclaje=" + anchor.position.ToString("F3") +
                    "; cabeza hueso y=" + (head == null ? "ausente" : head.position.y.ToString("F3")) +
                    "; Renderer.bounds.max.y=" + HospitalArtGeometry.Bounds(model).max.y.ToString("F3"));
            }
        }

        static void RefreshSkinBounds(GameObject model)
        {
            foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = new Mesh();
                try
                {
                    renderer.BakeMesh(mesh);
                    mesh.RecalculateBounds();
                    renderer.localBounds = mesh.bounds;
                    renderer.updateWhenOffscreen = true;
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
            }
        }

        static Transform Bone(GameObject model, Animator animator, HumanBodyBones bone, string name)
        {
            if (animator != null && animator.isHuman && animator.avatar != null && animator.avatar.isValid)
            {
                var mapped = animator.GetBoneTransform(bone);
                if (mapped != null)
                {
                    return mapped;
                }
            }
            var found = HospitalArtPose.FindBone(model.transform, name);
            if (found == null)
            {
                Debug.LogWarning(model.name + ": falta hueso " + name);
            }
            return found;
        }

        static void Aim(GameObject model, Transform bone, Transform tip, Vector3 direction)
        {
            if (bone == null || tip == null)
            {
                return;
            }
            var target = model.transform.TransformDirection(direction.normalized);
            bone.rotation = Quaternion.FromToRotation(tip.position - bone.position, target) * bone.rotation;
        }

        static void RelaxArms(GameObject model, Animator animator)
        {
            foreach (var left in new[] { true, false })
            {
                var side = left ? "Left" : "Right";
                var arm = Bone(model, animator, left ? HumanBodyBones.LeftUpperArm :
                    HumanBodyBones.RightUpperArm, side + "Arm");
                var elbow = Bone(model, animator, left ? HumanBodyBones.LeftLowerArm :
                    HumanBodyBones.RightLowerArm, side + "ForeArm");
                var hand = Bone(model, animator, left ? HumanBodyBones.LeftHand :
                    HumanBodyBones.RightHand, side + "Hand");
                Aim(model, arm, elbow, new Vector3(left ? -0.15f : 0.15f, -1f, 0.05f));
                Aim(model, elbow, hand, new Vector3(0f, -1f, 0.15f));
            }
        }

        static void SeatElena(GameObject model, Animator animator, HospitalElementData item,
            HospitalLayoutData layout, Transform props)
        {
            var bedItem = layout.elements.Single(candidate => candidate.room == "elena_room" &&
                candidate.asset.EndsWith("/hospital_bed.fbx", StringComparison.OrdinalIgnoreCase));
            var bed = props.Find("Prop_" + bedItem.id).Find("Visual").gameObject;
            var mattress = HospitalArtPose.MattressHeight(bed);
            var seat = item.Position;
            seat.y = mattress + 0.1f;
            model.transform.rotation = item.Rotation;
            var hips = Bone(model, animator, HumanBodyBones.Hips, "Hips");
            var spine = Bone(model, animator, HumanBodyBones.Spine, "Spine");
            var chest = Bone(model, animator, HumanBodyBones.Chest, "Spine1");
            if (hips == null || spine == null || chest == null)
            {
                Debug.LogWarning("Elena N3: rig sin pelvis/columna; se conserva la pose disponible.");
                HospitalArtPose.LogDiagnostics(model, HospitalArtGeometry.Bounds(bed), mattress,
                    "rig incompleto", true);
                return;
            }
            var angles = HospitalArtPose.FitReclinedOnBed(model, bed, mattress, seat,
                (tilt, elevation, bend, ankle, trunk, shoulder, elbow) =>
                    PoseElena(model, animator, tilt, elevation, bend, ankle, trunk, shoulder, elbow));
            RefreshSkinBounds(model);
            var bounds = HospitalArtPose.PosedBounds(model);
            var bedBounds = HospitalArtGeometry.Bounds(bed);
            var anchor = model.transform.parent;
            var visualPosition = model.transform.position;
            anchor.position = new Vector3(hips.position.x, item.y, hips.position.z);
            model.transform.position = visualPosition;
            var room = layout.rooms.Single(candidate => candidate.id == "elena_room");
            var head = Bone(model, animator, HumanBodyBones.Head, "Head");
            if (head == null || !room.Contains(head.position.x, head.position.z, 0.2f))
            {
                Debug.LogWarning("Elena: cabeza fuera del margen interior de la habitación.");
            }
            if (Vector3.Angle(HospitalArtPose.FaceForward(model), Vector3.right) >
                HospitalArtRules.ElenaFaceTolerance)
            {
                Debug.LogWarning("Elena: cara fuera del eje +X de la cama.");
            }
            if (HospitalArtPose.VerboseDiagnostics)
            {
                Debug.Log("Elena N3: pelvis sobre colchón=" + (hips.position.y - mattress).ToString("F3") +
                    "; tronco desde vertical=" + Vector3.Angle(chest.position - spine.position, Vector3.up)
                        .ToString("F1") + "; muslo/rodilla/tobillo=" + angles.ToString("F1") +
                    "; bounds=" + bounds.ToString("F3") + "; margen=" +
                    HospitalArtPose.BedMargin(bounds, bedBounds).ToString("F3"));
            }
        }

        static void PoseElena(GameObject model, Animator animator, float pelvisTilt,
            float elevation, float bend, float ankle, float trunkAngle, float shoulderAngle, float elbowAngle)
        {
            var hips = HospitalArtPose.FindBone(model.transform, "Hips");
            var spine = HospitalArtPose.FindBone(model.transform, "Spine");
            var chest = HospitalArtPose.FindBone(model.transform, "Spine1");
            var tilt = pelvisTilt * Mathf.Deg2Rad;
            Aim(model, hips, spine, new Vector3(0f, Mathf.Cos(tilt), -Mathf.Sin(tilt)));
            var trunk = trunkAngle * Mathf.Deg2Rad;
            Aim(model, spine, chest, new Vector3(0f, Mathf.Cos(trunk), -Mathf.Sin(trunk)));
            foreach (var left in new[] { true, false })
            {
                var side = left ? "Left" : "Right";
                var thigh = Bone(model, animator, left ? HumanBodyBones.LeftUpperLeg :
                    HumanBodyBones.RightUpperLeg, side + "UpLeg");
                var knee = Bone(model, animator, left ? HumanBodyBones.LeftLowerLeg :
                    HumanBodyBones.RightLowerLeg, side + "Leg");
                var foot = Bone(model, animator, left ? HumanBodyBones.LeftFoot :
                    HumanBodyBones.RightFoot, side + "Foot");
                var arm = Bone(model, animator, left ? HumanBodyBones.LeftUpperArm :
                    HumanBodyBones.RightUpperArm, side + "Arm");
                var elbow = Bone(model, animator, left ? HumanBodyBones.LeftLowerArm :
                    HumanBodyBones.RightLowerArm, side + "ForeArm");
                var hand = Bone(model, animator, left ? HumanBodyBones.LeftHand :
                    HumanBodyBones.RightHand, side + "Hand");
                if (thigh == null || knee == null || foot == null || arm == null || elbow == null || hand == null)
                {
                    continue;
                }
                var axis = Vector3.right;
                var lateral = Vector3.forward * (left ? 0.08f : -0.08f);
                var forward = (axis + lateral).normalized;
                var thighAngle = elevation * Mathf.Deg2Rad;
                var shinAngle = (elevation - bend) * Mathf.Deg2Rad;
                var thighDirection = forward * Mathf.Cos(thighAngle) + Vector3.up * Mathf.Sin(thighAngle);
                var shinDirection = forward * Mathf.Cos(shinAngle) + Vector3.up * Mathf.Sin(shinAngle);
                Aim(model, thigh, knee, model.transform.InverseTransformDirection(thighDirection));
                Aim(model, knee, foot, model.transform.InverseTransformDirection(shinDirection));
                var toes = HospitalArtPose.FindBone(model.transform, side + "ToeBase");
                if (toes == null)
                {
                    continue;
                }
                var ankleAngle = ankle * Mathf.Deg2Rad;
                var footDirection = forward * Mathf.Cos(ankleAngle) + Vector3.up * Mathf.Sin(ankleAngle);
                Aim(model, foot, toes, model.transform.InverseTransformDirection(footDirection));
                // Plano sagital en mundo: manos hacia el regazo, flexión real de 70..100 grados.
                var shoulderRadians = shoulderAngle * Mathf.Deg2Rad;
                var forearmRadians = (shoulderAngle - elbowAngle) * Mathf.Deg2Rad;
                var upperDirection = Vector3.right * Mathf.Cos(shoulderRadians) -
                    Vector3.up * Mathf.Sin(shoulderRadians);
                var lowerDirection = Vector3.right * Mathf.Cos(forearmRadians) -
                    Vector3.up * Mathf.Sin(forearmRadians);
                Aim(model, arm, elbow, model.transform.InverseTransformDirection(upperDirection));
                Aim(model, elbow, hand, model.transform.InverseTransformDirection(lowerDirection));
            }
            var restingHead = Bone(model, animator, HumanBodyBones.Head, "Head");
            if (restingHead != null)
            {
                restingHead.rotation = Quaternion.AngleAxis(5f, Vector3.right) * restingHead.rotation;
            }
        }
    }
}
