using UnityEngine;

namespace LastWarRunner
{
    public static class CharacterFactory
    {
        static Shader _toonShader;
        static readonly Color Outline = new Color(0.12f, 0.1f, 0.18f);

        public static GameObject CreatePlayerSoldier(Transform parent)
        {
            var root = CreateChibi(
                parent,
                "Soldier_Blue",
                suit: new Color(0.95f, 0.97f, 1f),
                pants: new Color(0.25f, 0.4f, 0.95f),
                skin: new Color(1f, 0.86f, 0.78f),
                hair: new Color(0.25f, 0.55f, 1f),
                accent: new Color(0.35f, 0.75f, 1f),
                scale: 0.38f,
                boss: false,
                playerTeam: true,
                variant: 0);

            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.IdleCute;
            anim.Speed = 1f;
            return root;
        }

        public static GameObject CreateEnemyGrunt(Transform parent, int variant)
        {
            Color hair = variant % 3 == 0
                ? new Color(1f, 0.25f, 0.35f)
                : variant % 3 == 1
                    ? new Color(1f, 0.45f, 0.15f)
                    : new Color(0.95f, 0.2f, 0.55f);

            var root = CreateChibi(
                parent,
                "Enemy_Grunt",
                suit: new Color(0.35f, 0.28f, 0.32f),
                pants: new Color(0.22f, 0.18f, 0.2f),
                skin: new Color(1f, 0.84f, 0.76f),
                hair: hair,
                accent: new Color(1f, 0.35f, 0.3f),
                scale: 0.46f + (variant % 3) * 0.04f,
                boss: false,
                playerTeam: false,
                variant: variant);

            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.WalkMarch;
            anim.Speed = 1f + variant * 0.08f;
            return root;
        }

        public static GameObject CreateBoss(Transform parent, int variant)
        {
            Color suit = variant % 2 == 0
                ? new Color(0.95f, 0.2f, 0.3f)
                : new Color(1f, 0.5f, 0.15f);

            var root = CreateChibi(
                parent,
                "Enemy_Boss",
                suit: suit,
                pants: new Color(0.18f, 0.14f, 0.16f),
                skin: new Color(1f, 0.85f, 0.75f),
                hair: new Color(1f, 0.55f, 0.1f),
                accent: new Color(1f, 0.85f, 0.2f),
                scale: 1.15f,
                boss: true,
                playerTeam: false,
                variant: variant);

            // Anime mohawk fins
            CreatePart(root.transform, "Mohawk", PrimitiveType.Cube,
                new Vector3(0f, 2.35f, -0.05f), new Vector3(0.14f, 0.55f, 0.4f),
                new Color(1f, 0.4f, 0.1f));
            CreatePart(root.transform, "Mohawk2", PrimitiveType.Cube,
                new Vector3(0f, 2.55f, -0.05f), new Vector3(0.1f, 0.35f, 0.28f),
                new Color(1f, 0.75f, 0.2f));

            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.BossStomp;
            anim.Speed = 0.9f;
            return root;
        }

        static GameObject CreateChibi(
            Transform parent,
            string name,
            Color suit,
            Color pants,
            Color skin,
            Color hair,
            Color accent,
            float scale,
            bool boss,
            bool playerTeam,
            int variant)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * scale;

            float headY = boss ? 1.85f : 1.55f;
            float headSize = boss ? 1.15f : 1.05f;

            // Soft ground shadow blob
            CreatePart(root.transform, "Shadow", PrimitiveType.Cylinder,
                new Vector3(0f, 0.02f, 0f), new Vector3(0.9f, 0.01f, 0.7f),
                new Color(0.15f, 0.18f, 0.28f));

            // Short cartoon legs
            CreatePart(root.transform, "LegL", PrimitiveType.Capsule,
                new Vector3(-0.22f, 0.28f, 0f), new Vector3(0.32f, 0.28f, 0.32f), pants);
            CreatePart(root.transform, "LegR", PrimitiveType.Capsule,
                new Vector3(0.22f, 0.28f, 0f), new Vector3(0.32f, 0.28f, 0.32f), pants);

            // Shoes
            CreatePart(root.transform, "ShoeL", PrimitiveType.Sphere,
                new Vector3(-0.22f, 0.08f, 0.08f), new Vector3(0.34f, 0.18f, 0.4f), accent);
            CreatePart(root.transform, "ShoeR", PrimitiveType.Sphere,
                new Vector3(0.22f, 0.08f, 0.08f), new Vector3(0.34f, 0.18f, 0.4f), accent);

            // Torso (rounded cube feel)
            CreatePart(root.transform, "Torso", PrimitiveType.Cube,
                new Vector3(0f, 0.78f, 0f),
                boss ? new Vector3(1.05f, 0.7f, 0.55f) : new Vector3(0.85f, 0.6f, 0.5f),
                suit);

            // Scarf / collar pop
            CreatePart(root.transform, "Collar", PrimitiveType.Cube,
                new Vector3(0f, 1.05f, 0.05f), new Vector3(0.7f, 0.12f, 0.55f), accent);

            // Arms
            CreatePart(root.transform, "ArmL", PrimitiveType.Capsule,
                new Vector3(-0.58f, 0.82f, 0f), new Vector3(0.26f, 0.28f, 0.26f), skin);
            CreatePart(root.transform, "ArmR", PrimitiveType.Capsule,
                new Vector3(0.58f, 0.82f, 0f), new Vector3(0.26f, 0.28f, 0.26f), skin);

            // Big anime head + outline shell
            CreatePart(root.transform, "HeadOutline", PrimitiveType.Sphere,
                new Vector3(0f, headY, 0.02f), Vector3.one * (headSize * 1.08f), Outline);
            CreatePart(root.transform, "Head", PrimitiveType.Sphere,
                new Vector3(0f, headY, 0.02f), Vector3.one * headSize, skin);

            // Hair helmet cap
            CreatePart(root.transform, "Hair", PrimitiveType.Sphere,
                new Vector3(0f, headY + 0.22f, -0.05f),
                new Vector3(headSize * 1.05f, headSize * 0.7f, headSize * 1.05f), hair);

            // Side hair tufts
            CreatePart(root.transform, "TuftL", PrimitiveType.Sphere,
                new Vector3(-0.45f * headSize, headY + 0.05f, 0f),
                new Vector3(0.28f, 0.35f, 0.28f), hair);
            CreatePart(root.transform, "TuftR", PrimitiveType.Sphere,
                new Vector3(0.45f * headSize, headY + 0.05f, 0f),
                new Vector3(0.28f, 0.35f, 0.28f), hair);

            CreateAnimeFace(root.transform, headY, headSize, playerTeam, variant);

            if (playerTeam)
            {
                var gun = CreatePart(root.transform, "Gun", PrimitiveType.Cube,
                    new Vector3(0.62f, 0.75f, 0.35f), new Vector3(0.18f, 0.18f, 0.75f), accent);
                CreatePart(gun.transform, "Barrel", PrimitiveType.Cylinder,
                    new Vector3(0f, 0f, 0.55f), new Vector3(0.1f, 0.22f, 0.1f),
                    new Color(0.2f, 0.25f, 0.35f));
                CreatePart(root.transform, "Pack", PrimitiveType.Sphere,
                    new Vector3(0f, 0.9f, -0.35f), new Vector3(0.55f, 0.45f, 0.35f),
                    new Color(0.4f, 0.7f, 1f));
            }
            else if (boss)
            {
                CreatePart(root.transform, "Club", PrimitiveType.Cube,
                    new Vector3(0.85f, 0.85f, 0.45f), new Vector3(0.28f, 0.28f, 1.2f),
                    new Color(0.25f, 0.22f, 0.3f));
                CreatePart(root.transform, "Shoulder", PrimitiveType.Sphere,
                    new Vector3(-0.7f, 1.05f, 0f), new Vector3(0.45f, 0.35f, 0.45f), accent);
            }
            else
            {
                CreatePart(root.transform, "Rifle", PrimitiveType.Cube,
                    new Vector3(0.55f, 0.75f, 0.3f), new Vector3(0.14f, 0.14f, 0.7f),
                    new Color(0.3f, 0.28f, 0.35f));
            }

            return root;
        }

        static void CreateAnimeFace(Transform root, float headY, float headSize, bool playerTeam, int variant)
        {
            float faceZ = 0.42f * headSize;
            Color eyeWhite = Color.white;
            Color pupil = playerTeam ? new Color(0.15f, 0.35f, 0.95f) : new Color(0.85f, 0.15f, 0.2f);
            Color blush = new Color(1f, 0.55f, 0.65f, 0.55f);

            // Eyes
            CreatePart(root, "EyeL", PrimitiveType.Sphere,
                new Vector3(-0.22f * headSize, headY + 0.02f, faceZ),
                new Vector3(0.28f, 0.34f, 0.12f), eyeWhite);
            CreatePart(root, "EyeR", PrimitiveType.Sphere,
                new Vector3(0.22f * headSize, headY + 0.02f, faceZ),
                new Vector3(0.28f, 0.34f, 0.12f), eyeWhite);

            CreatePart(root, "PupilL", PrimitiveType.Sphere,
                new Vector3(-0.22f * headSize, headY + 0.01f, faceZ + 0.05f),
                new Vector3(0.14f, 0.18f, 0.08f), pupil);
            CreatePart(root, "PupilR", PrimitiveType.Sphere,
                new Vector3(0.22f * headSize, headY + 0.01f, faceZ + 0.05f),
                new Vector3(0.14f, 0.18f, 0.08f), pupil);

            // Highlights
            CreatePart(root, "ShineL", PrimitiveType.Sphere,
                new Vector3(-0.18f * headSize, headY + 0.08f, faceZ + 0.08f),
                new Vector3(0.07f, 0.07f, 0.05f), Color.white);
            CreatePart(root, "ShineR", PrimitiveType.Sphere,
                new Vector3(0.26f * headSize, headY + 0.08f, faceZ + 0.08f),
                new Vector3(0.07f, 0.07f, 0.05f), Color.white);

            // Blush
            CreatePart(root, "BlushL", PrimitiveType.Sphere,
                new Vector3(-0.32f * headSize, headY - 0.12f, faceZ * 0.9f),
                new Vector3(0.16f, 0.08f, 0.06f), blush);
            CreatePart(root, "BlushR", PrimitiveType.Sphere,
                new Vector3(0.32f * headSize, headY - 0.12f, faceZ * 0.9f),
                new Vector3(0.16f, 0.08f, 0.06f), blush);

            // Tiny mouth
            CreatePart(root, "Mouth", PrimitiveType.Sphere,
                new Vector3(0f, headY - 0.22f, faceZ + 0.02f),
                new Vector3(0.12f, 0.06f, 0.05f),
                playerTeam ? new Color(1f, 0.45f, 0.55f) : new Color(0.55f, 0.1f, 0.15f));

            // Angry brow for enemies
            if (!playerTeam)
            {
                CreatePart(root, "BrowL", PrimitiveType.Cube,
                    new Vector3(-0.22f * headSize, headY + 0.18f, faceZ + 0.02f),
                    new Vector3(0.22f, 0.05f, 0.05f), Outline).transform.localRotation = Quaternion.Euler(0f, 0f, 25f);
                CreatePart(root, "BrowR", PrimitiveType.Cube,
                    new Vector3(0.22f * headSize, headY + 0.18f, faceZ + 0.02f),
                    new Vector3(0.22f, 0.05f, 0.05f), Outline).transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            }
        }

        static GameObject CreatePart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (type == PrimitiveType.Cylinder)
                go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ApplyColor(go, color);
            StripCollider(go);
            return go;
        }

        static void StripCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col != null)
                Object.DestroyImmediate(col);
        }

        public static void ApplyColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
                return;

            if (_toonShader == null)
                _toonShader = Shader.Find("LastWar/CartoonToon");

            Shader shader = _toonShader != null
                ? _toonShader
                : (Shader.Find("Standard") ?? Shader.Find("Diffuse"));

            var mat = new Material(shader);
            if (mat.HasProperty("_Color"))
                mat.color = color;
            if (mat.HasProperty("_ShadowColor"))
            {
                Color shadow = Color.Lerp(color, new Color(0.45f, 0.5f, 0.75f), 0.45f);
                shadow.a = 1f;
                mat.SetColor("_ShadowColor", shadow);
            }

            if (color.a < 0.99f && shader.name.Contains("Standard"))
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.renderQueue = 3000;
            }

            renderer.sharedMaterial = mat;
        }
    }
}
