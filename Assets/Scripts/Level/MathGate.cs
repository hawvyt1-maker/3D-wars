using UnityEngine;

namespace LastWarRunner
{
    public enum GateOp
    {
        Add,
        Multiply
    }

    public class MathGate : MonoBehaviour
    {
        [SerializeField] GateOp operation = GateOp.Add;
        [SerializeField] int value = 5;
        [SerializeField] TextMesh label;
        [SerializeField] Color addColor = new Color(0.2f, 0.55f, 1f, 0.55f);
        [SerializeField] Color multiplyColor = new Color(0.2f, 0.8f, 0.45f, 0.55f);
        [SerializeField] Color subtractColor = new Color(1f, 0.25f, 0.25f, 0.55f);

        bool _used;

        public void Configure(GateOp op, int gateValue, TextMesh text)
        {
            operation = op;
            value = gateValue;
            label = text;
            ApplyVisuals();
        }

        void Start()
        {
            ApplyVisuals();
        }

        void ApplyVisuals()
        {
            if (label != null)
            {
                if (operation == GateOp.Multiply)
                    label.text = "x" + value;
                else
                    label.text = (value >= 0 ? "+" : "") + value;
            }

            var renderer = GetComponent<Renderer>();
            if (renderer == null)
                return;

            Color c = operation == GateOp.Multiply
                ? multiplyColor
                : (value >= 0 ? addColor : subtractColor);

            if (renderer.sharedMaterial == null || renderer.sharedMaterial.shader == null)
                renderer.sharedMaterial = new Material(Shader.Find("Standard"));

            var mat = new Material(renderer.sharedMaterial);
            mat.color = c;
            renderer.material = mat;
        }

        void OnTriggerEnter(Collider other)
        {
            if (_used)
                return;

            var crowd = other.GetComponentInParent<CrowdController>();
            if (crowd == null)
                return;

            _used = true;

            if (operation == GateOp.Multiply)
                crowd.ApplyMultiply(value);
            else
                crowd.ApplyAdd(value);

            gameObject.SetActive(false);
        }
    }
}
