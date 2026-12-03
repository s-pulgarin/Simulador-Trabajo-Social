using System;
using System.Collections.Generic;

namespace TrabajoSocial.Editor.Art
{
    [Serializable]
    public sealed class ArtInventoryData
    {
        public List<ArtPackageData> packages = new List<ArtPackageData>();
    }

    [Serializable]
    public sealed class ArtPackageData
    {
        public string name;
        public int models;
        public int prefabs;
        public int materials;
        public int textures;
        public List<string> licenses = new List<string>();
        public List<ArtModelData> entries = new List<ArtModelData>();
    }

    [Serializable]
    public sealed class ArtModelData
    {
        public string path;
        public long triangles;
        public long vertices;
        public float sizeX;
        public float sizeY;
        public float sizeZ;
        public float baseY;
        public float importScale = 1f;
        public string pivot;
        public int submeshes;
        public List<string> materials = new List<string>();
        public List<string> shaders = new List<string>();
        public string compatibility;
        public string category;
        public List<string> flags = new List<string>();
        public string error;
    }
}
