using UnityEngine;

namespace LastWarRunner
{
    public class Damageable : MonoBehaviour
    {
        [SerializeField] int maxHp = 20;
        [SerializeField] TextMesh hpLabel;

        int _hp;

        public int CurrentHp => _hp;
        public bool IsAlive => _hp > 0;
        public System.Action Died;

        void Start()
        {
            if (_hp <= 0)
                _hp = maxHp;
            UpdateLabel();
        }

        public void Configure(int hp, TextMesh label, bool enemyCrowd = false)
        {
            maxHp = hp;
            _hp = hp;
            hpLabel = label;
            UpdateLabel();
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive)
                return;

            _hp -= amount;
            UpdateLabel();

            var anim = GetComponentInChildren<CartoonAnim>();
            if (anim != null)
                anim.PlayHitReact();

            if (_hp > 0)
                return;

            _hp = 0;
            Died?.Invoke();
        }

        void UpdateLabel()
        {
            if (hpLabel != null)
                hpLabel.text = Mathf.Max(0, _hp).ToString();
        }
    }
}
