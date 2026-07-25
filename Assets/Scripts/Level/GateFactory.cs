using UnityEngine;

namespace LastWarRunner
{
    public static class GateFactory
    {
        public static GameObject CreateBulletGate(Vector3 pos, BulletGateOp op, int value, float width = 2.3f)
        {
            var gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gate.name = $"BulletGate_{op}_{value}";
            gate.transform.position = pos;
            gate.transform.localScale = new Vector3(width, 2.1f, 0.35f);

            Object.DestroyImmediate(gate.GetComponent<Collider>());
            var box = gate.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = Vector3.one;

            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(gate.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0f, -0.7f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.13f;
            text.fontSize = 90;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            labelGo.AddComponent<Billboard>();

            var comp = gate.AddComponent<BulletGate>();
            comp.Configure(op, value, text);
            return gate;
        }

        public static GameObject CreateCollectible(Vector3 pos, CollectibleType type, int amount, Transform player)
        {
            PrimitiveType prim = type == CollectibleType.Coin || type == CollectibleType.MagnetGold
                ? PrimitiveType.Cylinder
                : PrimitiveType.Cube;

            var go = GameObject.CreatePrimitive(prim);
            go.name = $"Loot_{type}";
            go.transform.position = pos;

            switch (type)
            {
                case CollectibleType.Coin:
                    go.transform.localScale = new Vector3(0.55f, 0.08f, 0.55f);
                    VisualStyle.Paint(go, VisualStyle.Gold, 0.85f, true);
                    break;
                case CollectibleType.MagnetGold:
                    go.transform.localScale = new Vector3(0.7f, 0.1f, 0.7f);
                    VisualStyle.Paint(go, new Color(1f, 0.75f, 0.1f), 0.9f, true);
                    break;
                case CollectibleType.Troop:
                    go.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
                    VisualStyle.Paint(go, VisualStyle.PlayerBlue, 0.7f, true);
                    break;
                case CollectibleType.DamageBoost:
                    go.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    VisualStyle.Paint(go, VisualStyle.EnemyRed, 0.7f, true);
                    break;
                case CollectibleType.FireRateBoost:
                    go.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    VisualStyle.Paint(go, new Color(0.4f, 1f, 0.7f), 0.7f, true);
                    break;
            }

            Object.DestroyImmediate(go.GetComponent<Collider>());
            var col = go.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.7f;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            // Floating icon label
            var labelGo = new GameObject("Icon");
            labelGo.transform.SetParent(go.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.characterSize = 0.1f;
            text.fontSize = 70;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            switch (type)
            {
                case CollectibleType.Coin: text.text = $"+{amount}$"; break;
                case CollectibleType.MagnetGold: text.text = $"$$$"; break;
                case CollectibleType.Troop: text.text = $"+{amount}"; break;
                case CollectibleType.DamageBoost: text.text = "DMG"; break;
                case CollectibleType.FireRateBoost: text.text = "SPD"; break;
            }
            labelGo.AddComponent<Billboard>();

            var loot = go.AddComponent<Collectible>();
            loot.Configure(type, amount, player);
            return go;
        }

        public static GameObject CreateRewardCrate(Vector3 pos, int hp, RewardCrate.Reward reward, Transform player)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "RewardCrate";
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.6f, 1.4f, 1.6f);
            VisualStyle.Paint(go, new Color(0.55f, 0.38f, 0.22f), 0.35f);

            Object.DestroyImmediate(go.GetComponent<Collider>());
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var labelGo = new GameObject("Hp");
            labelGo.transform.SetParent(go.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0.1f, -0.55f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.16f;
            text.fontSize = 90;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            labelGo.AddComponent<Billboard>();

            // Floating reward icon
            var icon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            icon.name = "RewardIcon";
            icon.transform.SetParent(go.transform, false);
            icon.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            icon.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            Object.DestroyImmediate(icon.GetComponent<Collider>());
            Color iconColor = VisualStyle.Gold;
            if (reward == RewardCrate.Reward.WeaponUpgrade) iconColor = new Color(0.3f, 0.85f, 1f);
            if (reward == RewardCrate.Reward.TroopPack) iconColor = VisualStyle.PlayerBlue;
            if (reward == RewardCrate.Reward.DamageAura) iconColor = VisualStyle.EnemyRed;
            VisualStyle.Paint(icon, iconColor, 0.9f, true);

            var crate = go.AddComponent<RewardCrate>();
            crate.Configure(hp, reward, text, icon.transform, player);
            return go;
        }

        public static GameObject CreateTankEnemy(Vector3 pos, int hp, Transform player)
        {
            var go = new GameObject($"Tank_{hp}");
            go.transform.position = pos;
            CharacterFactory.CreateTank(go.transform);

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.8f, 0f);
            col.size = new Vector3(2f, 1.6f, 2.6f);

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(go.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.18f;
            text.fontSize = 90;
            text.anchor = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.text = hp.ToString();
            labelGo.AddComponent<Billboard>();

            go.AddComponent<Damageable>();
            var enemy = go.AddComponent<EnemyUnit>();
            enemy.Configure(hp, 1.6f, player, true);
            return go;
        }

        public static void SpawnGateRow(float z, Transform player)
        {
            // Two lanes like ads: choose ops
            var leftOp = RandomGateOp(true);
            var rightOp = RandomGateOp(false);
            int leftVal = RandomGateValue(leftOp);
            int rightVal = RandomGateValue(rightOp);

            var left = CreateBulletGate(new Vector3(-2.2f, 1.15f, z), leftOp, leftVal);
            var right = CreateBulletGate(new Vector3(2.2f, 1.15f, z), rightOp, rightVal);

            left.AddComponent<ApproachingPickup>().Configure(4f, 5.5f);
            right.AddComponent<ApproachingPickup>().Configure(4f, 5.5f);
        }

        static BulletGateOp RandomGateOp(bool preferGood)
        {
            float r = Random.value;
            if (preferGood)
            {
                if (r < 0.45f) return BulletGateOp.Add;
                if (r < 0.8f) return BulletGateOp.Multiply;
                if (r < 0.9f) return BulletGateOp.Divide;
                return BulletGateOp.Subtract;
            }

            if (r < 0.35f) return BulletGateOp.Multiply;
            if (r < 0.6f) return BulletGateOp.Add;
            if (r < 0.8f) return BulletGateOp.Subtract;
            return BulletGateOp.Divide;
        }

        static int RandomGateValue(BulletGateOp op)
        {
            switch (op)
            {
                case BulletGateOp.Multiply: return Random.Range(2, 5);
                case BulletGateOp.Divide: return Random.Range(2, 4);
                case BulletGateOp.Subtract: return Random.Range(1, 4);
                default: return Random.Range(2, 8);
            }
        }
    }
}
