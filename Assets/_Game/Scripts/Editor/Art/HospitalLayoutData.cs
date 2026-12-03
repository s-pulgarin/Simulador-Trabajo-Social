using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    [Serializable]
    public sealed class HospitalLayoutData
    {
        public int schemaVersion = 1;
        public float ceilingHeight = 3f;
        public float moduleSize = 2f;
        public float wallThickness = 0.31f;
        public float passageWidth = 1.24f;
        public string notes;
        public string scene;
        public List<LayoutZoneData> zones = new List<LayoutZoneData>();
        public List<LayoutSubzoneData> subzones = new List<LayoutSubzoneData>();
        public List<LayoutRouteData> routes = new List<LayoutRouteData>();
        public List<HospitalRoomData> rooms = new List<HospitalRoomData>();
        public List<HospitalElementData> elements = new List<HospitalElementData>();
        public List<HospitalFallbackData> fallbacks = new List<HospitalFallbackData>();
    }

    [Serializable]
    public sealed class HospitalRoomData
    {
        public string id;
        public string locationId;
        public float x0;
        public float x1;
        public float z0;
        public float z1;
        public Vector3 spawn;
        public float spawnYaw = 180f;

        public bool Contains(float x, float z, float margin = 0f)
        {
            return x >= x0 + margin && x <= x1 - margin && z >= z0 + margin && z <= z1 - margin;
        }
    }

    [Serializable]
    public sealed class HospitalElementData
    {
        public string id;
        public string type;
        public string room;
        public float x;
        public float y;
        public float z;
        public float yaw;
        public LayoutFaceTargetData faceTarget;
        public string supportId;
        public bool wallMounted;
        public Vector3 rotation;
        public string asset;
        public Vector3 scale = Vector3.one;
        public Vector3 assetSize;
        public string anchorKey;
        public string collider = "none";
        public int characterIndex;
        public string text;
        public float openingWidth;
        public float openingHeight;
        public Vector3 interactionSize;
        public Vector3 interactionOffset;
        public string seatId;
        public string pose;
        public float lightRange;
        public float lightIntensity;
        public float lightTemperature;

        public Vector3 Position => new Vector3(x, y, z);
        public Quaternion Rotation => Quaternion.Euler(rotation.x, yaw + rotation.y +
            (wallMounted ? HospitalArtOrientation.FurnitureOffset(asset) : 0f), rotation.z);
        public Vector3 Size => Vector3.Scale(assetSize, scale);

        public Vector3 WorldSize
        {
            get { return BoundsSize(Rotation); }
        }

        public Vector3 LocalSize
        {
            get { return BoundsSize(Quaternion.Euler(rotation)); }
        }

        Vector3 BoundsSize(Quaternion orientation)
        {
            var a = orientation * new Vector3(Size.x, 0f, 0f);
            var b = orientation * new Vector3(0f, Size.y, 0f);
            var c = orientation * new Vector3(0f, 0f, Size.z);
            return new Vector3(Mathf.Abs(a.x) + Mathf.Abs(b.x) + Mathf.Abs(c.x),
                Mathf.Abs(a.y) + Mathf.Abs(b.y) + Mathf.Abs(c.y),
                Mathf.Abs(a.z) + Mathf.Abs(b.z) + Mathf.Abs(c.z));
        }
    }

    [Serializable]
    public sealed class LayoutFaceTargetData
    {
        public float x;
        public float z;
    }

    [Serializable]
    public sealed class LayoutZoneData
    {
        public string locationId;
        public Vector3 center;
        public Vector3 size;
        public Vector3 spawn;
        public float spawnYaw;
    }

    [Serializable]
    public sealed class LayoutSubzoneData
    {
        public string id;
        public string room;
        public float x0;
        public float x1;
        public float z0;
        public float z1;
    }

    [Serializable]
    public sealed class LayoutRouteData
    {
        public string anchorKey;
        public List<Vector3> points = new List<Vector3>();
    }

    [Serializable]
    public sealed class HospitalFallbackData
    {
        public string locationId;
        public string anchorKey;
    }
}
