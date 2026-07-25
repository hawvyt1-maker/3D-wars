using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    /// <summary>Shared materials so the game looks consistent (not random kid-craft mats).</summary>
    public static class VisualStyle
    {
        static readonly Dictionary<int, Material> Cache = new Dictionary<int, Material>();
        static Shader _shader;

        public static readonly Color PlayerBlue = new Color(0.20f, 0.55f, 1f);
        public static readonly Color PlayerWhite = new Color(0.95f, 0.96f, 0.98f);
        public static readonly Color PlayerDark = new Color(0.18f, 0.28f, 0.48f);
        public static readonly Color Skin = new Color(1f, 0.80f, 0.68f);
        public static readonly Color EnemyRed = new Color(0.92f, 0.18f, 0.22f);
        public static readonly Color EnemyDark = new Color(0.22f, 0.18f, 0.20f);
        public static readonly Color BossOrange = new Color(1f, 0.45f, 0.12f);
        public static readonly Color Metal = new Color(0.22f, 0.24f, 0.28f);
        public static readonly Color Road = new Color(0.34f, 0.36f, 0.40f);
        public static readonly Color Water = new Color(0.18f, 0.55f, 0.95f);
        public static readonly Color Gold = new Color(1f, 0.85f, 0.25f);

        public static Material Mat(Color color, float gloss = 0.55f, float metal = 0.05f, bool emit = false)
        {
            int key = color.GetHashCode() ^ gloss.GetHashCode() << 1 ^ metal.GetHashCode() << 2 ^ (emit ? 1 : 0);
            if (Cache.TryGetValue(key, out var existing) && existing != null)
                return existing;

            if (_shader == null)
            {
                _shader = Shader.Find("LastWar/CartoonToon");
                if (_shader == null)
                    _shader = Shader.Find("Standard");
            }

            var mat = new Material(_shader);
            if (mat.HasProperty("_Color"))
                mat.color = color;
            if (mat.HasProperty("_ShadowColor"))
                mat.SetColor("_ShadowColor", Color.Lerp(color, new Color(0.35f, 0.4f, 0.55f), 0.35f));
            if (mat.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", gloss);
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", metal);
            if (emit && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.4f);
            }

            Cache[key] = mat;
            return mat;
        }

        public static void Paint(GameObject go, Color color, float gloss = 0.55f, bool emit = false)
        {
            var r = go.GetComponent<Renderer>();
            if (r != null)
                r.sharedMaterial = Mat(color, gloss, 0.05f, emit);
        }
    }
}
