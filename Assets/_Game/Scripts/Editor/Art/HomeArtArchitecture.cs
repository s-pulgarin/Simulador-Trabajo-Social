using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HomeArtArchitecture
    {
        public const string PrefabRoot = "Assets/_Art/Imported/LowPolyInteriorsFree/Prefabs/";
        public const string Plank = PrefabRoot + "22_Flooring/SM_LPI_Floor_PlankOak_01.prefab";
        public const string Shutter = PrefabRoot + "02_Openings/SM_LPI_Open_Shutter_01.prefab";
        public const string Frame = PrefabRoot + "02_Openings/SM_LPI_Open_Frame_01.prefab";

        public static void Validate(HospitalLayoutData layout)
        {
            var errors = HospitalLayoutLoader.Validate(layout);
            if (errors.Count > 0) throw new InvalidOperationException(string.Join("; ", errors));
            foreach (var path in new[] { Plank, Shutter, Frame })
                if (!File.Exists(path)) throw new InvalidOperationException("Home: falta " + path);
            foreach (var path in HomeArtDetails.RequiredAssets)
                if (!File.Exists(path)) throw new InvalidOperationException("Home: falta " + path);
            var types = new[] { "wall", "window", "passage", "floor", "ceiling", "prop", "character",
                "sign", "light", "procedural_cane", "procedural_bread" };
            foreach (var item in layout.elements)
                if (!types.Contains(item.type))
                    throw new InvalidOperationException(item.id + ": tipo no compuesto: " + item.type);
            foreach (var id in new[] { "coffee_mug", "television", "worktop", "sink", "sofa", "floor_lamp",
                "cane", "joaquin_chair", "bread", "bread_basket" })
                if (!layout.elements.Any(item => item.id == id))
                    throw new InvalidOperationException("Home: falta elemento para composición " + id);
            foreach (var character in layout.elements.Where(item => item.type == "character" &&
                item.pose == "seated"))
                if (!layout.elements.Any(item => item.id == character.seatId && item.type == "prop"))
                    throw new InvalidOperationException(character.id + ": seatId no tiene prop visible");
        }

        public static void Build(HospitalLayoutData layout, Transform parent)
        {
            foreach (var item in layout.elements.Where(item => item.type == "wall" ||
                item.type == "ceiling" || item.type == "floor" || item.type == "window" ||
                item.type == "passage"))
            {
                if (item.type == "passage")
                {
                    Opening(item, layout, parent);
                    continue;
                }
                if (item.type == "floor" && item.room != "exterior" && item.room != "bath")
                {
                    var room = layout.rooms.Single(candidate => candidate.id == item.room);
                    for (var x = room.x0; x < room.x1; x += 1f)
                    for (var z = room.z0; z < room.z1; z += 1f)
                    {
                        var width = Mathf.Min(1f, room.x1 - x);
                        var depth = Mathf.Min(1f, room.z1 - z);
                        var tile = Fit(Plank, parent, item.id + "_" + x + "_" + z,
                            new Vector3(x + width / 2f, -0.045f, z + depth / 2f),
                            Quaternion.identity, new Vector3(width, 0.045f, depth), true);
                        HomeArtMaterials.Apply(item, tile);
                    }
                    continue;
                }
                var module = item.type == "wall" || item.type == "ceiling" ?
                    HospitalArtGeometry.Cube(item.id, parent,
                        item.Position + Vector3.up * item.Size.y / 2f, item.Size, item.Rotation,
                        HomeArtMaterials.Solid(HomeArtMaterials.Category(item)), item.collider != "none") :
                    Fit(item.asset, parent, item.id, item.Position, item.Rotation,
                        item.Size, item.collider != "none");
                HomeArtMaterials.Apply(item, module);
                if (item.type == "window")
                {
                    Band(item, parent, "SillWall", 0f, item.y, layout.wallThickness);
                    var top = item.y + item.Size.y;
                    Band(item, parent, "WindowLintel", top, layout.ceilingHeight - top, layout.wallThickness);
                    foreach (var side in new[] { -1f, 1f })
                    {
                        var shutter = Fit(Shutter, parent, item.id + "_Shutter_" + side,
                            item.Position + item.Rotation * new Vector3(side * (item.Size.x / 2f + 0.13f),
                                0f, -0.12f), item.Rotation,
                            new Vector3(0.22f, item.Size.y, 0.035f), false);
                        Paint(shutter, "Wood");
                    }
                }
                if (item.type == "wall") Skirting(item, parent);
            }
            HospitalArtGeometry.Cube("Street", parent, new Vector3(4.5f, -0.09f, -5f),
                new Vector3(15f, 0.1f, 4f), Quaternion.identity, HomeArtMaterials.Solid("Asphalt"), true);
        }

        public static GameObject Fit(string path, Transform parent, string name, Vector3 position,
            Quaternion rotation, Vector3 size, bool collider)
        {
            var module = HospitalArtGeometry.Instantiate(path, parent, name, Vector3.zero,
                Quaternion.identity, Vector3.one);
            var original = HospitalArtGeometry.Bounds(module).size;
            if (original.x < 0.0001f || original.y < 0.0001f || original.z < 0.0001f)
                throw new InvalidOperationException(name + ": bounds degenerados en " + path);
            module.transform.localScale = Vector3.Scale(module.transform.localScale,
                new Vector3(size.x / original.x, size.y / original.y, size.z / original.z));
            module.transform.rotation = rotation;
            HospitalArtGeometry.AlignBase(module, position);
            if (collider) HospitalArtGeometry.Box(module);
            return module;
        }

        static void Opening(HospitalElementData item, HospitalLayoutData layout, Transform parent)
        {
            var width = (item.Size.x - item.openingWidth) / 2f;
            foreach (var side in new[] { -1f, 1f })
            {
                var offset = item.Rotation * Vector3.right * side * (item.openingWidth + width) / 2f;
                var column = HospitalArtGeometry.Cube(item.id + "_Jamb_" + side, parent,
                    item.Position + offset + Vector3.up * layout.ceilingHeight / 2f,
                    new Vector3(width, layout.ceilingHeight, layout.wallThickness), item.Rotation,
                    HomeArtMaterials.Solid("Cream"), true);
                Paint(column, "Wood");
            }
            var height = layout.ceilingHeight - item.openingHeight;
            var lintel = HospitalArtGeometry.Cube(item.id + "_Lintel", parent,
                item.Position + Vector3.up * (item.openingHeight + height / 2f),
                new Vector3(item.openingWidth, height, layout.wallThickness), item.Rotation,
                HomeArtMaterials.Solid("Cream"), true);
            Paint(lintel, "Cream");
            var frame = Fit(Frame, parent, item.id + "_Frame", item.Position, item.Rotation,
                new Vector3(item.openingWidth + 0.12f, item.openingHeight + 0.06f,
                    layout.wallThickness + 0.025f), false);
            Paint(frame, "Wood");
        }

        static void Band(HospitalElementData item, Transform parent, string name, float y,
            float height, float thickness)
        {
            if (height <= 0f) return;
            HospitalArtGeometry.Cube(item.id + "_" + name, parent,
                new Vector3(item.x, y + height / 2f, item.z), new Vector3(item.Size.x, height, thickness),
                item.Rotation, HomeArtMaterials.Solid("Cream"), true);
        }

        static void Skirting(HospitalElementData item, Transform parent)
        {
            HospitalArtGeometry.Cube(item.id + "_Skirting", parent,
                item.Position + Vector3.up * 0.05f,
                new Vector3(item.Size.x, 0.1f, item.Size.z + 0.012f), item.Rotation,
                HomeArtMaterials.Solid("Wood"), false);
        }

        static void Paint(GameObject module, string category)
        {
            foreach (var renderer in module.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterials = renderer.sharedMaterials.Select(_ => HomeArtMaterials.Solid(category))
                    .ToArray();
        }
    }
}
