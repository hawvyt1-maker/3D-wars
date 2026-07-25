using UnityEngine;

namespace LastWarRunner
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 30f;
        [SerializeField] float lifeTime = 2.5f;
        [SerializeField] int damage = 1;

        float _spawnTime;

        public void SetDamage(int value) => damage = Mathf.Max(1, value);

        void OnEnable() => _spawnTime = Time.time;

        void Update()
        {
            transform.position += Vector3.forward * speed * Time.deltaTime;
            if (Time.time - _spawnTime >= lifeTime)
                Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            var damageable = other.GetComponentInParent<Damageable>();
            if (damageable == null || !damageable.IsAlive)
                return;

            damageable.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
