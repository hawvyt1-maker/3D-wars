using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastWarRunner
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] int startingMoney;
        [SerializeField] int finishReward = 100;

        public GameState State { get; private set; } = GameState.Playing;
        public int Money { get; private set; }

        public System.Action<int> MoneyChanged;
        public System.Action<GameState> StateChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Money = startingMoney;
        }

        public void AddMoney(int amount)
        {
            Money += amount;
            MoneyChanged?.Invoke(Money);
        }

        public bool TrySpend(int amount)
        {
            if (Money < amount)
                return false;

            Money -= amount;
            MoneyChanged?.Invoke(Money);
            return true;
        }

        public void WinLevel()
        {
            if (State != GameState.Playing)
                return;

            State = GameState.Won;
            AddMoney(finishReward);
            StateChanged?.Invoke(State);
            Time.timeScale = 0f;
        }

        public void LoseLevel()
        {
            if (State != GameState.Playing)
                return;

            State = GameState.Lost;
            StateChanged?.Invoke(State);
            Time.timeScale = 0f;
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public int FinishReward => finishReward;
    }
}
