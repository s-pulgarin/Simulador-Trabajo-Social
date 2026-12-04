using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HomeArtDetails
    {
        public static readonly string[] RequiredAssets =
        {
            HomeArtArchitecture.PrefabRoot + "14_Decor/SM_LPI_Decor_Bowl_01.prefab",
            HomeArtArchitecture.PrefabRoot + "16_Textiles/SM_LPI_Text_Cushion_01.prefab",
            HospitalArtRules.CharacterRoot + "Animations/Idle.anim"
        };

        public static Vector3[] CaneProfile()
        {
            var points = new Vector3[8];
            points[0] = new Vector3(0.065f, 0.018f, 0f);
            points[1] = points[0] + Quaternion.Euler(0f, 0f, 9f) * Vector3.up * 0.85f;
            for (var index = 1; index <= 6; index++)
            {
                var angle = index * Mathf.PI / 6f;
                points[index + 1] = points[1] + new Vector3(0f, Mathf.Sin(angle) * 0.045f,
                    (1f - Mathf.Cos(angle)) * 0.045f);
            }
            return points;
        }

        public static GameObject Build(HospitalElementData item, Transform parent)
        {
            var visual = HospitalArtGeometry.Group("Visual", parent).gameObject;
            visual.transform.position = item.Position;
            if (item.type == "procedural_cane")
            {
                var profile = CaneProfile();
                var foot = profile[0];
                var top = profile[1];
                Cylinder("Shaft", visual.transform, item.Position + foot, item.Position + top,
                    0.013f, HomeArtMaterials.Solid("Wood"));
                Cylinder("RubberTip", visual.transform, item.Position + foot - Vector3.up * 0.018f,
                    item.Position + foot + Vector3.up * 0.02f, 0.018f, HomeArtMaterials.Solid("Dark"));
                var previous = top;
                for (var index = 1; index <= 6; index++)
                {
                    var next = profile[index + 1];
                    Cylinder("Handle_" + index, visual.transform, item.Position + previous,
                        item.Position + next, 0.014f, HomeArtMaterials.Solid("Wood"));
                    previous = next;
                }
            }
            else if (item.type == "procedural_bread")
            {
                for (var index = 0; index < 3; index++)
                {
                    var offset = new Vector3((index - 1) * 0.065f, 0.045f, index % 2 * 0.035f);
                    Primitive(PrimitiveType.Sphere, "Bread_" + index, visual.transform,
                        item.Position + offset, new Vector3(0.09f, 0.09f, 0.14f),
                        HomeArtMaterials.Solid("Bread"));
                }
            }
            else throw new InvalidOperationException(item.id + ": procedural desconocido " + item.type);
            HospitalArtGeometry.AlignBase(visual, item.Position);
            return visual;
        }

        static GameObject Primitive(PrimitiveType type, string name, Transform parent,
            Vector3 position, Vector3 size, Material material)
        {
            var model = GameObject.CreatePrimitive(type);
            model.name = name;
            model.transform.SetParent(parent, false);
            model.transform.position = position;
            model.transform.localScale = size;
            UnityEngine.Object.DestroyImmediate(model.GetComponent<Collider>());
            model.GetComponent<Renderer>().sharedMaterial = material;
            return model;
        }

        static void Cylinder(string name, Transform parent, Vector3 start, Vector3 end,
            float radius, Material material)
        {
            var model = Primitive(PrimitiveType.Cylinder, name, parent, (start + end) / 2f,
                new Vector3(radius * 2f, Vector3.Distance(start, end) / 2f, radius * 2f), material);
            model.transform.rotation = Quaternion.FromToRotation(Vector3.up, end - start);
        }

        public static void AlignKitchen(HospitalElementData item, GameObject visual)
        {
            if (item.id != "sink") return;
            var bounds = HospitalArtGeometry.Bounds(visual);
            var surface = HospitalArtPose.SupportHeight(visual, 0.65f, 0.95f, 0.86f);
            var scale = visual.transform.localScale;
            scale.y *= 0.9f / (surface - bounds.min.y);
            visual.transform.localScale = scale;
            HospitalArtGeometry.AlignBase(visual, item.Position);
        }

        public static void Finish(HospitalLayoutData layout, Transform props)
        {
            var details = HospitalArtGeometry.Group("Details", props);
            var mug = props.Find("Prop_coffee_mug/Visual");
            var cup = HospitalArtGeometry.Bounds(mug.gameObject);
            var coffee = Primitive(PrimitiveType.Cylinder, "Coffee", details, new Vector3(
                cup.center.x - 0.014f, cup.max.y - 0.016f, cup.center.z), new Vector3(0.063f, 0.003f, 0.063f),
                HomeArtMaterials.Solid("Coffee"));
            coffee.transform.rotation = Quaternion.identity;
            var tvItem = layout.elements.Single(item => item.id == "television");
            var tv = props.Find("Prop_television/Visual");
            var bounds = HospitalArtGeometry.Bounds(tv.gameObject);
            var forward = Quaternion.Euler(0f, tvItem.yaw, 0f) * Vector3.forward;
            var depth = Mathf.Abs(forward.x) * bounds.extents.x + Mathf.Abs(forward.z) * bounds.extents.z;
            HospitalArtGeometry.Cube("OffScreen", details, bounds.center + forward * (depth + 0.002f) +
                Vector3.up * 0.015f, new Vector3(tvItem.Size.x * 0.86f, tvItem.Size.y * 0.7f, 0.006f),
                Quaternion.Euler(0f, tvItem.yaw, 0f), HomeArtMaterials.Solid("Dark"), false);
            var worktop = HospitalArtGeometry.Bounds(props.Find("Prop_worktop/Visual").gameObject);
            var board = new Vector3(worktop.center.x, worktop.max.y + 0.006f, worktop.min.z + 0.085f);
            HospitalArtGeometry.Cube("CuttingBoard", details, board,
                new Vector3(0.24f, 0.012f, 0.12f), Quaternion.identity, HomeArtMaterials.Solid("Wood"), false);
            HospitalArtGeometry.Cube("FoldedCloth", details,
                new Vector3(8.7f, worktop.max.y + 0.01f, 1.3f), new Vector3(0.15f, 0.02f, 0.12f),
                Quaternion.identity, HomeArtMaterials.Solid("Linen"), false);
            var bowl = RequiredAssets[0];
            HomeArtArchitecture.Fit(bowl, details, "EmptyBowl",
                board + new Vector3(0f, 0.006f, 0f), Quaternion.identity, new Vector3(0.09f, 0.05f, 0.09f), false);
            var sofa = layout.elements.Single(item => item.id == "sofa");
            var cushion = HomeArtArchitecture.Fit(RequiredAssets[1], details, "Cushion",
                sofa.Position + new Vector3(0f, 0.42f, 0.2f), Quaternion.Euler(0f, sofa.yaw, 0f),
                new Vector3(0.25f, 0.22f, 0.12f), false);
            HomeArtMaterials.Apply(new HospitalElementData { asset = "cushion" }, cushion);
        }

        public static void BuildSign(HospitalElementData item, Transform parent)
        {
            var sign = HospitalArtGeometry.Group(item.id, parent);
            sign.SetPositionAndRotation(item.Position, item.Rotation);
            HospitalArtGeometry.Cube("Plate", sign, item.Position, item.Size, item.Rotation,
                HomeArtMaterials.Solid("Wood"), false);
            var label = HospitalArtGeometry.Group("Text", sign);
            label.localPosition = Vector3.back * 0.025f;
            var text = label.gameObject.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            text.text = item.text;
            text.richText = false;
            text.fontSize = 0.5f;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.15f;
            text.fontSizeMax = 0.5f;
            text.rectTransform.sizeDelta = new Vector2(item.Size.x * 0.95f, item.Size.y * 0.85f);
            text.alignment = TextAlignmentOptions.Center;
            text.color = HomeArtMaterials.Palette["Ceiling"];
        }

        public static void Audit(HospitalLayoutData layout, Transform props)
        {
            var cane = HospitalArtGeometry.Bounds(props.Find("Prop_cane/Visual").gameObject);
            var chair = HospitalArtGeometry.Bounds(props.Find("Prop_joaquin_chair/Visual").gameObject);
            var distance = Vector3.Distance(cane.center, chair.ClosestPoint(cane.center));
            if (distance > 0.8f || cane.min.y < -0.02f || cane.min.y > 0.02f ||
                cane.size.y < 0.85f || cane.size.y > 0.95f || HospitalArtAudit.Intersects(cane, chair))
                Debug.LogWarning("Home auditoría: revisar bastón/sillón; bounds=" + cane + "; distancia=" + distance);
            Debug.Log("Home auditoría: bastón=" + cane.ToString("F3") + "; distancia a sillón=" +
                distance.ToString("F3") + "; anclaje=" +
                layout.elements.Single(item => item.id == "cane").Position.ToString("F3"));
        }
    }
}
