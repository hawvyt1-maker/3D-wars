using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    public class CrowdController : MonoBehaviour
    {
        [SerializeField] GameObject unitPrefab;
        [SerializeField] int startingCount = 5;
        [SerializeField] int maxUnits = 100;
        [SerializeField] float spacing = 0.55f;
        [SerializeField] Transform unitRoot;
        [SerializeField] TextMesh countLabel;

        readonly List<Transform> _units = new List<Transform>();

        public int Count => _units.Count;

        void Start()
        {
            if (unitRoot == null)
                unitRoot = transform;

            if (Count == 0)
                SetCount(startingCount);
        }

        public void ApplyUpgrades()
        {
            startingCount = PlayerProgress.StartUnitCount;
            SetCount(startingCount);
        }

        public void ApplyAdd(int amount) => SetCount(Count + amount);

        public void ApplyMultiply(int multiplier) => SetCount(Count * Mathf.Max(1, multiplier));

        public void TakeDamage(int amount)
        {
            SetCount(Count - amount);
            if (Count <= 0)
                GameManager.Instance?.LoseLevel();
        }

        public void SetCount(int desired)
        {
            if (unitRoot == null)
                unitRoot = transform;

            desired = Mathf.Clamp(desired, 0, maxUnits);

            while (_units.Count < desired)
                SpawnUnit();

            while (_units.Count > desired)
                RemoveUnit();

            ArrangeUnits();
            UpdateLabel();
        }

        void SpawnUnit()
        {
            GameObject go = unitPrefab != null
                ? Instantiate(unitPrefab, unitRoot)
                : CreateFallbackUnit();

            go.name = $"Unit_{_units.Count}";
            _units.Add(go.transform);
        }

        GameObject CreateFallbackUnit()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.transform.SetParent(unitRoot, false);
            go.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);

            var col = go.GetComponent<Collider>();
            if (col != null)
                Destroy(col);

            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                var shader = Shader.Find("Standard") ?? Shader.Find("Diffuse");
                renderer.sharedMaterial = new Material(shader) { color = new Color(0.25f, 0.45f, 1f) };
            }

            return go;
        }

        void RemoveUnit()
        {
            int last = _units.Count - 1;
            if (last < 0)
                return;

            Transform unit = _units[last];
            _units.RemoveAt(last);
            if (unit != null)
                Destroy(unit.gameObject);
        }

        void ArrangeUnits()
        {
            int n = _units.Count;
            if (n == 0)
                return;

            int columns = Mathf.CeilToInt(Mathf.Sqrt(n));
            for (int i = 0; i < n; i++)
            {
                int row = i / columns;
                int col = i % columns;
                float x = (col - (columns - 1) * 0.5f) * spacing;
                float z = -row * spacing;
                _units[i].localPosition = new Vector3(x, 0.35f, z);
                _units[i].localRotation = Quaternion.identity;
            }
        }

        void UpdateLabel()
        {
            if (countLabel != null)
                countLabel.text = Count.ToString();
        }

        public void SetCountLabel(TextMesh label) => countLabel = label;
    }
}
