using System;
using FortressOfNations.Data;
using FortressOfNations.Economy;
using UnityEngine;

namespace FortressOfNations.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        Victory,
        Defeat
    }

    public enum GameplayMode
    {
        TestingMode,
        TowerDefenseMode
    }

    /// <summary>
    /// Central coordinator for game state, gameplay mode (Testing vs Tower Defense),
    /// fortress health, and Reset Demo.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private BalanceParams balanceParams;
        [SerializeField] private GameplayMode initialMode = GameplayMode.TowerDefenseMode;
        [SerializeField] private float maxFortressHp = 200f;

        [Header("References")]
        [SerializeField] private CoinManager coinManager;

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public GameplayMode CurrentMode { get; private set; }
        public float MaxFortressHp => maxFortressHp;
        public float CurrentFortressHp { get; private set; }
        public BalanceParams Params => balanceParams;

        public event Action<GameState> OnGameStateChanged;
        public event Action<GameplayMode> OnModeChanged;
        public event Action<float, float> OnFortressHpChanged;
        public event Action OnDemoReset;

        private void Awake()
        {
            if (coinManager == null)
            {
                coinManager = FindFirstObjectByType<CoinManager>();
            }

            CurrentMode = initialMode;
            CurrentFortressHp = maxFortressHp;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            OnModeChanged?.Invoke(CurrentMode);
            OnFortressHpChanged?.Invoke(CurrentFortressHp, maxFortressHp);
            OnGameStateChanged?.Invoke(CurrentState);
        }

        public void SetMode(GameplayMode mode)
        {
            if (CurrentMode == mode) return;
            CurrentMode = mode;
            OnModeChanged?.Invoke(CurrentMode);
        }

        public void ToggleTestingMode()
        {
            SetMode(CurrentMode == GameplayMode.TestingMode
                ? GameplayMode.TowerDefenseMode
                : GameplayMode.TestingMode);
        }

        public void DamageFortress(float damage)
        {
            if (CurrentState != GameState.Playing || damage <= 0f) return;

            CurrentFortressHp = Mathf.Max(0f, CurrentFortressHp - damage);
            OnFortressHpChanged?.Invoke(CurrentFortressHp, maxFortressHp);

            if (CurrentFortressHp <= 0f)
            {
                SetState(GameState.Defeat);
            }
        }

        public void SetPaused(bool paused)
        {
            if (CurrentState == GameState.Victory || CurrentState == GameState.Defeat) return;
            SetState(paused ? GameState.Paused : GameState.Playing);
        }

        public void TriggerVictory()
        {
            if (CurrentState != GameState.Playing) return;
            SetState(GameState.Victory);
        }

        public void ResetDemo()
        {
            Time.timeScale = 1f;
            CurrentFortressHp = maxFortressHp;
            CurrentState = GameState.Playing;

            if (coinManager != null)
            {
                coinManager.ResetCoins();
            }

            OnFortressHpChanged?.Invoke(CurrentFortressHp, maxFortressHp);
            OnGameStateChanged?.Invoke(CurrentState);
            OnDemoReset?.Invoke();
        }

        private void SetState(GameState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            Time.timeScale = newState == GameState.Paused ? 0f : 1f;
            OnGameStateChanged?.Invoke(CurrentState);
        }
    }
}
