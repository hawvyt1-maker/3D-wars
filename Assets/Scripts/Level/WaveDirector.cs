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
        readonly List<GameObject> _waveProps = new List<GameObject>();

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

        public void Configure(Transform playerTransform) => player = playerTransform;

        public void StartStage()
        {
            StopAllCoroutines();
            ClearEnemies();
            ClearProps();
            RunBoost.Reset();
            WeaponLoadout.ResetRun();
            Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();
            Object.FindAnyObjectByType<CrowdController>()?.RefreshModels();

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
            ClearEnemies();
            ClearProps();
        }

        void ClearEnemies()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                if (_alive[i] != null)
                    Destroy(_alive[i].gameObject);
            }
            _alive.Clear();
        }

        void ClearProps()
        {
            for (int i = _waveProps.Count - 1; i >= 0; i--)
            {
                if (_waveProps[i] != null)
                    Destroy(_waveProps[i]);
            }
            _waveProps.Clear();

            foreach (var g in Object.FindObjectsByType<BulletGate>())
                Destroy(g.gameObject);
            foreach (var c in Object.FindObjectsByType<Collectible>())
                Destroy(c.gameObject);
            foreach (var m in Object.FindObjectsByType<MathGate>())
                Destroy(m.gameObject);
            foreach (var r in Object.FindObjectsByType<RewardCrate>())
                Destroy(r.gameObject);
        }

        IEnumerator StageLoop()
        {
            for (Wave = 1; Wave <= wavesPerStage; Wave++)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;

                GameManager.Instance.NotifyWaveChanged();
                yield return StartCoroutine(RunWave(Wave));

                if (Wave < wavesPerStage)
                    yield return new WaitForSeconds(1.1f);
            }

            int reward = 100 + Stage * 50;
            Stage++;
            PlayerProgress.Stage = Stage;
            GameManager.Instance?.WinStage(reward);
        }

        IEnumerator RunWave(int wave)
        {
            WaveActive = true;

            // Ad-style bullet gates in front of enemies
            SpawnGateRows(wave);
            SpawnRewardCrates(wave);

            bool bossWave = wave % 3 == 0 || wave == wavesPerStage;
            int gruntCount = 6 + wave * 3 + Stage * 2;
            float spawnInterval = Mathf.Max(0.12f, 0.42f - wave * 0.03f);
            float speed = 2.5f + wave * 0.22f + Stage * 0.12f;

            if (bossWave)
            {
                SpawnBoss(wave);
                if (wave >= 3)
                    SpawnTank(wave);
                gruntCount = Mathf.Max(5, gruntCount / 2);
            }

            // Mid-wave loot rain
            StartCoroutine(LootRain(wave, 2.2f));

            for (int i = 0; i < gruntCount; i++)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;

                SpawnGrunt(wave, speed);

                // Extra gate row mid-wave
                if (i == gruntCount / 2)
                    Track(GateFactory.CreateBulletGate(
                        new Vector3(Random.value > 0.5f ? -2.2f : 2.2f, 1.15f, 22f),
                        Random.value > 0.5f ? BulletGateOp.Multiply : BulletGateOp.Add,
                        Random.value > 0.5f ? 2 : Random.Range(3, 6)))
                        .AddComponent<ApproachingPickup>().Configure(4f, 6f);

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

        void SpawnGateRows(int wave)
        {
            GateFactory.SpawnGateRow(16f + wave * 0.3f, player);
            GateFactory.SpawnGateRow(26f, player);

            foreach (var g in Object.FindObjectsByType<BulletGate>())
            {
                if (!_waveProps.Contains(g.gameObject))
                    _waveProps.Add(g.gameObject);
            }
        }

        void SpawnRewardCrates(int wave)
        {
            // HP blocks with floating upgrade icons (ad style)
            var rewards = new[]
            {
                RewardCrate.Reward.WeaponUpgrade,
                RewardCrate.Reward.TroopPack,
                RewardCrate.Reward.GoldPile,
                RewardCrate.Reward.DamageAura
            };

            int count = wave == 1 ? 1 : 2;
            for (int i = 0; i < count; i++)
            {
                float x = (i == 0) ? 2.3f : -2.3f;
                float z = 20f + i * 6f + wave;
                int hp = 40 + wave * 25 + Stage * 20;
                var reward = rewards[Random.Range(0, rewards.Length)];
                if (i == 0) reward = RewardCrate.Reward.WeaponUpgrade;
                Track(GateFactory.CreateRewardCrate(new Vector3(x, 0.7f, z), hp, reward, player));
            }
        }

        void SpawnTank(int wave)
        {
            int hp = 70 + wave * 30 + Stage * 25;
            var tank = GateFactory.CreateTankEnemy(new Vector3(Random.Range(-1.5f, 1.5f), 0f, spawnZ + 10f), hp, player);
            var unit = tank.GetComponent<EnemyUnit>();
            if (unit != null)
                _alive.Add(unit);
            Track(tank);
        }

        IEnumerator LootRain(int wave, float delay)
        {
            yield return new WaitForSeconds(delay);
            int drops = 3 + wave;
            for (int i = 0; i < drops; i++)
            {
                if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                    yield break;

                SpawnRandomLoot(spawnZ * 0.55f + Random.Range(-4f, 8f));
                yield return new WaitForSeconds(0.55f);
            }
        }

        void SpawnRandomLoot(float z)
        {
            float r = Random.value;
            CollectibleType type;
            int amount;

            if (r < 0.45f)
            {
                type = CollectibleType.Coin;
                amount = Random.Range(8, 25) + Stage * 2;
            }
            else if (r < 0.65f)
            {
                type = CollectibleType.Troop;
                amount = Random.Range(1, 4);
            }
            else if (r < 0.8f)
            {
                type = CollectibleType.DamageBoost;
                amount = 1;
            }
            else if (r < 0.92f)
            {
                type = CollectibleType.FireRateBoost;
                amount = 1;
            }
            else
            {
                type = CollectibleType.MagnetGold;
                amount = Random.Range(30, 60);
            }

            float x = Random.Range(-laneHalfWidth + 0.5f, laneHalfWidth - 0.5f);
            Track(GateFactory.CreateCollectible(new Vector3(x, 0.6f, z), type, amount, player));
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

            // Chance to carry coin on death via EnemyUnit hook — drop now as ambient loot sometimes
            if (Random.value < 0.22f)
                SpawnRandomLoot(go.transform.position.z - 2f);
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

        GameObject Track(GameObject go)
        {
            _waveProps.Add(go);
            return go;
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
            Vector3 deathPos = unit != null ? unit.transform.position : Vector3.zero;
            _alive.Remove(unit);

            if (unit == null || Random.value > 0.6f)
                return;

            Track(GateFactory.CreateCollectible(
                deathPos + Vector3.up * 0.5f,
                CollectibleType.Coin,
                Random.Range(5, 18) + Stage,
                player));

            if (Random.value < 0.25f)
                SpawnRandomLoot(deathPos.z);
        }
    }
}
