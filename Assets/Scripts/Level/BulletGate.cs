using UnityEngine;

namespace LastWarRunner
{
    public enum BulletGateOp
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    /// <summary>Ad-style gates: bullets that pass through get + / - / x / ÷</summary>
    public class BulletGate : MonoBehaviour
    {
        static int _nextId = 1;

        [SerializeField] BulletGateOp operation = BulletGateOp.Add;
        [SerializeField] int value = 2;
        [SerializeField] TextMesh label;

        int _gateId;

        public void Configure(BulletGateOp op, int gateValue, TextMesh text)
        {
            operation = op;
            value = Mathf.Max(1, Mathf.Abs(gateValue));
            label = text;
            if (_gateId == 0)
                _gateId = _nextId++;
            ApplyVisuals();
        }

        void Awake()
        {
            if (_gateId == 0)
                _gateId = _nextId++;
        }

        void Start() => ApplyVisuals();

        void ApplyVisuals()
        {
            if (label != null)
            {
                switch (operation)
                {
                    case BulletGateOp.Multiply: label.text = "x" + value; break;
                    case BulletGateOp.Divide: label.text = "/" + value; break;
                    case BulletGateOp.Subtract: label.text = "-" + value; break;
                    default: label.text = "+" + value; break;
                }

                label.fontStyle = FontStyle.Bold;
                label.color = Color.white;
            }

            Color c;
            switch (operation)
            {
                case BulletGateOp.Multiply: c = new Color(0.15f, 0.95f, 0.45f); break;
                case BulletGateOp.Divide: c = new Color(1f, 0.55f, 0.12f); break;
                case BulletGateOp.Subtract: c = new Color(1f, 0.22f, 0.28f); break;
                default: c = new Color(0.2f, 0.55f, 1f); break;
            }

            VisualStyle.Paint(gameObject, c, 0.6f, true);
        }

        void OnTriggerEnter(Collider other)
        {
            var bullet = other.GetComponentInParent<Projectile>();
            if (bullet == null || bullet.AlreadyUsedGate(_gateId))
                return;

            bullet.MarkGate(_gateId);
            ApplyToBullet(bullet);
        }

        void ApplyToBullet(Projectile bullet)
        {
            Vector3 origin = bullet.transform.position;
            const float ahead = 1.0f;
            int dmg = bullet.Damage;
            float spd = bullet.Speed;
            int gen = bullet.Generation + 1;

            switch (operation)
            {
                case BulletGateOp.Add:
                    for (int i = 0; i < value; i++)
                    {
                        float xOff = (i - (value - 1) * 0.5f) * 0.24f;
                        var clone = Projectile.Spawn(origin + new Vector3(xOff, 0f, ahead), dmg, spd, gen);
                        clone?.MarkGate(_gateId);
                    }
                    bullet.transform.position = origin + Vector3.forward * ahead;
                    break;

                case BulletGateOp.Multiply:
                {
                    int total = Mathf.Clamp(value, 2, 8);
                    for (int i = 0; i < total - 1; i++)
                    {
                        float xOff = (i - (total - 2) * 0.5f) * 0.28f;
                        var clone = Projectile.Spawn(origin + new Vector3(xOff, 0f, ahead), dmg, spd, gen);
                        clone?.MarkGate(_gateId);
                    }
                    bullet.transform.position = origin + Vector3.forward * ahead;
                    break;
                }

                case BulletGateOp.Subtract:
                    Destroy(bullet.gameObject);
                    GameJuice.SpawnHitSparks(origin);
                    break;

                case BulletGateOp.Divide:
                    // Keep ~1/value of bullets
                    if (Random.Range(0, value) != 0)
                    {
                        Destroy(bullet.gameObject);
                        GameJuice.SpawnHitSparks(origin);
                    }
                    else
                    {
                        bullet.transform.position = origin + Vector3.forward * ahead;
                    }
                    break;
            }
        }
    }
}
