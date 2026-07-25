using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastWarRunner
{
    public enum GameState
    {
        Menu,
        Playing,
        Won,
        Lost
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public int Money => PlayerProgress.Money;
        public int LastReward { get; private set; }
        public int CurrentStage => WaveDirector.Instance != null ? WaveDirector.Instance.Stage : 1;
        public int CurrentWave => WaveDirector.Instance != null ? WaveDirector.Instance.Wave : 0;

        public System.Action MoneyChanged;
        public System.Action<GameState> StateChanged;
        public System.Action WaveChanged;

        PlayerMover _mover;
        WaveDirector _waves;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
        }

        void Start()
        {
            _mover = Object.FindAnyObjectByType<PlayerMover>();
            _waves = Object.FindAnyObjectByType<WaveDirector>();
            EnterMenu();
        }

        public void EnterMenu()
        {
            State = GameState.Menu;
            Time.timeScale = 1f;
            if (_mover != null)
                _mover.CanMove = false;
            _waves?.StopStage();
            StateChanged?.Invoke(State);
            MoneyChanged?.Invoke();
        }

        public void StartRun()
        {
            if (State == GameState.Playing)
                return;

            Time.timeScale = 1f;

            if (State == GameState.Menu && _mover != null)
            {
                BeginPlaying();
                return;
            }

            RestartLevel();
        }

        void BeginPlaying()
        {
            State = GameState.Playing;

            if (_mover == null)
                _mover = Object.FindAnyObjectByType<PlayerMover>();
            if (_waves == null)
                _waves = Object.FindAnyObjectByType<WaveDirector>();

            if (_mover != null)
            {
                _mover.CanMove = true;
                _mover.ApplyUpgrades();
            }

            Object.FindAnyObjectByType<CrowdController>()?.ApplyUpgrades();
            Object.FindAnyObjectByType<AutoShooter>()?.ApplyUpgrades();

            _waves?.StartStage();
            StateChanged?.Invoke(State);
            WaveChanged?.Invoke();
        }

        public void NotifyMoneyChanged() => MoneyChanged?.Invoke();

        public void NotifyWaveChanged() => WaveChanged?.Invoke();

        public void WinStage(int reward)
        {
            if (State != GameState.Playing)
                return;

            LastReward = reward;
            PlayerProgress.Money += reward;
            State = GameState.Won;
            if (_mover != null)
                _mover.CanMove = false;
            _waves?.StopStage();
            StateChanged?.Invoke(State);
            MoneyChanged?.Invoke();
            Time.timeScale = 0f;
        }

        // Compatibility alias for older scripts/scenes
        public void WinLevel() => WinStage(100);

        public void LoseLevel()
        {
            if (State != GameState.Playing)
                return;

            LastReward = 0;
            State = GameState.Lost;
            if (_mover != null)
                _mover.CanMove = false;
            _waves?.StopStage();
            StateChanged?.Invoke(State);
            Time.timeScale = 0f;
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            int idx = SceneManager.GetActiveScene().buildIndex;
            if (idx >= 0)
                SceneManager.LoadScene(idx);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
