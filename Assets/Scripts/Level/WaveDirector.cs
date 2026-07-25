using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LastWarRunner
{
    public class WaveDirector : MonoBehaviour
    {
        public static WaveDirector Instance { get; private set; }

        [SerializeField] Transform player;
        [SerializeField] float spawnZ = 42f;
        [SerializeField] float laneHalfWidth = 4f;
        [SerializeField] int wavesPerStage = 5;

        readonly List<EnemyUnit> _alive = new List<EnemyUnit>();

        public int Stage { get; private set; } = 1;
        public int Wave { get; private set; }
        public int EnemiesLeft => _alive.Count;
        public bool WaveActive { get; private set; }

        Coroutine _loop;

        void Awake()
        {
            Instance = this;
            Stage = PlayerProgress.Stage;
        }

        public void Configure(Transform playerTransform)
        {
            player = playerTransform;
        }

        public void StartStage()
        {
            StopAllCoroutines();
            _alive.Clear();
            Wave = 0;
            WaveActive = false;
            Stage = PlayerProgress.Stage;
            _loop = StartCoroutine(StageLoop());
        }

        public void StopStage()
        {
            if (_loop != null)
                StopCoroutine(_loop);
            WaveActive = false;

            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                if (_alive[i] != null)
                    Destroy(_alive[i].gameObject);
            }

            _alive.Clear();
        }

        IEnumerator StageLoop()
        {
            for (Wave = 1; Wave <= wavesPerStage; Wave++)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;

                GameManager.Instance.NotifyWaveChanged();
                yield return StartCoroutine(RunWave(Wave));

                // Brief breather + optional gate reward
                if (Wave < wavesPerStage)
                {
                    SpawnBonusGate();
                    yield return new WaitForSeconds(1.4f);
                }
            }

            // Stage clear
            int reward = 80 + Stage * 40;
            Stage++;
            PlayerProgress.Stage = Stage;
            GameManager.Instance?.WinStage(reward);
        }

        IEnumerator RunWave(int wave)
        {
            WaveActive = true;

            bool bossWave = wave % 3 == 0 || wave == wavesPerStage;
            int gruntCount = 6 + wave * 3 + Stage * 2;
            float spawnInterval = Mathf.Max(0.12f, 0.45f - wave * 0.03f);
            float speed = 2.6f + wave * 0.25f + Stage * 0.15f;

            if (bossWave)
            {
                SpawnBoss(wave);
                gruntCount = Mathf.Max(4, gruntCount / 2);
            }

            for (int i = 0; i < gruntCount; i++)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;

                SpawnGrunt(wave, speed);
                yield return new WaitForSeconds(spawnInterval);
            }

            while (_alive.Count > 0)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;
                yield return null;
            }

            WaveActive = false;
        }

        void SpawnGrunt(int wave, float speed)
        {
            int variant = Random.Range(0, 3);
            int hp = 4 + wave * 2 + Stage + variant;

            var go = new GameObject($"Grunt_{hp}");
            float x = Random.Range(-laneHalfWidth, laneHalfWidth);
            go.transform.position = new Vector3(x, 0f, spawnZ + Random.Range(0f, 6f));

            CharacterFactory.CreateEnemyGrunt(go.transform, variant);
            AttachHpLabel(go.transform, new Vector3(0f, 2.1f, 0f));

            var col = go.AddComponent<CapsuleCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.9f, 0f);
            col.radius = 0.45f;
            col.height = 1.8f;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var enemy = go.AddComponent<EnemyUnit>();
            enemy.Configure(hp, speed + Random.Range(-0.2f, 0.3f), player, false);
            _alive.Add(enemy);
        }

        void SpawnBoss(int wave)
        {
            int variant = Random.Range(0, 2);
            int hp = 40 + wave * 18 + Stage * 25;

            var go = new GameObject($"Boss_{hp}");
            go.transform.position = new Vector3(0f, 0f, spawnZ + 8f);

            CharacterFactory.CreateBoss(go.transform, variant);
            AttachHpLabel(go.transform, new Vector3(0f, 2.8f, 0f));

            var col = go.AddComponent<CapsuleCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 1.2f, 0f);
            col.radius = 0.8f;
            col.height = 2.6f;

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var enemy = go.AddComponent<EnemyUnit>();
            enemy.Configure(hp, 1.8f + Stage * 0.1f, player, true);
            _alive.Add(enemy);
        }

        void SpawnBonusGate()
        {
            // Side power gate that marches toward the player once
            bool multiply = Random.value > 0.55f;
            int value = multiply ? Random.Range(2, 4) : Random.Range(3, 9);
            float x = Random.value > 0.5f ? 2.2f : -2.2f;

            var gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gate.name = "BonusGate";
            gate.transform.position = new Vector3(x, 1.1f, spawnZ * 0.55f);
            gate.transform.localScale = new Vector3(2.2f, 2f, 0.3f);
            LevelBuilder.ApplyColor(gate, multiply
                ? new Color(0.2f, 0.85f, 0.4f, 0.55f)
                : new Color(0.2f, 0.5f, 1f, 0.55f));

            Object.DestroyImmediate(gate.GetComponent<Collider>());
            var box = gate.AddComponent<BoxCollider>();
            box.isTrigger = true;

            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(gate.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0f, -0.6f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.12f;
            text.fontSize = 80;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            labelGo.AddComponent<Billboard>();

            var gateComp = gate.AddComponent<MathGate>();
            gateComp.Configure(multiply ? GateOp.Multiply : GateOp.Add, value, text);
            gate.AddComponent<ApproachingPickup>().Configure(3.5f, 8f);
        }

        static void AttachHpLabel(Transform root, Vector3 localPos)
        {
            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(root, false);
            labelGo.transform.localPosition = localPos;
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.14f;
            text.fontSize = 80;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            labelGo.AddComponent<Billboard>();
        }

        public void NotifyEnemyRemoved(EnemyUnit unit)
        {
            _alive.Remove(unit);
        }
    }
}
