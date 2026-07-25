using UnityEngine;

namespace LastWarRunner
{
    public class EnemyUnit : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 3.2f;
        [SerializeField] float contactZ = 3.5f;

        Damageable _hp;
        Transform _player;
        bool _dead;
        bool _isBoss;

        public void Configure(int hp, float speed, Transform player, bool isBoss)
        {
            moveSpeed = speed;
            _player = player;
            _isBoss = isBoss;
            contactZ = isBoss ? 4.2f : 3.5f;

            _hp = GetComponent<Damageable>() ?? gameObject.AddComponent<Damageable>();
            var label = GetComponentInChildren<TextMesh>();
            _hp.Configure(hp, label, true);
            _hp.Died += OnDied;

            gameObject.AddComponent<SpawnPopIn>();
        }

        void Update()
        {
            if (_dead || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;
            if (_hp != null && !_hp.IsAlive)
                return;

            Vector3 pos = transform.position;
            if (_player != null)
            {
                float targetX = Mathf.Lerp(pos.x, _player.position.x, Time.deltaTime * 0.55f);
                pos.x = Mathf.MoveTowards(pos.x, targetX, moveSpeed * 0.3f * Time.deltaTime);
            }

            pos.z -= moveSpeed * Time.deltaTime;
            transform.position = pos;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Vector3.back), Time.deltaTime * 8f);

            if (pos.z <= contactZ)
                ReachPlayer();
        }

        void ReachPlayer()
        {
            if (_dead) return;

            var crowd = Object.FindAnyObjectByType<CrowdController>();
            int power = _hp != null ? _hp.CurrentHp : 5;
            crowd?.TakeDamage(Mathf.Max(1, power / (_isBoss ? 2 : 3)));
            GameJuice.Instance?.Shake(_isBoss ? 1.4f : 0.8f);

            _dead = true;
            WaveDirector.Instance?.NotifyEnemyRemoved(this);
            Destroy(gameObject);
        }

        void OnDied()
        {
            if (_dead) return;
            _dead = true;
            WaveDirector.Instance?.NotifyEnemyRemoved(this);
            Destroy(gameObject, 0.02f);
        }
    }
}
