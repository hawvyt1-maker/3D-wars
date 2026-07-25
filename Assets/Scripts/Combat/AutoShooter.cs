using UnityEngine;

namespace LastWarRunner
{
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] CrowdController crowd;
        [SerializeField] GameObject projectilePrefab;
        [SerializeField] float fireInterval = 0.18f;
        [SerializeField] float muzzleHeight = 0.8f;
        [SerializeField] float range = 28f;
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
            projectilePrefab = prefab;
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
            var hits = Physics.OverlapSphere(transform.position + Vector3.forward * (range * 0.5f), range * 0.5f);
            for (int i = 0; i < hits.Length; i++)
            {
                var d = hits[i].GetComponentInParent<Damageable>();
                if (d != null && d.IsAlive && hits[i].transform.position.z > transform.position.z)
                    return true;
            }

            return false;
        }

        void Fire()
        {
            int burst = Mathf.Clamp(Mathf.CeilToInt(crowd.Count * 0.5f), 1, 16);
            float spread = 0.22f;

            for (int i = 0; i < burst; i++)
            {
                Vector3 pos = transform.position + new Vector3((i - (burst - 1) * 0.5f) * spread, muzzleHeight, 1.2f);
                Projectile projectile;

                if (projectilePrefab != null)
                {
                    var bullet = Instantiate(projectilePrefab, pos, Quaternion.identity);
                    projectile = bullet.GetComponent<Projectile>();
                    if (projectile == null)
                        projectile = bullet.AddComponent<Projectile>();
                }
                else
                {
                    var bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bullet.transform.position = pos;
                    bullet.transform.localScale = Vector3.one * 0.18f;
                    var col = bullet.GetComponent<Collider>();
                    col.isTrigger = true;
                    var rb = bullet.AddComponent<Rigidbody>();
                    rb.isKinematic = true;
                    rb.useGravity = false;
                    projectile = bullet.AddComponent<Projectile>();

                    var renderer = bullet.GetComponent<Renderer>();
                    var shader = Shader.Find("Standard") ?? Shader.Find("Diffuse");
                    renderer.sharedMaterial = new Material(shader) { color = new Color(1f, 0.9f, 0.2f) };
                }

                projectile.SetDamage(damage);
            }
        }
    }
}
