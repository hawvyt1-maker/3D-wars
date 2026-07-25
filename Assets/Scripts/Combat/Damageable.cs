using UnityEngine;

namespace LastWarRunner
{
    public class Damageable : MonoBehaviour
    {
        [SerializeField] int maxHp = 20;
        [SerializeField] TextMesh hpLabel;
        [SerializeField] bool isEnemyCrowd;

        int _hp;

        public bool IsAlive => _hp > 0;

        void Start()
        {
            _hp = maxHp;
            UpdateLabel();
        }

        public void Configure(int hp, TextMesh label, bool enemyCrowd = false)
        {
            maxHp = hp;
            _hp = hp;
            hpLabel = label;
            isEnemyCrowd = enemyCrowd;
            UpdateLabel();
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive)
                return;

            _hp -= amount;
            UpdateLabel();

            if (_hp > 0)
                return;

            _hp = 0;
            gameObject.SetActive(false);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!isEnemyCrowd || !IsAlive)
                return;

            var crowd = other.GetComponentInParent<CrowdController>();
            if (crowd == null)
                return;

            int playerPower = crowd.Count;
            int enemyPower = _hp;

            if (playerPower >= enemyPower)
            {
                crowd.TakeDamage(Mathf.Max(1, enemyPower / 4));
                TakeDamage(enemyPower);
            }
            else
            {
                crowd.TakeDamage(enemyPower);
                TakeDamage(playerPower);
            }
        }

        void UpdateLabel()
        {
            if (hpLabel != null)
                hpLabel.text = Mathf.Max(0, _hp).ToString();
        }
    }
}
