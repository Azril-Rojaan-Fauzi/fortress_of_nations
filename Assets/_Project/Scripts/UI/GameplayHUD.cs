using System.Collections;
using FortressOfNations.Core;
using FortressOfNations.Economy;
using FortressOfNations.Waves;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FortressOfNations.UI
{
    /// <summary>
    /// Updates Gameplay Top Bar HUD (Coins, Wave, Fortress HP, Wave/Boss Bonus, Testing Mode & Reset Demo).
    /// </summary>
    public class GameplayHUD : MonoBehaviour
    {
        [Header("Top Bar Texts")]
        [SerializeField] private TextMeshProUGUI coinText;
        [SerializeField] private TextMeshProUGUI waveText;
        [SerializeField] private TextMeshProUGUI fortressHpText;
        [SerializeField] private TextMeshProUGUI bonusNotificationText;
        [SerializeField] private TextMeshProUGUI modeLabelText;

        [Header("Optional Controls")]
        [SerializeField] private Button toggleModeButton;
        [SerializeField] private Button resetDemoButton;

        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CoinManager coinManager;
        [SerializeField] private WaveManager waveManager;

        private Coroutine _bonusRoutine;

        private void Awake()
        {
            if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
            if (coinManager == null) coinManager = FindFirstObjectByType<CoinManager>();
            if (waveManager == null) waveManager = FindFirstObjectByType<WaveManager>();

            if (bonusNotificationText != null)
            {
                bonusNotificationText.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (coinManager != null)
            {
                coinManager.OnCoinChanged += UpdateCoinText;
                UpdateCoinText(coinManager.CurrentCoins);
            }

            if (waveManager != null)
            {
                waveManager.OnWaveChanged += UpdateWaveText;
                waveManager.OnWaveBonusAwarded += HandleWaveBonus;
                waveManager.OnBossBonusAwarded += HandleBossBonus;
                UpdateWaveText(waveManager.CurrentWaveNumber, waveManager.TotalWavesInLevel);
            }

            if (gameManager != null)
            {
                gameManager.OnFortressHpChanged += UpdateFortressHp;
                gameManager.OnModeChanged += UpdateModeText;
                UpdateFortressHp(gameManager.CurrentFortressHp, gameManager.MaxFortressHp);
                UpdateModeText(gameManager.CurrentMode);
            }

            if (toggleModeButton != null && gameManager != null)
            {
                toggleModeButton.onClick.AddListener(gameManager.ToggleTestingMode);
            }

            if (resetDemoButton != null && gameManager != null)
            {
                resetDemoButton.onClick.AddListener(gameManager.ResetDemo);
            }
        }

        private void OnDisable()
        {
            if (coinManager != null) coinManager.OnCoinChanged -= UpdateCoinText;
            if (waveManager != null)
            {
                waveManager.OnWaveChanged -= UpdateWaveText;
                waveManager.OnWaveBonusAwarded -= HandleWaveBonus;
                waveManager.OnBossBonusAwarded -= HandleBossBonus;
            }

            if (gameManager != null)
            {
                gameManager.OnFortressHpChanged -= UpdateFortressHp;
                gameManager.OnModeChanged -= UpdateModeText;
            }

            if (toggleModeButton != null && gameManager != null)
            {
                toggleModeButton.onClick.RemoveListener(gameManager.ToggleTestingMode);
            }

            if (resetDemoButton != null && gameManager != null)
            {
                resetDemoButton.onClick.RemoveListener(gameManager.ResetDemo);
            }
        }

        private void UpdateCoinText(int coins)
        {
            if (coinText != null) coinText.text = coins.ToString();
        }

        private void UpdateWaveText(int currentWave, int totalWaves)
        {
            if (waveText != null) waveText.text = $"Wave {currentWave}/{totalWaves}";
        }

        private void UpdateFortressHp(float current, float max)
        {
            if (fortressHpText != null) fortressHpText.text = $"Fortress: {Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
        }

        private void UpdateModeText(GameplayMode mode)
        {
            if (modeLabelText != null)
            {
                modeLabelText.text = mode == GameplayMode.TestingMode ? "Mode: Testing" : "Mode: Defense";
            }
        }

        private void HandleWaveBonus(int bonus) => ShowBonus($"Wave Bonus +{bonus} Coin!");
        private void HandleBossBonus(int bonus) => ShowBonus($"Boss Bonus +{bonus} Coin!");

        private void ShowBonus(string message)
        {
            if (bonusNotificationText == null) return;
            if (_bonusRoutine != null) StopCoroutine(_bonusRoutine);
            _bonusRoutine = StartCoroutine(ShowBonusRoutine(message));
        }

        private IEnumerator ShowBonusRoutine(string message)
        {
            bonusNotificationText.text = message;
            bonusNotificationText.gameObject.SetActive(true);
            yield return new WaitForSeconds(2.5f);
            bonusNotificationText.gameObject.SetActive(false);
        }
    }
}
