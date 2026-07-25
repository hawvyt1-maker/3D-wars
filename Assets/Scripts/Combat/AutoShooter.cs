using UnityEngine;

namespace LastWarRunner
{
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] CrowdController crowd;
        [SerializeField] float fireInterval = 0.18f;
        [SerializeField] float muzzleHeight = 1.15f;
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
            foreach (var e in Object.FindObjectsByType<EnemyUnit>())
            {
                if (e == null) continue;
                float dz = e.transform.position.z - transform.position.z;
                if (dz > 0f && dz < range)
                    return true;
            }

            return false;
        }

        void Fire()
        {
            int burst = Mathf.Clamp(Mathf.CeilToInt(crowd.Count * 0.4f), 1, 14);
            float spread = 0.18f;

            for (int i = 0; i < burst; i++)
            {
                Vector3 pos = transform.position + new Vector3(
                    (i - (burst - 1) * 0.5f) * spread, muzzleHeight, 1.05f);

                var bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bullet.name = "Bolt";
                bullet.transform.position = pos;
                bullet.transform.localScale = Vector3.one * 0.2f;

                var col = bullet.GetComponent<Collider>();
                col.isTrigger = true;

                var rb = bullet.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;

                VisualStyle.Paint(bullet, VisualStyle.Gold, 0.85f, true);
                bullet.AddComponent<Projectile>().SetDamage(damage);
                bullet.AddComponent<BulletSpin>();
            }
        }
    }
}
