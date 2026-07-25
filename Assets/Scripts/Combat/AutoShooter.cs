using UnityEngine;

namespace LastWarRunner
{
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] CrowdController crowd;
        [SerializeField] float fireInterval = 0.18f;
        [SerializeField] float muzzleHeight = 1.2f;
        [SerializeField] float range = 45f;
        [SerializeField] int damage = 1;

        float _nextFire;

        public void ApplyUpgrades()
        {
            fireInterval = PlayerProgress.FireInterval;
            damage = PlayerProgress.BulletDamage;
        }

        public void Configure(CrowdController crowdController, GameObject prefab)
        {
            crowd = crowdController;
            ApplyUpgrades();
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            if (crowd == null || crowd.Count <= 0)
                return;

            if (Time.time < _nextFire)
                return;

            if (!HasTargetInRange())
                return;

            _nextFire = Time.time + fireInterval;
            Fire();
        }

        bool HasTargetInRange()
        {
            var enemies = Object.FindObjectsByType<EnemyUnit>(FindObjectsSortMode.None);
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] == null) continue;
                float dz = enemies[i].transform.position.z - transform.position.z;
                if (dz > 0f && dz < range)
                    return true;
            }

            return false;
        }

        void Fire()
        {
            int burst = Mathf.Clamp(Mathf.CeilToInt(crowd.Count * 0.45f), 1, 18);
            float spread = 0.2f;

            for (int i = 0; i < burst; i++)
            {
                Vector3 pos = transform.position + new Vector3((i - (burst - 1) * 0.5f) * spread, muzzleHeight, 1.1f);

                // Cute star-bullet (flattened cube cross)
                var bullet = new GameObject("CartoonBullet");
                bullet.transform.position = pos;

                var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                core.transform.SetParent(bullet.transform, false);
                core.transform.localScale = Vector3.one * 0.22f;
                Object.DestroyImmediate(core.GetComponent<Collider>());
                CharacterFactory.ApplyColor(core, new Color(1f, 0.95f, 0.35f));

                var wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wing.transform.SetParent(bullet.transform, false);
                wing.transform.localScale = new Vector3(0.35f, 0.08f, 0.08f);
                Object.DestroyImmediate(wing.GetComponent<Collider>());
                CharacterFactory.ApplyColor(wing, new Color(1f, 0.7f, 0.25f));

                var col = bullet.AddComponent<SphereCollider>();
                col.isTrigger = true;
                col.radius = 0.15f;

                var rb = bullet.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;

                var projectile = bullet.AddComponent<Projectile>();
                projectile.SetDamage(damage);

                bullet.AddComponent<BulletSpin>();
            }
        }
    }
}
