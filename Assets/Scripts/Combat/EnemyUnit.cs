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

        public void Configure(int hp, float speed, Transform player, bool isBoss)
        {
            moveSpeed = speed;
            _player = player;
            contactZ = isBoss ? 4.2f : 3.5f;

            _hp = GetComponent<Damageable>();
            if (_hp == null)
                _hp = gameObject.AddComponent<Damageable>();

            var label = GetComponentInChildren<TextMesh>();
            _hp.Configure(hp, label, true);
            _hp.Died += OnDied;
        }

        void Update()
        {
            if (_dead || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;

            if (_hp != null && !_hp.IsAlive)
                return;

            // Walk toward player (negative Z)
            Vector3 pos = transform.position;
            float targetX = _player != null ? Mathf.Lerp(pos.x, _player.position.x, Time.deltaTime * 0.6f) : pos.x;
            pos.x = Mathf.MoveTowards(pos.x, targetX, moveSpeed * 0.35f * Time.deltaTime);
            pos.z -= moveSpeed * Time.deltaTime;
            transform.position = pos;
            transform.rotation = Quaternion.LookRotation(Vector3.back, Vector3.up);

            if (pos.z <= contactZ)
                ReachPlayer();
        }

        void ReachPlayer()
        {
            if (_dead)
                return;

            var crowd = Object.FindFirstObjectByType<CrowdController>();
            int power = _hp != null ? _hp.CurrentHp : 5;
            int loss = Mathf.Max(1, power / 3);
            crowd?.TakeDamage(loss);

            _dead = true;
            WaveDirector.Instance?.NotifyEnemyRemoved(this);
            Destroy(gameObject);
        }

        void OnDied()
        {
            if (_dead)
                return;
            _dead = true;
            WaveDirector.Instance?.NotifyEnemyRemoved(this);
            Destroy(gameObject, 0.05f);
        }
    }
}
