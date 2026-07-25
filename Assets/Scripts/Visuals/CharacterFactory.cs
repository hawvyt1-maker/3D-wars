using UnityEngine;

namespace LastWarRunner
{
    /// <summary>Last War ad style: blue toy soldiers vs red horde + blonde boss.</summary>
    public static class CharacterFactory
    {
        public static GameObject CreatePlayerSoldier(Transform parent)
        {
            var root = BuildToySoldier(parent, "BlueSoldier", true, false, 0, WeaponLoadout.CurrentTier);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.IdleCute;
            anim.Speed = 0.9f;
            return root;
        }

        public static GameObject CreateEnemyGrunt(Transform parent, int variant)
        {
            var root = BuildToySoldier(parent, "RedSoldier", false, false, variant, 0);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.WalkMarch;
            anim.Speed = 1.2f;
            return root;
        }

        public static GameObject CreateBoss(Transform parent, int variant)
        {
            var root = BuildBoss(parent, variant);
            var anim = root.AddComponent<CartoonAnim>();
            anim.Mode = CartoonAnimMode.BossStomp;
            anim.Speed = 0.85f;
            return root;
        }

        static GameObject BuildToySoldier(Transform parent, string name, bool player, bool boss, int variant, int weaponTier)
        {
            float scale = player ? 0.52f : 0.55f + (variant % 3) * 0.03f;
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localScale = Vector3.one * scale;

            Color shirt = player ? new Color(0.25f, 0.55f, 1f) : new Color(0.9f, 0.18f, 0.22f);
            Color pants = player ? new Color(0.15f, 0.3f, 0.65f) : new Color(0.45f, 0.1f, 0.12f);
            Color cap = player ? new Color(0.2f, 0.5f, 1f) : new Color(0.95f, 0.15f, 0.18f);
            Color skin = new Color(1f, 0.82f, 0.7f);

            // Soft contact shadow
            Part(root.transform, "Shadow", PrimitiveType.Cylinder,
                new Vector3(0f, 0.01f, 0f), new Vector3(0.9f, 0.012f, 0.7f),
                new Color(0.1f, 0.12f, 0.16f), 0.05f).transform.localRotation = Quaternion.identity;

            // Legs / boots
            Part(root.transform, "LegL", PrimitiveType.Capsule, new Vector3(-0.15f, 0.3f, 0f), new Vector3(0.24f, 0.3f, 0.24f), pants);
            Part(root.transform, "LegR", PrimitiveType.Capsule, new Vector3(0.15f, 0.3f, 0f), new Vector3(0.24f, 0.3f, 0.24f), pants);
            Part(root.transform, "BootL", PrimitiveType.Cube, new Vector3(-0.15f, 0.05f, 0.05f), new Vector3(0.26f, 0.1f, 0.34f), VisualStyle.Metal);
            Part(root.transform, "BootR", PrimitiveType.Cube, new Vector3(0.15f, 0.05f, 0.05f), new Vector3(0.26f, 0.1f, 0.34f), VisualStyle.Metal);

            // Torso (shirt)
            Part(root.transform, "Torso", PrimitiveType.Capsule,
                new Vector3(0f, 0.82f, 0f), new Vector3(0.58f, 0.4f, 0.4f), shirt, 0.7f);

            // Arms
            Part(root.transform, "ArmL", PrimitiveType.Capsule, new Vector3(-0.4f, 0.85f, 0f), new Vector3(0.18f, 0.26f, 0.18f), skin);
            Part(root.transform, "ArmR", PrimitiveType.Capsule, new Vector3(0.4f, 0.85f, 0f), new Vector3(0.18f, 0.26f, 0.18f), skin);

            // Head
            Part(root.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.28f, 0.02f), new Vector3(0.4f, 0.4f, 0.4f), skin);

            // Cap (classic Last War blue/red hat)
            Part(root.transform, "Helmet", PrimitiveType.Sphere,
                new Vector3(0f, 1.38f, 0f), new Vector3(0.46f, 0.28f, 0.46f), cap, 0.8f);
            Part(root.transform, "Brim", PrimitiveType.Cylinder,
                new Vector3(0f, 1.28f, 0.12f), new Vector3(0.42f, 0.03f, 0.42f), Color.Lerp(cap, Color.black, 0.15f));

            // Simple visor eyes
            Part(root.transform, "Visor", PrimitiveType.Cube,
                new Vector3(0f, 1.3f, 0.18f), new Vector3(0.28f, 0.08f, 0.05f), new Color(0.08f, 0.1f, 0.14f));

            if (player)
                AttachWeapon(root.transform, weaponTier, shirt);
            else
            {
                Part(root.transform, "Rifle", PrimitiveType.Cube,
                    new Vector3(0.42f, 0.75f, 0.22f), new Vector3(0.1f, 0.1f, 0.55f), VisualStyle.Metal);
            }

            return root;
        }

        static void AttachWeapon(Transform root, int tier, Color accent)
        {
            // tier 0 rifle, 1 gatling, 2 rocket, 3 dual beam
            switch (Mathf.Clamp(tier, 0, 3))
            {
                case 0:
                    Part(root, "Gun", PrimitiveType.Cube,
                        new Vector3(0.45f, 0.75f, 0.28f), new Vector3(0.12f, 0.12f, 0.65f), accent, 0.85f);
                    break;
                case 1:
                    Part(root, "Gun", PrimitiveType.Cylinder,
                        new Vector3(0.48f, 0.78f, 0.35f), new Vector3(0.22f, 0.35f, 0.22f), VisualStyle.Metal, 0.9f);
                    Part(root, "Pack", PrimitiveType.Cube,
                        new Vector3(0f, 0.95f, -0.28f), new Vector3(0.45f, 0.35f, 0.25f), accent, 0.8f);
                    break;
                case 2:
                    Part(root, "Gun", PrimitiveType.Capsule,
                        new Vector3(0.5f, 0.85f, 0.4f), new Vector3(0.28f, 0.22f, 0.7f), new Color(0.9f, 0.35f, 0.15f), 0.85f);
                    Part(root, "Pack", PrimitiveType.Sphere,
                        new Vector3(0f, 1f, -0.32f), new Vector3(0.5f, 0.4f, 0.35f), VisualStyle.Gold, 0.9f);
                    break;
                default:
                    Part(root, "Gun", PrimitiveType.Cube,
                        new Vector3(0.4f, 0.8f, 0.35f), new Vector3(0.14f, 0.14f, 0.8f), new Color(0.4f, 0.9f, 1f), 0.95f);
                    Part(root, "GunL", PrimitiveType.Cube,
                        new Vector3(-0.4f, 0.8f, 0.35f), new Vector3(0.14f, 0.14f, 0.8f), new Color(0.4f, 0.9f, 1f), 0.95f);
                    Part(root, "Pack", PrimitiveType.Capsule,
                        new Vector3(0f, 1f, -0.3f), new Vector3(0.5f, 0.35f, 0.3f), new Color(0.3f, 0.7f, 1f), 0.9f);
                    break;
            }
        }

        static GameObject BuildBoss(Transform parent, int variant)
        {
            var root = new GameObject("Boss_Blond");
            root.transform.SetParent(parent, false);
            root.transform.localScale = Vector3.one * 1.35f;

            Color jacket = variant % 2 == 0 ? new Color(0.9f, 0.15f, 0.2f) : new Color(0.95f, 0.35f, 0.1f);
            Color skin = new Color(1f, 0.84f, 0.72f);
            Color hair = new Color(1f, 0.85f, 0.35f);

            Part(root.transform, "Shadow", PrimitiveType.Cylinder,
                new Vector3(0f, 0.01f, 0f), new Vector3(1.2f, 0.015f, 0.9f),
                new Color(0.1f, 0.1f, 0.14f), 0.05f).transform.localRotation = Quaternion.identity;

            Part(root.transform, "LegL", PrimitiveType.Capsule, new Vector3(-0.22f, 0.35f, 0f), new Vector3(0.32f, 0.35f, 0.32f), new Color(0.2f, 0.18f, 0.2f));
            Part(root.transform, "LegR", PrimitiveType.Capsule, new Vector3(0.22f, 0.35f, 0f), new Vector3(0.32f, 0.35f, 0.32f), new Color(0.2f, 0.18f, 0.2f));

            // Muscular torso / open jacket vibe
            Part(root.transform, "Torso", PrimitiveType.Capsule,
                new Vector3(0f, 1f, 0f), new Vector3(1.05f, 0.55f, 0.6f), skin, 0.55f);
            Part(root.transform, "JacketL", PrimitiveType.Cube,
                new Vector3(-0.45f, 1.05f, 0f), new Vector3(0.35f, 0.7f, 0.45f), jacket, 0.65f);
            Part(root.transform, "JacketR", PrimitiveType.Cube,
                new Vector3(0.45f, 1.05f, 0f), new Vector3(0.35f, 0.7f, 0.45f), jacket, 0.65f);

            Part(root.transform, "ArmL", PrimitiveType.Capsule, new Vector3(-0.7f, 1f, 0f), new Vector3(0.28f, 0.4f, 0.28f), skin);
            Part(root.transform, "ArmR", PrimitiveType.Capsule, new Vector3(0.7f, 1f, 0f), new Vector3(0.28f, 0.4f, 0.28f), skin);

            Part(root.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.65f, 0.05f), new Vector3(0.55f, 0.55f, 0.55f), skin);
            // Blonde pompadour
            Part(root.transform, "Hair", PrimitiveType.Sphere, new Vector3(0f, 1.9f, -0.05f), new Vector3(0.6f, 0.4f, 0.55f), hair, 0.7f);
            Part(root.transform, "Mohawk", PrimitiveType.Cube, new Vector3(0f, 2.15f, 0f), new Vector3(0.16f, 0.4f, 0.35f), hair, 0.7f);

            Part(root.transform, "Visor", PrimitiveType.Cube,
                new Vector3(0f, 1.65f, 0.26f), new Vector3(0.35f, 0.1f, 0.06f), new Color(0.1f, 0.1f, 0.12f));

            Part(root.transform, "Club", PrimitiveType.Cube,
                new Vector3(0.85f, 0.95f, 0.4f), new Vector3(0.25f, 0.25f, 1.15f), VisualStyle.Metal);

            return root;
        }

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
            if (col != null) Object.DestroyImmediate(col);
            VisualStyle.Paint(go, color, gloss, color.r > 0.85f && color.g > 0.7f);
            return go;
        }

        public static void ApplyColor(GameObject go, Color color) => VisualStyle.Paint(go, color, 0.65f, true);

        public static GameObject CreateTank(Transform parent)
        {
            var root = new GameObject("EnemyTank");
            root.transform.SetParent(parent, false);

            Part(root.transform, "Body", PrimitiveType.Cube,
                new Vector3(0f, 0.7f, 0f), new Vector3(1.8f, 0.7f, 2.4f), new Color(0.72f, 0.62f, 0.4f), 0.4f);
            Part(root.transform, "Turret", PrimitiveType.Cylinder,
                new Vector3(0f, 1.25f, 0f), new Vector3(1.1f, 0.35f, 1.1f), new Color(0.65f, 0.55f, 0.35f), 0.45f);
            Part(root.transform, "Barrel", PrimitiveType.Cylinder,
                new Vector3(0f, 1.25f, 1.3f), new Vector3(0.22f, 0.9f, 0.22f), VisualStyle.Metal, 0.7f);
            Part(root.transform, "WheelL", PrimitiveType.Cylinder,
                new Vector3(-0.95f, 0.35f, 0.5f), new Vector3(0.7f, 0.2f, 0.7f), new Color(0.12f, 0.12f, 0.14f));
            Part(root.transform, "WheelR", PrimitiveType.Cylinder,
                new Vector3(0.95f, 0.35f, 0.5f), new Vector3(0.7f, 0.2f, 0.7f), new Color(0.12f, 0.12f, 0.14f));
            Part(root.transform, "WheelL2", PrimitiveType.Cylinder,
                new Vector3(-0.95f, 0.35f, -0.6f), new Vector3(0.7f, 0.2f, 0.7f), new Color(0.12f, 0.12f, 0.14f));
            Part(root.transform, "WheelR2", PrimitiveType.Cylinder,
                new Vector3(0.95f, 0.35f, -0.6f), new Vector3(0.7f, 0.2f, 0.7f), new Color(0.12f, 0.12f, 0.14f));
            return root;
        }
    }
}
