using UnityEngine;

namespace LastWarRunner
{
    public static class CharacterFactory
    {
        public static GameObject CreatePlayerSoldier(Transform parent)
        {
            var root = CreateHumanoid(
                parent,
                "Soldier_Blue",
                body: new Color(0.92f, 0.93f, 0.95f),
                pants: new Color(0.2f, 0.28f, 0.45f),
                skin: new Color(1f, 0.82f, 0.7f),
                helmet: new Color(0.2f, 0.45f, 1f),
                accent: new Color(0.15f, 0.35f, 0.9f),
                scale: 0.42f,
                boss: false,
                playerTeam: true);
            return root;
        }

        public static GameObject CreateEnemyGrunt(Transform parent, int variant)
        {
            Color helmet = variant % 3 == 0
                ? new Color(0.9f, 0.15f, 0.18f)
                : variant % 3 == 1
                    ? new Color(0.75f, 0.1f, 0.12f)
                    : new Color(0.95f, 0.35f, 0.1f);

            return CreateHumanoid(
                parent,
                "Enemy_Grunt",
                body: new Color(0.25f, 0.22f, 0.22f),
                pants: new Color(0.18f, 0.16f, 0.16f),
                skin: new Color(0.95f, 0.75f, 0.62f),
                helmet: helmet,
                accent: new Color(0.85f, 0.2f, 0.15f),
                scale: 0.5f + (variant % 3) * 0.05f,
                boss: false,
                playerTeam: false);
        }

        public static GameObject CreateBoss(Transform parent, int variant)
        {
            Color vest = variant % 2 == 0
                ? new Color(0.85f, 0.12f, 0.15f)
                : new Color(0.9f, 0.45f, 0.1f);

            var root = CreateHumanoid(
                parent,
                "Enemy_Boss",
                body: vest,
                pants: new Color(0.15f, 0.14f, 0.14f),
                skin: new Color(0.98f, 0.78f, 0.65f),
                helmet: new Color(0.15f, 0.12f, 0.12f),
                accent: new Color(1f, 0.55f, 0.1f),
                scale: 1.35f,
                boss: true,
                playerTeam: false);

            // Mohawk
            var mohawk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mohawk.name = "Mohawk";
            mohawk.transform.SetParent(root.transform, false);
            mohawk.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            mohawk.transform.localScale = new Vector3(0.12f, 0.45f, 0.35f);
            ApplyColor(mohawk, new Color(1f, 0.45f, 0.05f));
            StripCollider(mohawk);

            return root;
        }

        static GameObject CreateHumanoid(
            Transform parent,
            string name,
            Color body,
            Color pants,
            Color skin,
            Color helmet,
            Color accent,
            float scale,
            bool boss,
            bool playerTeam)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one * scale;

            // Legs
            CreatePart(root.transform, "LegL", PrimitiveType.Capsule, new Vector3(-0.18f, 0.35f, 0f), new Vector3(0.28f, 0.35f, 0.28f), pants);
            CreatePart(root.transform, "LegR", PrimitiveType.Capsule, new Vector3(0.18f, 0.35f, 0f), new Vector3(0.28f, 0.35f, 0.28f), pants);

            // Torso
            CreatePart(root.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0f),
                boss ? new Vector3(0.85f, 0.7f, 0.45f) : new Vector3(0.7f, 0.65f, 0.4f), body);

            // Arms
            CreatePart(root.transform, "ArmL", PrimitiveType.Capsule, new Vector3(-0.48f, 0.95f, 0f), new Vector3(0.22f, 0.32f, 0.22f), skin);
            CreatePart(root.transform, "ArmR", PrimitiveType.Capsule, new Vector3(0.48f, 0.95f, 0f), new Vector3(0.22f, 0.32f, 0.22f), skin);

            // Head
            CreatePart(root.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.45f, 0.05f), new Vector3(0.42f, 0.42f, 0.42f), skin);

            // Helmet / hair
            CreatePart(root.transform, "Helmet", PrimitiveType.Sphere, new Vector3(0f, 1.55f, 0.02f),
                new Vector3(0.48f, 0.28f, 0.48f), helmet);

            // Visor
            CreatePart(root.transform, "Visor", PrimitiveType.Cube, new Vector3(0f, 1.5f, 0.2f),
                new Vector3(0.35f, 0.1f, 0.08f), new Color(0.1f, 0.1f, 0.12f));

            // Weapon
            if (playerTeam)
            {
                var gun = CreatePart(root.transform, "Gun", PrimitiveType.Cube, new Vector3(0.55f, 0.85f, 0.35f),
                    new Vector3(0.15f, 0.15f, 0.7f), accent);
                CreatePart(gun.transform, "Barrel", PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.55f),
                    new Vector3(0.08f, 0.25f, 0.08f), new Color(0.15f, 0.15f, 0.18f));
                // Backpack launcher vibe
                CreatePart(root.transform, "Pack", PrimitiveType.Cube, new Vector3(0f, 1.05f, -0.28f),
                    new Vector3(0.45f, 0.4f, 0.25f), accent);
            }
            else if (boss)
            {
                CreatePart(root.transform, "Club", PrimitiveType.Cube, new Vector3(0.7f, 0.9f, 0.4f),
                    new Vector3(0.25f, 0.25f, 1.1f), new Color(0.2f, 0.2f, 0.22f));
            }
            else
            {
                CreatePart(root.transform, "Rifle", PrimitiveType.Cube, new Vector3(0.5f, 0.85f, 0.3f),
                    new Vector3(0.12f, 0.12f, 0.65f), new Color(0.25f, 0.25f, 0.28f));
            }

            root.AddComponent<UnitBobAnim>();
            return root;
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

            var shader = Shader.Find("Standard") ?? Shader.Find("Diffuse");
            var mat = new Material(shader) { color = color };
            mat.SetFloat("_Glossiness", 0.35f);
            mat.SetFloat("_Metallic", 0.05f);
            renderer.sharedMaterial = mat;
        }
    }
}
