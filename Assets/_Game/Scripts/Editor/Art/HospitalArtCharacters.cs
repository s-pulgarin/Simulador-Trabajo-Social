using System;
using System.Linq;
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
            var bones = model.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .SelectMany(renderer => renderer.bones).Where(bone => bone != null).Distinct();
            Debug.Log(model.name + ": rig=" + (animator != null && animator.isHuman ? "Humanoid" : "Generic") +
                "; jerarquía de huesos: " + string.Join(", ", bones.Select(bone =>
                    (bone.parent == null ? "" : bone.parent.name + "/") + bone.name)));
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
                Debug.Log("Recepcionista: forward facial=" + facing.ToString("F3") + "; yaw=" + item.yaw);
            }
            if (item.characterIndex == 9 && item.room == "elena_room")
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
            }
            if (item.characterIndex == 6)
            {
                HospitalArtMaterials.DressDoctor(model);
            }
            RefreshSkinBounds(model);
            var head = Bone(model, animator, HumanBodyBones.Head, "Head");
            Debug.Log("Character " + item.characterIndex + ": anclaje=" + anchor.position.ToString("F3") +
                "; cabeza hueso y=" + (head == null ? "ausente" : head.position.y.ToString("F3")) +
                "; Renderer.bounds.max.y=" + HospitalArtGeometry.Bounds(model).max.y.ToString("F3"));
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
                throw new InvalidOperationException("Elena: rig sin pelvis/columna; no se acepta pose de pie.");
            }
            Aim(model, spine, chest, new Vector3(0f, 1f, -0.21f));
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
                    throw new InvalidOperationException("Elena: cadena incompleta " + side);
                }
                var axis = bedItem.Rotation * Vector3.forward;
                var thighDirection = axis + Vector3.up * 0.04f;
                var shinDirection = axis + Vector3.up * 0.02f;
                Aim(model, thigh, knee, model.transform.InverseTransformDirection(thighDirection));
                Aim(model, knee, foot, model.transform.InverseTransformDirection(shinDirection));
                var toes = HospitalArtPose.FindBone(model.transform, side + "ToeBase");
                if (toes == null)
                {
                    throw new InvalidOperationException("Elena: falta pie completo " + side);
                }
                Aim(model, foot, toes, model.transform.InverseTransformDirection(axis));
                Aim(model, arm, elbow, new Vector3(left ? -0.08f : 0.08f, -1f, 0.25f));
                Aim(model, elbow, hand, new Vector3(left ? 0.25f : -0.25f, 0.05f, 1f));
            }
            model.transform.position += seat - hips.position;
            RefreshSkinBounds(model);
            HospitalArtPose.FitOnBed(model, bed, mattress);
            RefreshSkinBounds(model);
            var bounds = HospitalArtPose.PosedBounds(model);
            var bedBounds = HospitalArtGeometry.Bounds(bed);
            HospitalArtPose.ValidateBedBounds(bounds, bedBounds, mattress);
            var anchor = model.transform.parent;
            anchor.position = new Vector3(hips.position.x, item.y, hips.position.z);
            model.transform.position += item.Position - anchor.position;
            // Conservar la posición visual al trasladar el anclaje funcional a la pelvis real.
            RefreshSkinBounds(model);
            bounds = HospitalArtPose.PosedBounds(model);
            HospitalArtPose.ValidateBedBounds(bounds, bedBounds, mattress);
            var room = layout.rooms.Single(candidate => candidate.id == "elena_room");
            var head = Bone(model, animator, HumanBodyBones.Head, "Head");
            if (head == null || !room.Contains(head.position.x, head.position.z, 0.2f))
            {
                throw new InvalidOperationException("Elena: cabeza fuera del margen interior de la habitación.");
            }
            Debug.Log("Elena: sentada en cama, piernas extendidas; colchón y=" + mattress.ToString("F3") +
                "; pelvis y=" + hips.position.y.ToString("F3") + "; separación=" +
                (hips.position.y - mattress).ToString("F3") + "; cabeza y=" + head.position.y.ToString("F3") +
                "; Renderer.bounds=" + bounds.ToString("F3") + "; altura cabeza bounds=" +
                bounds.max.y.ToString("F3") + "; margen de pared >=0.2 m; asiento tomado del layout.");
            Debug.Log("Elena K6: margen lateral/pie mínimo=" + HospitalArtPose.BedMargin(bounds, bedBounds)
                .ToString("F3") + "; cuerpo/pies sobre colchón=" + (bounds.min.y - mattress).ToString("F3") +
                "; ninguna parte sobresale; bounds cuerpo=" + bounds.ToString("F3"));
            foreach (var side in new[] { "Left", "Right" })
            {
                var foot = HospitalArtPose.FindBone(model.transform, side + "Foot");
                var toes = HospitalArtPose.FindBone(model.transform, side + "ToeBase");
                Debug.Log("Elena K6 " + side + ": pie=" + foot.position.ToString("F3") +
                    "; dedos=" + toes.position.ToString("F3") + "; colchón=" + mattress.ToString("F3"));
            }
        }
    }
}
