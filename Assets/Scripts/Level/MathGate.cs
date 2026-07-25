using UnityEngine;

namespace LastWarRunner
{
    public enum GateOp
    {
        Add,
        Multiply
    }

    /// <summary>Legacy troop gate (crowd walk-through). Prefer BulletGate for ads.</summary>
    public class MathGate : MonoBehaviour
    {
        [SerializeField] GateOp operation = GateOp.Add;
        [SerializeField] int value = 5;
        [SerializeField] TextMesh label;

        bool _used;

        public void Configure(GateOp op, int gateValue, TextMesh text)
        {
            operation = op;
            value = gateValue;
            label = text;
            if (label != null)
                label.text = operation == GateOp.Multiply ? "x" + value : (value >= 0 ? "+" : "") + value;
        }

        void OnTriggerEnter(Collider other)
        {
            if (_used) return;

            // If a bullet hits old troop gate, ignore — use BulletGate instead
            if (other.GetComponentInParent<Projectile>() != null)
                return;

            var crowd = other.GetComponentInParent<CrowdController>();
            if (crowd == null) return;

            _used = true;
            if (operation == GateOp.Multiply)
                crowd.ApplyMultiply(Mathf.Max(1, value));
            else
                crowd.ApplyAdd(value);

            Destroy(gameObject);
        }
    }
}
