using UnityEngine;

namespace LastWarRunner
{
    /// <summary>Ad-style HP block with floating upgrade reward above it.</summary>
    public class RewardCrate : MonoBehaviour
    {
        public enum Reward
        {
            WeaponUpgrade,
            TroopPack,
            GoldPile,
            DamageAura
        }

        [SerializeField] int hp = 80;
        [SerializeField] Reward reward = Reward.WeaponUpgrade;
        [SerializeField] TextMesh hpLabel;
        [SerializeField] Transform icon;

        bool _dead;
        Transform _player;

        public void Configure(int hitPoints, Reward r, TextMesh label, Transform iconRoot, Transform player)
        {
            hp = hitPoints;
            reward = r;
            hpLabel = label;
            icon = iconRoot;
            _player = player;
            UpdateLabel();
        }

        void Update()
        {
            if (_dead) return;
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                return;

            // Approach player
            Vector3 pos = transform.position;
            pos.z -= 4.2f * Time.deltaTime;
            transform.position = pos;
            if (icon != null)
                icon.Rotate(0f, 90f * Time.deltaTime, 0f);

            if (pos.z < 3.2f)
            {
                // Crash into player line
                Object.FindAnyObjectByType<CrowdController>()?.TakeDamage(Mathf.Max(2, hp / 10));
                GameJuice.Instance?.Shake(1f);
                Destroy(gameObject);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (_dead) return;
            var bullet = other.GetComponentInParent<Projectile>();
            if (bullet == null) return;

            hp -= bullet.Damage;
            UpdateLabel();
            GameJuice.SpawnHitSparks(transform.position + Vector3.up);
            Destroy(bullet.gameObject);

            if (hp <= 0)
                BreakOpen();
        }

        void BreakOpen()
        {
            if (_dead) return;
            _dead = true;
            GameJuice.SpawnDeathPop(transform.position + Vector3.up, VisualStyle.Gold);
            GameJuice.Instance?.Shake(0.9f);

            var crowd = Object.FindAnyObjectByType<CrowdController>();
            switch (reward)
            {
                case Reward.WeaponUpgrade:
                    WeaponLoadout.AddRunTier(1);
                    Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();
                    crowd?.RefreshModels();
                    break;
                case Reward.TroopPack:
                    crowd?.ApplyAdd(Random.Range(4, 10));
                    break;
                case Reward.GoldPile:
                    PlayerProgress.Money += 40 + PlayerProgress.Stage * 15;
                    GameManager.Instance?.NotifyMoneyChanged();
                    break;
                case Reward.DamageAura:
                    RunBoost.DamageBonus += 2;
                    Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();
                    break;
            }

            Destroy(gameObject);
        }

        void UpdateLabel()
        {
            if (hpLabel != null)
                hpLabel.text = Mathf.Max(0, hp).ToString();
        }
    }
}
