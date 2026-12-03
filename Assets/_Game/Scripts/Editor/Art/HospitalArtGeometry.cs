using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtGeometry
    {
        public static Transform Group(string name, Transform parent)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        public static GameObject Instantiate(string path, Transform parent, string name,
            Vector3 position, Quaternion rotation, Vector3 scale)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
            {
                throw new InvalidOperationException(name + ": no se puede cargar " + path);
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            // Las poses y eliminación de componentes requieren una instancia editable sin restricciones de prefab.
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);
            instance.name = name;
            instance.transform.SetPositionAndRotation(position, rotation);
            instance.transform.localScale = Vector3.Scale(instance.transform.localScale, scale);
            RemovePhysics(instance);
            AlignBase(instance, position);
            return instance;
        }

        public static Bounds Bounds(GameObject instance)
        {
            var renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                throw new InvalidOperationException(instance.name + ": faltan renderers");
            }
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1))
            {
                bounds.Encapsulate(renderer.bounds);
            }
            return bounds;
        }

        public static void AlignBase(GameObject instance, Vector3 target)
        {
            var bounds = Bounds(instance);
            instance.transform.position += target - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        public static void Box(GameObject instance)
        {
            var bounds = new Bounds();
            var first = true;
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                var local = renderer.localBounds;
                for (var corner = 0; corner < 8; corner++)
                {
                    var point = local.center + Vector3.Scale(local.extents, new Vector3(
                        (corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1,
                        (corner & 4) == 0 ? -1 : 1));
                    point = instance.transform.InverseTransformPoint(renderer.transform.TransformPoint(point));
                    if (first)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        first = false;
                    }
                    else
                    {
                        bounds.Encapsulate(point);
                    }
                }
            }
            var box = instance.AddComponent<BoxCollider>();
            box.center = bounds.center;
            box.size = bounds.size;
            box.isTrigger = false;
        }

        public static GameObject Cube(string name, Transform parent, Vector3 position,
            Vector3 size, Quaternion rotation, Material material, bool collider)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.SetPositionAndRotation(position, rotation);
            cube.transform.localScale = size;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider)
            {
                UnityEngine.Object.DestroyImmediate(cube.GetComponent<Collider>());
            }
            return cube;
        }

        public static void RemovePhysics(GameObject instance)
        {
            foreach (var joint in instance.GetComponentsInChildren<Joint>(true))
            {
                UnityEngine.Object.DestroyImmediate(joint);
            }
            foreach (var body in instance.GetComponentsInChildren<Rigidbody>(true))
            {
                UnityEngine.Object.DestroyImmediate(body);
            }
            foreach (var collider in instance.GetComponentsInChildren<Collider>(true))
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }
        }

        public static int CleanScripts(Transform root)
        {
            var removed = 0;
            foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                {
                    continue;
                }
                var ns = behaviour.GetType().Namespace ?? "";
                if (ns.StartsWith("TrabajoSocial.", StringComparison.Ordinal))
                {
                    continue;
                }
                UnityEngine.Object.DestroyImmediate(behaviour);
                removed++;
            }
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(transform.gameObject);
                transform.gameObject.layer = 0;
            }
            return removed;
        }

        public static void MakeStatic(Transform root)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(transform.gameObject,
                    StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI |
                    StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            }
        }
    }
}
