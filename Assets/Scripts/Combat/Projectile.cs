using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 32f;
        [SerializeField] float lifeTime = 2.8f;
        [SerializeField] int damage = 1;

        float _spawnTime;
        int _generation;
        readonly HashSet<int> _usedGates = new HashSet<int>();

        public int Damage => damage;
        public float Speed => speed;
        public int Generation => _generation;

        public void SetDamage(int value) => damage = Mathf.Max(1, value);

        public void Configure(int dmg, float spd, int generation)
        {
            damage = Mathf.Max(1, dmg);
            speed = spd;
            _generation = generation;
            _spawnTime = Time.time;
        }

        public bool AlreadyUsedGate(int gateId) => _usedGates.Contains(gateId);

        public void MarkGate(int gateId) => _usedGates.Add(gateId);

        void OnEnable() => _spawnTime = Time.time;

        void Update()
        {
            transform.position += Vector3.forward * speed * Time.deltaTime;
            if (Time.time - _spawnTime >= lifeTime)
                Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            // Bullet math gates handle themselves; ignore here.
            if (other.GetComponentInParent<BulletGate>() != null)
                return;

            // Collectibles ignore bullets
            if (other.GetComponentInParent<Collectible>() != null)
                return;

            var damageable = other.GetComponentInParent<Damageable>();
            if (damageable == null || !damageable.IsAlive)
                return;

            // Don't hit player crowd
            if (other.GetComponentInParent<CrowdController>() != null)
                return;

            damageable.TakeDamage(damage);
            Destroy(gameObject);
        }

        public static Projectile Spawn(Vector3 pos, int damage, float speed = 32f, int generation = 0)
        {
            // Cap crazy bullet hell
            if (generation > 6)
                return null;

            var bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bullet.name = "Bolt";
            bullet.transform.position = pos;
            bullet.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, 0.14f, generation / 6f);

            var col = bullet.GetComponent<Collider>();
            col.isTrigger = true;

            var rb = bullet.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            VisualStyle.Paint(bullet, VisualStyle.Gold, 0.85f, true);
            var p = bullet.AddComponent<Projectile>();
            p.Configure(damage, speed, generation);
            bullet.AddComponent<BulletSpin>();
            return p;
        }
    }
}
