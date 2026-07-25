using UnityEngine;

namespace LastWarRunner
{
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] CrowdController crowd;
        [SerializeField] float fireInterval = 0.14f;
        [SerializeField] float muzzleHeight = 1.15f;
        [SerializeField] float range = 50f;
        [SerializeField] int damage = 1;

        float _nextFire;

        public void ApplyUpgrades()
        {
            float interval = PlayerProgress.FireInterval - RunBoost.FireRateBonus * 0.02f;
            interval *= WeaponLoadout.FireIntervalMult;
            fireInterval = Mathf.Max(0.045f, interval);

            damage = (PlayerProgress.BulletDamage + RunBoost.DamageBonus) * WeaponLoadout.DamageMult;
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
            if (crowd == null || crowd.Count <= 0) return;
            if (Time.time < _nextFire) return;
            if (!HasTargetInRange()) return;

            _nextFire = Time.time + fireInterval;
            Fire();
        }

        bool HasTargetInRange()
        {
            foreach (var e in Object.FindObjectsByType<EnemyUnit>())
            {
                if (e == null) continue;
                float dz = e.transform.position.z - transform.position.z;
                if (dz > 0f && dz < range) return true;
            }

            foreach (var g in Object.FindObjectsByType<BulletGate>())
            {
                if (g == null) continue;
                if (g.transform.position.z > transform.position.z) return true;
            }

            foreach (var c in Object.FindObjectsByType<RewardCrate>())
            {
                if (c == null) continue;
                if (c.transform.position.z > transform.position.z) return true;
            }

            return false;
        }

        void Fire()
        {
            int burst = Mathf.Clamp(
                Mathf.CeilToInt(crowd.Count * 0.55f) + WeaponLoadout.BurstBonus,
                2, 28);
            float spread = 0.16f;

            for (int i = 0; i < burst; i++)
            {
                Vector3 pos = transform.position + new Vector3(
                    (i - (burst - 1) * 0.5f) * spread, muzzleHeight, 1.05f);
                Projectile.Spawn(pos, damage, 38f, 0);
            }

            // Dual beam extra volley
            if (WeaponLoadout.CurrentTier >= 3)
            {
                Projectile.Spawn(transform.position + new Vector3(-0.6f, muzzleHeight, 1.2f), damage, 42f, 0);
                Projectile.Spawn(transform.position + new Vector3(0.6f, muzzleHeight, 1.2f), damage, 42f, 0);
            }
        }
    }
}
