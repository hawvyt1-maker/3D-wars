using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 36f;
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
            // Stretch look like energy streak
            float stretch = 1f + Mathf.Min(_generation, 4) * 0.05f;
            transform.localScale = new Vector3(
                transform.localScale.x,
                transform.localScale.y,
                Mathf.Max(transform.localScale.z, WeaponLoadout.BulletScale * 1.8f * stretch));

            if (Time.time - _spawnTime >= lifeTime)
                Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<BulletGate>() != null) return;
            if (other.GetComponentInParent<Collectible>() != null) return;
            if (other.GetComponentInParent<RewardCrate>() != null) return; // crate handles hit
            if (other.GetComponentInParent<CrowdController>() != null) return;

            var damageable = other.GetComponentInParent<Damageable>();
            if (damageable == null || !damageable.IsAlive) return;

            damageable.TakeDamage(damage);
            Destroy(gameObject);
        }

        public static Projectile Spawn(Vector3 pos, int damage, float speed = 36f, int generation = 0)
        {
            if (generation > 7) return null;

            var bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bullet.name = "Bolt";
            bullet.transform.position = pos;
            float s = WeaponLoadout.BulletScale * Mathf.Lerp(1f, 0.75f, generation / 7f);
            bullet.transform.localScale = new Vector3(s, s, s * 2.2f);

            var col = bullet.GetComponent<Collider>();
            col.isTrigger = true;

            var rb = bullet.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            VisualStyle.Paint(bullet, WeaponLoadout.BulletColor, 0.9f, true);
            var p = bullet.AddComponent<Projectile>();
            p.Configure(damage, speed, generation);
            bullet.AddComponent<BulletSpin>();
            return p;
        }
    }
}
