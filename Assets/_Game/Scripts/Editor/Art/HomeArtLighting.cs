using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrabajoSocial.Editor.Art
{
    public static class HomeArtLighting
    {
        public static void Build(HospitalLayoutData layout, Transform parent)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.8f, 0.72f, 0.58f);
            RenderSettings.ambientEquatorColor = new Color(0.64f, 0.55f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.4f, 0.33f, 0.25f);
            var skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                var sky = HospitalArtMaterials.Solid("Home/DaySky", HomeArtMaterials.Palette["Cream"]);
                sky.shader = skyShader;
                sky.SetColor("_SkyTint", new Color(0.72f, 0.74f, 0.72f));
                sky.SetColor("_GroundColor", HomeArtMaterials.Palette["Pavement"]);
                sky.SetFloat("_Exposure", 1.2f);
                sky.SetFloat("_AtmosphereThickness", 0.8f);
                EditorUtility.SetDirty(sky);
                AssetDatabase.SaveAssetIfDirty(sky);
                RenderSettings.skybox = sky;
            }
            var sun = HospitalArtGeometry.Group("SoftDaylight", parent).gameObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
            sun.color = new Color(1f, 0.94f, 0.81f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.35f;
            RenderSettings.sun = sun;
            foreach (var item in layout.elements.Where(item => item.type == "light"))
            {
                // Bajadas de la zona del techo (evita manchas intensas) y algo más cálidas/tenues que el hospital.
                var position = item.Position;
                position.y = Mathf.Min(position.y, layout.ceilingHeight - 0.95f);
                Point(item.id, parent, position, item.lightIntensity * 0.85f,
                    item.lightRange, Mathf.Min(item.lightTemperature, 3400f));
            }
            foreach (var window in layout.elements.Where(item => item.type == "window"))
            {
                var room = layout.rooms.Single(candidate => candidate.id == window.room);
                var inward = HospitalArtOrientation.WallNormal(room, window.Position);
                Point(window.id + "_Fill", parent, window.Position + inward * 0.5f + Vector3.up * 0.5f,
                    0.45f, 5f, 5000f);
            }
            var lamp = layout.elements.Single(item => item.id == "floor_lamp");
            Point("LampFill", parent, lamp.Position + Vector3.up * 1.35f, 0.18f, 2.5f, 3000f);
        }

        static void Point(string name, Transform parent, Vector3 position,
            float intensity, float range, float temperature)
        {
            var light = HospitalArtGeometry.Group(name, parent).gameObject.AddComponent<Light>();
            light.transform.position = position;
            light.type = LightType.Point;
            light.useColorTemperature = true;
            light.colorTemperature = temperature;
            light.color = Color.white;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }
    }
}
