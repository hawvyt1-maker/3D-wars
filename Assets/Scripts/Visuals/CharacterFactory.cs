using UnityEngine;

namespace LastWarRunner
{
    /// <summary>
    /// Clean hypercasual soldiers (Last War ad style) — readable from high camera.
    /// </summary>
    public static class CharacterFactory
    {
        public static GameObject CreatePlayerSoldier(Transform parent)
        {
            var root = BuildSoldier(parent, "Soldier_Blue", true, false, 0);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.IdleCute;
            anim.Speed = 0.85f;
            return root;
        }

        public static GameObject CreateEnemyGrunt(Transform parent, int variant)
        {
            var root = BuildSoldier(parent, "Enemy_Grunt", false, false, variant);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.WalkMarch;
            anim.Speed = 1.15f + variant * 0.05f;
            return root;
        }

        public static GameObject CreateBoss(Transform parent, int variant)
        {
            var root = BuildSoldier(parent, "Enemy_Boss", false, true, variant);
            // Mohawk
            Part(root.transform, "Mohawk", PrimitiveType.Cube,
                new Vector3(0f, 1.72f, 0f), new Vector3(0.12f, 0.42f, 0.32f), VisualStyle.BossOrange, 0.4f);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.BossStomp;
            anim.Speed = 0.9f;
            return root;
        }

        static GameObject BuildSoldier(Transform parent, string name, bool player, bool boss, int variant)
        {
            float scale = boss ? 1.25f : (player ? 0.48f : 0.52f + (variant % 3) * 0.03f);

            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localScale = Vector3.one * scale;

            Color helmet = player ? VisualStyle.PlayerBlue
                : (variant % 2 == 0 ? VisualStyle.EnemyRed : VisualStyle.BossOrange);
            Color suit = player ? VisualStyle.PlayerWhite : VisualStyle.EnemyDark;
            Color pants = player ? VisualStyle.PlayerDark : new Color(0.15f, 0.12f, 0.14f);
            Color accent = player ? VisualStyle.PlayerBlue : VisualStyle.EnemyRed;

            // Shadow disc
            var shadow = Part(root.transform, "Shadow", PrimitiveType.Cylinder,
                new Vector3(0f, 0.01f, 0f), new Vector3(0.85f, 0.015f, 0.65f),
                new Color(0.08f, 0.1f, 0.14f), 0.1f);
            shadow.transform.localRotation = Quaternion.identity;

            // Legs
            Part(root.transform, "LegL", PrimitiveType.Capsule,
                new Vector3(-0.16f, 0.32f, 0f), new Vector3(0.26f, 0.32f, 0.26f), pants);
            Part(root.transform, "LegR", PrimitiveType.Capsule,
                new Vector3(0.16f, 0.32f, 0f), new Vector3(0.26f, 0.32f, 0.26f), pants);

            // Boots
            Part(root.transform, "BootL", PrimitiveType.Cube,
                new Vector3(-0.16f, 0.06f, 0.06f), new Vector3(0.28f, 0.12f, 0.36f), MetalDark());
            Part(root.transform, "BootR", PrimitiveType.Cube,
                new Vector3(0.16f, 0.06f, 0.06f), new Vector3(0.28f, 0.12f, 0.36f), MetalDark());

            // Torso
            Part(root.transform, "Torso", PrimitiveType.Capsule,
                new Vector3(0f, 0.85f, 0f),
                boss ? new Vector3(0.85f, 0.48f, 0.55f) : new Vector3(0.62f, 0.42f, 0.42f),
                suit, 0.65f);

            // Chest plate accent
            Part(root.transform, "Chest", PrimitiveType.Cube,
                new Vector3(0f, 0.95f, 0.18f),
                new Vector3(0.42f, 0.28f, 0.08f), accent, 0.7f);

            // Arms
            Part(root.transform, "ArmL", PrimitiveType.Capsule,
                new Vector3(-0.42f, 0.88f, 0f), new Vector3(0.2f, 0.28f, 0.2f), VisualStyle.Skin);
            Part(root.transform, "ArmR", PrimitiveType.Capsule,
                new Vector3(0.42f, 0.88f, 0f), new Vector3(0.2f, 0.28f, 0.2f), VisualStyle.Skin);

            // Head + helmet (clean, no messy face parts)
            Part(root.transform, "Head", PrimitiveType.Sphere,
                new Vector3(0f, 1.35f, 0.02f), new Vector3(0.42f, 0.42f, 0.42f), VisualStyle.Skin);

            Part(root.transform, "Helmet", PrimitiveType.Sphere,
                new Vector3(0f, 1.42f, 0f), new Vector3(0.48f, 0.34f, 0.5f), helmet, 0.75f);

            // Visor
            Part(root.transform, "Visor", PrimitiveType.Cube,
                new Vector3(0f, 1.38f, 0.2f), new Vector3(0.32f, 0.1f, 0.06f),
                new Color(0.05f, 0.08f, 0.12f), 0.9f);

            if (player)
            {
                var gun = Part(root.transform, "Gun", PrimitiveType.Cube,
                    new Vector3(0.48f, 0.78f, 0.28f), new Vector3(0.12f, 0.12f, 0.62f), accent, 0.8f);
                Part(gun.transform, "Barrel", PrimitiveType.Cylinder,
                    new Vector3(0f, 0f, 0.42f), new Vector3(0.07f, 0.18f, 0.07f), MetalDark());
                // Back pack cannon
                Part(root.transform, "Pack", PrimitiveType.Capsule,
                    new Vector3(0f, 0.95f, -0.28f), new Vector3(0.38f, 0.28f, 0.28f), accent, 0.7f);
            }
            else if (boss)
            {
                Part(root.transform, "Club", PrimitiveType.Cube,
                    new Vector3(0.65f, 0.85f, 0.35f), new Vector3(0.22f, 0.22f, 1.05f), MetalDark());
                Part(root.transform, "Pad", PrimitiveType.Sphere,
                    new Vector3(-0.55f, 1.05f, 0f), new Vector3(0.38f, 0.28f, 0.38f), helmet, 0.6f);
            }
            else
            {
                Part(root.transform, "Rifle", PrimitiveType.Cube,
                    new Vector3(0.45f, 0.78f, 0.25f), new Vector3(0.1f, 0.1f, 0.55f), MetalDark());
            }

            return root;
        }

        static Color MetalDark() => VisualStyle.Metal;

        static GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color, float gloss = 0.55f)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (type == PrimitiveType.Cylinder)
                go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var col = go.GetComponent<Collider>();
            if (col != null)
                Object.DestroyImmediate(col);

            VisualStyle.Paint(go, color, gloss);
            return go;
        }

        public static void ApplyColor(GameObject go, Color color)
        {
            VisualStyle.Paint(go, color, 0.6f, color.r > 0.9f && color.g > 0.7f);
        }
    }
}
