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

        [SerializeField] int finishReward = 120;

        public GameState State { get; private set; } = GameState.Menu;
        public int Money => PlayerProgress.Money;
        public int FinishReward => finishReward;
        public int LastReward { get; private set; }

        public System.Action MoneyChanged;
        public System.Action<GameState> StateChanged;

        PlayerMover _mover;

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
            _mover = Object.FindFirstObjectByType<PlayerMover>();
            EnterMenu();
        }

        public void EnterMenu()
        {
            State = GameState.Menu;
            Time.timeScale = 1f;
            if (_mover != null)
                _mover.CanMove = false;
            StateChanged?.Invoke(State);
            MoneyChanged?.Invoke();
        }

        public void StartRun()
        {
            if (State == GameState.Playing)
                return;

            // Reload clean level then play
            Time.timeScale = 1f;
            if (State == GameState.Won || State == GameState.Lost || State == GameState.Menu)
            {
                // If already in fresh scene at menu, just begin
                if (State == GameState.Menu && _mover != null)
                {
                    BeginPlaying();
                    return;
                }
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex >= 0
                ? SceneManager.GetActiveScene().buildIndex
                : 0);
        }

        void BeginPlaying()
        {
            State = GameState.Playing;
            if (_mover == null)
                _mover = Object.FindFirstObjectByType<PlayerMover>();
            if (_mover != null)
            {
                _mover.CanMove = true;
                _mover.ApplyUpgrades();
            }

            var crowd = Object.FindFirstObjectByType<CrowdController>();
            crowd?.ApplyUpgrades();

            var shooter = Object.FindFirstObjectByType<AutoShooter>();
            shooter?.ApplyUpgrades();

            StateChanged?.Invoke(State);
        }

        public void NotifyMoneyChanged()
        {
            MoneyChanged?.Invoke();
        }

        public void WinLevel()
        {
            if (State != GameState.Playing)
                return;

            LastReward = finishReward;
            PlayerProgress.Money += finishReward;
            State = GameState.Won;
            if (_mover != null)
                _mover.CanMove = false;
            StateChanged?.Invoke(State);
            MoneyChanged?.Invoke();
            Time.timeScale = 0f;
        }

        public void LoseLevel()
        {
            if (State != GameState.Playing)
                return;

            LastReward = 0;
            State = GameState.Lost;
            if (_mover != null)
                _mover.CanMove = false;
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
