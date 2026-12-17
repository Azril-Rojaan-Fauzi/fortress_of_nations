using System;
using System.Collections.Generic;
using FortressOfNations.Core;
using FortressOfNations.Data;
using FortressOfNations.Economy;
using FortressOfNations.Enemies;
using UnityEngine;

namespace FortressOfNations.Waves
{
    /// <summary>
    /// Controls level wave progression (3 waves per level), weighted enemy spawning,
    /// wave bonuses, and victory trigger.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private List<LevelConfig> levels = new List<LevelConfig>();
        [SerializeField] private int startingLevelNumber = 1;
        [SerializeField] private bool autoStartOnPlay = true;

        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private EnemyManager enemyManager;
        [SerializeField] private CoinManager coinManager;

        private LevelConfig _currentLevel;
        private int _currentWaveIndex;
        private float _waveElapsed;
        private float _spawnTimer;
        private bool _isSpawningWave;
        private bool _waitingForWaveClear;
        private bool _bossSpawnedThisWave;
        private bool _levelCompleted;

        public int CurrentLevelNumber => _currentLevel != null ? _currentLevel.levelNumber : startingLevelNumber;
        public int CurrentWaveNumber => _currentWaveIndex + 1;
        public int TotalWavesInLevel => _currentLevel != null && _currentLevel.waves != null ? _currentLevel.waves.Count : 3;

        public event Action<int, int> OnWaveChanged;
        public event Action<int> OnWaveBonusAwarded;
        public event Action<int> OnBossBonusAwarded;

        private void Awake()
        {
            if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
            if (enemyManager == null) enemyManager = FindFirstObjectByType<EnemyManager>();
            if (coinManager == null) coinManager = FindFirstObjectByType<CoinManager>();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnDemoReset += HandleDemoReset;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnDemoReset -= HandleDemoReset;
            }
        }

        private void Start()
        {
            if (autoStartOnPlay)
            {
                StartLevel(startingLevelNumber);
            }
        }

        public void StartLevel(int levelNumber)
        {
            _currentLevel = FindLevelConfig(levelNumber);
            if (_currentLevel == null && levels.Count > 0)
            {
                _currentLevel = levels[0];
            }

            _levelCompleted = false;
            BeginWave(0);
        }

        private void BeginWave(int waveIndex)
        {
            if (_currentLevel == null || _currentLevel.waves == null || waveIndex >= _currentLevel.waves.Count)
            {
                CompleteLevel();
                return;
            }

            _currentWaveIndex = waveIndex;
            _waveElapsed = 0f;
            _spawnTimer = 0.5f;
            _isSpawningWave = true;
            _waitingForWaveClear = false;
            _bossSpawnedThisWave = false;

            OnWaveChanged?.Invoke(CurrentWaveNumber, TotalWavesInLevel);
        }

        private void Update()
        {
            if (_levelCompleted || _currentLevel == null) return;
            if (gameManager != null && gameManager.CurrentState != GameState.Playing) return;

            WaveConfig wave = _currentLevel.waves[_currentWaveIndex];
            if (wave == null) return;

            if (_isSpawningWave)
            {
                _waveElapsed += Time.deltaTime;
                _spawnTimer -= Time.deltaTime;

                if (_spawnTimer <= 0f)
                {
                    float spm = Mathf.Max(1f, wave.spawnPerMinute);
                    _spawnTimer = 60f / spm;
                    SpawnFromWave(wave);
                }

                if (_waveElapsed >= wave.durationSeconds)
                {
                    if (wave.hasBoss && !_bossSpawnedThisWave && wave.bossStats != null && enemyManager != null)
                    {
                        _bossSpawnedThisWave = true;
                        EnemyController boss = enemyManager.SpawnEnemy(wave.bossStats, _currentLevel.levelNumber);
                        if (boss != null && boss.Health != null)
                        {
                            boss.Health.OnDied += HandleBossDied;
                        }
                    }

                    _isSpawningWave = false;
                    _waitingForWaveClear = true;
                }
            }
            else if (_waitingForWaveClear)
            {
                if (enemyManager == null || enemyManager.ActiveCount == 0)
                {
                    _waitingForWaveClear = false;
                    AwardWaveBonus();
                    BeginWave(_currentWaveIndex + 1);
                }
            }
        }

        private void SpawnFromWave(WaveConfig wave)
        {
            if (enemyManager == null || wave.composition == null || wave.composition.Count == 0) return;

            EnemyStats selected = PickWeightedEnemy(wave.composition);
            if (selected != null)
            {
                enemyManager.SpawnEnemy(selected, _currentLevel.levelNumber);
            }
        }

        private static EnemyStats PickWeightedEnemy(List<WaveSpawnWeight> weights)
        {
            float total = 0f;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].enemy != null && weights[i].ratio > 0f)
                {
                    total += weights[i].ratio;
                }
            }

            if (total <= 0f) return null;

            float roll = UnityEngine.Random.Range(0f, total);
            float cumulative = 0f;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i].enemy == null || weights[i].ratio <= 0f) continue;
                cumulative += weights[i].ratio;
                if (roll <= cumulative)
                {
                    return weights[i].enemy;
                }
            }

            return weights[0].enemy;
        }

        private void AwardWaveBonus()
        {
            if (_currentLevel == null || _currentLevel.waveBonus <= 0) return;
            if (coinManager != null)
            {
                coinManager.AddCoins(_currentLevel.waveBonus);
            }

            OnWaveBonusAwarded?.Invoke(_currentLevel.waveBonus);
        }

        private void HandleBossDied(EnemyHealth bossHealth, int _)
        {
            bossHealth.OnDied -= HandleBossDied;
            if (_currentLevel != null && _currentLevel.bossBonus > 0)
            {
                if (coinManager != null)
                {
                    coinManager.AddCoins(_currentLevel.bossBonus);
                }

                OnBossBonusAwarded?.Invoke(_currentLevel.bossBonus);
            }
        }

        private void CompleteLevel()
        {
            _levelCompleted = true;
            if (gameManager != null && gameManager.CurrentMode == GameplayMode.TowerDefenseMode)
            {
                gameManager.TriggerVictory();
            }
        }

        private LevelConfig FindLevelConfig(int levelNumber)
        {
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] != null && levels[i].levelNumber == levelNumber)
                {
                    return levels[i];
                }
            }

            return null;
        }

        private void HandleDemoReset()
        {
            StartLevel(CurrentLevelNumber);
        }
    }
}
