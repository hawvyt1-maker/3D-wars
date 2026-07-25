using UnityEngine;

namespace LastWarRunner
{
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] CrowdController crowd;
        [SerializeField] GameObject projectilePrefab;
        [SerializeField] float fireInterval = 0.18f;
        [SerializeField] float muzzleHeight = 0.8f;
        [SerializeField] float range = 25f;

        float _nextFire;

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
            int burst = Mathf.Clamp(crowd.Count, 1, 12);
            float spread = 0.25f;

            for (int i = 0; i < burst; i++)
            {
                Vector3 pos = transform.position + new Vector3((i - (burst - 1) * 0.5f) * spread, muzzleHeight, 1.2f);
                GameObject bullet;

                if (projectilePrefab != null)
                {
                    bullet = Instantiate(projectilePrefab, pos, Quaternion.identity);
                }
                else
                {
                    bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bullet.transform.position = pos;
                    bullet.transform.localScale = Vector3.one * 0.18f;
                    var col = bullet.GetComponent<Collider>();
                    col.isTrigger = true;
                    var rb = bullet.AddComponent<Rigidbody>();
                    rb.isKinematic = true;
                    rb.useGravity = false;
                    bullet.AddComponent<Projectile>();

                    var renderer = bullet.GetComponent<Renderer>();
                    renderer.sharedMaterial = new Material(Shader.Find("Standard"));
                    renderer.sharedMaterial.color = new Color(1f, 0.9f, 0.2f);
                    renderer.sharedMaterial.EnableKeyword("_EMISSION");
                    renderer.sharedMaterial.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.1f) * 2f);
                }
            }
        }

        public void Configure(CrowdController crowdController, GameObject prefab)
        {
            crowd = crowdController;
            projectilePrefab = prefab;
        }
    }
}
