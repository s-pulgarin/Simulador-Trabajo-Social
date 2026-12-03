using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtDetails
    {
        public static GameObject Build(HospitalElementData item, Transform parent)
        {
            var board = item.text == "Agenda";
            var material = HospitalArtMaterials.Solid(board ? "Props/Whiteboard_White" : "Props/Shelf_Wood",
                board ? new Color(0.96f, 0.96f, 0.94f) : new Color(0.53f, 0.39f, 0.26f));
            var visual = HospitalArtGeometry.Cube("Visual", parent,
                item.Position + Vector3.up * item.Size.y / 2f, item.Size, item.Rotation, material, false);
            if (board)
            {
                var frame = HospitalArtMaterials.Solid("Props/Board_Frame", new Color(0.38f, 0.4f, 0.42f));
                foreach (var side in new[] { -1f, 1f })
                {
                    HospitalArtGeometry.Cube("Frame_H", parent, item.Position +
                        new Vector3(0f, item.Size.y * (side + 1f) / 2f, -0.005f),
                        new Vector3(item.Size.x, 0.025f, 0.04f), item.Rotation, frame, false);
                    HospitalArtGeometry.Cube("Frame_V", parent, item.Position +
                        new Vector3(side * (item.Size.x / 2f - 0.0125f), item.Size.y / 2f, -0.005f),
                        new Vector3(0.025f, item.Size.y, 0.04f), item.Rotation, frame, false);
                }
            }
            return visual;
        }
    }
}
