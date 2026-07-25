using UnityEngine;

namespace LastWarRunner
{
    public class Damageable : MonoBehaviour
    {
        [SerializeField] int maxHp = 20;
        [SerializeField] TextMesh hpLabel;

        int _hp;
        Color _teamColor = VisualStyle.EnemyRed;

        public int CurrentHp => _hp;
        public bool IsAlive => _hp > 0;
        public System.Action Died;

        public void Configure(int hp, TextMesh label, bool enemyCrowd = false)
        {
            maxHp = hp;
            _hp = hp;
            hpLabel = label;
            _teamColor = enemyCrowd ? VisualStyle.EnemyRed : VisualStyle.PlayerBlue;
            UpdateLabel();
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive)
                return;

            _hp -= amount;
            UpdateLabel();

            GetComponentInChildren<CartoonAnim>()?.PlayHitReact();
            GameJuice.SpawnHitSparks(transform.position + Vector3.up);
            GameJuice.SpawnDamageText(transform.position, amount);

            if (_hp > 0)
                return;

            _hp = 0;
            GameJuice.SpawnDeathPop(transform.position + Vector3.up, _teamColor);
            Died?.Invoke();
        }

        void UpdateLabel()
        {
            if (hpLabel != null)
                hpLabel.text = Mathf.Max(0, _hp).ToString();
        }
    }
}
