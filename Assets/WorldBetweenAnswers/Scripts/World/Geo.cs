using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Greybox geometry helpers. Positions are world-space; parents are unscaled.</summary>
    public static class Geo
    {
        public static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material material, bool collider = true) =>
            Primitive(PrimitiveType.Cube, parent, name, center, size, material, collider);

        public static GameObject Cylinder(Transform parent, string name, Vector3 center, float radius, float height, Material material, bool collider = true) =>
            Primitive(PrimitiveType.Cylinder, parent, name, center, new Vector3(radius * 2f, height * 0.5f, radius * 2f), material, collider);

        public static GameObject Sphere(Transform parent, string name, Vector3 center, float diameter, Material material, bool collider = false) =>
            Primitive(PrimitiveType.Sphere, parent, name, center, Vector3.one * diameter, material, collider);

        public static GameObject Primitive(PrimitiveType type, Transform parent, string name, Vector3 center, Vector3 scale, Material material, bool collider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider) RemoveCollider(go);
            return go;
        }

        public static void RemoveCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col == null) return;
            col.enabled = false;
            Object.Destroy(col);
        }

        static Font _labelFont;

        /// <summary>World-space text that turns to face the camera.</summary>
        public static TextMesh Label(Transform parent, Vector3 position, string text, Color color, float characterSize = 0.08f)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = characterSize;
            mesh.fontSize = 64;
            mesh.color = color;
            var font = LabelFont();
            if (font != null)
            {
                mesh.font = font;
                go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
            go.AddComponent<Billboard>();
            return mesh;
        }

        static Font LabelFont()
        {
            if (_labelFont != null) return _labelFont;
            // Unity 2022.2+ ships LegacyRuntime.ttf; older versions ship Arial.ttf.
            foreach (var name in new[] { "LegacyRuntime.ttf", "Arial.ttf" })
            {
                try
                {
                    _labelFont = Resources.GetBuiltinResource<Font>(name);
                }
                catch (System.Exception)
                {
                    _labelFont = null;
                }
                if (_labelFont != null) break;
            }
            return _labelFont;
        }

        public static Light PointLight(Transform parent, Vector3 position, Color color, float range, float intensity)
        {
            var go = new GameObject("Practical Light");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }
    }
}
