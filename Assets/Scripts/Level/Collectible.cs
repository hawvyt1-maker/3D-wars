using UnityEngine;

namespace LastWarRunner
{
    public enum CollectibleType
    {
        Coin,
        Troop,
        DamageBoost,
        FireRateBoost,
        MagnetGold
    }

    public class Collectible : MonoBehaviour
    {
        [SerializeField] CollectibleType type = CollectibleType.Coin;
        [SerializeField] int amount = 10;
        [SerializeField] float moveSpeed = 7f;
        [SerializeField] float magnetRange = 3.5f;

        Transform _player;
        bool _taken;
        float _spin;

        public void Configure(CollectibleType t, int value, Transform player)
        {
            type = t;
            amount = value;
            _player = player;
        }

        void Update()
        {
            if (_taken || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;

            _spin += Time.deltaTime * 180f;
            transform.rotation = Quaternion.Euler(20f, _spin, 0f);
            transform.position += Vector3.up * Mathf.Sin(Time.time * 5f + amount) * 0.003f;

            // March toward player lane
            Vector3 pos = transform.position;
            pos.z -= moveSpeed * Time.deltaTime;
            transform.position = pos;

            if (_player != null)
            {
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist < magnetRange)
                {
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        _player.position + Vector3.up * 0.8f,
                        18f * Time.deltaTime);
                }
            }

            if (pos.z < 1.2f && (_player == null || Vector3.Distance(transform.position, _player.position) > 2.5f))
                Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            if (_taken)
                return;

            var crowd = other.GetComponentInParent<CrowdController>();
            if (crowd == null)
                return;

            _taken = true;
            Apply(crowd);
            GameJuice.SpawnHitSparks(transform.position);
            Destroy(gameObject);
        }

        void Apply(CrowdController crowd)
        {
            switch (type)
            {
                case CollectibleType.Coin:
                case CollectibleType.MagnetGold:
                    PlayerProgress.Money += amount;
                    GameManager.Instance?.NotifyMoneyChanged();
                    break;
                case CollectibleType.Troop:
                    crowd.ApplyAdd(amount);
                    break;
                case CollectibleType.DamageBoost:
                    RunBoost.DamageBonus += amount;
                    Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();
                    break;
                case CollectibleType.FireRateBoost:
                    RunBoost.FireRateBonus += amount;
                    Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();
                    break;
            }
        }
    }

    /// <summary>Temporary in-run boosts (reset each stage start).</summary>
    public static class RunBoost
    {
        public static int DamageBonus;
        public static int FireRateBonus;

        public static void Reset()
        {
            DamageBonus = 0;
            FireRateBonus = 0;
        }
    }
}
