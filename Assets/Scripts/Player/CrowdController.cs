using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    public class CrowdController : MonoBehaviour
    {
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
            var go = CharacterFactory.CreatePlayerSoldier(unitRoot);
            go.name = $"Unit_{_units.Count}";
            _units.Add(go.transform);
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
                float z = -row * spacing * 0.85f;
                _units[i].localPosition = new Vector3(x, 0f, z);
                _units[i].localRotation = Quaternion.identity;
                var anim = _units[i].GetComponent<CartoonAnim>();
                if (anim != null)
                    anim.CapturePose();
            }
        }

        void UpdateLabel()
        {
            if (countLabel != null)
                countLabel.text = Count.ToString();
        }

        public void SetCountLabel(TextMesh label) => countLabel = label;

        /// <summary>Rebuild unit meshes after weapon tier changes.</summary>
        public void RefreshModels()
        {
            int n = Count;
            while (_units.Count > 0)
                RemoveUnit();
            SetCount(n);
        }
    }
}
