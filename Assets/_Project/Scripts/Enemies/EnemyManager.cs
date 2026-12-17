using System;
using System.Collections.Generic;
using FortressOfNations.Core;
using FortressOfNations.Data;
using FortressOfNations.Economy;
using FortressOfNations.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

namespace FortressOfNations.Enemies
{
    /// <summary>
    /// Spawns, pools, and tracks active enemies + FloatingCoinText popups,
    /// and handles Testing Mode click-to-damage via the Input System.
    /// </summary>
    public class EnemyManager : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private EnemyController enemyPrefab;
        [SerializeField] private FloatingCoinText floatingCoinPrefab;

        [Header("Lane Points")]
        [SerializeField] private Transform groundSpawnPoint;
        [SerializeField] private Transform groundFortressTarget;
        [SerializeField] private Transform airSpawnPoint;
        [SerializeField] private Transform airFortressTarget;

        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CoinManager coinManager;
        [SerializeField] private Camera mainCamera;

        private ObjectPool<EnemyController> _enemyPool;
        private ObjectPool<FloatingCoinText> _coinPopupPool;
        private readonly List<EnemyController> _activeEnemies = new List<EnemyController>();

        public IReadOnlyList<EnemyController> ActiveEnemies => _activeEnemies;
        public int ActiveCount => _activeEnemies.Count;
        public int TotalKilledThisSession { get; private set; }

        public event Action<EnemyController> OnEnemyKilled;

        private void Awake()
        {
            if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
            if (coinManager == null) coinManager = FindFirstObjectByType<CoinManager>();
            if (mainCamera == null) mainCamera = Camera.main;

            InitializePools();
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

        private void Update()
        {
            HandleTestingModeClick();
        }

        private void InitializePools()
        {
            _enemyPool = new ObjectPool<EnemyController>(
                createFunc: () => Instantiate(enemyPrefab, transform),
                actionOnGet: enemy => enemy.gameObject.SetActive(true),
                actionOnRelease: enemy => enemy.gameObject.SetActive(false),
                actionOnDestroy: enemy =>
                {
                    if (enemy != null) Destroy(enemy.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: 20,
                maxSize: 100);

            if (floatingCoinPrefab != null)
            {
                _coinPopupPool = new ObjectPool<FloatingCoinText>(
                    createFunc: () => Instantiate(floatingCoinPrefab, transform),
                    actionOnGet: popup => popup.gameObject.SetActive(true),
                    actionOnRelease: popup => popup.gameObject.SetActive(false),
                    actionOnDestroy: popup =>
                    {
                        if (popup != null) Destroy(popup.gameObject);
                    },
                    collectionCheck: false,
                    defaultCapacity: 15,
                    maxSize: 60);
            }
        }

        public EnemyController SpawnEnemy(EnemyStats stats, int levelNumber)
        {
            if (stats == null || enemyPrefab == null) return null;

            bool isAir = stats.domain == EnemyDomain.Air;
            Transform spawnPt = isAir && airSpawnPoint != null ? airSpawnPoint : groundSpawnPoint;
            Transform targetPt = isAir && airFortressTarget != null ? airFortressTarget : groundFortressTarget;

            Vector3 spawnPos = spawnPt != null ? spawnPt.position : new Vector3(8.5f, isAir ? 1.7f : -1.3f, 0f);
            float targetX = targetPt != null ? targetPt.position.x : -6.4f;

            EnemyController enemy = _enemyPool.Get();
            enemy.transform.position = spawnPos;
            BalanceParams paramsRef = gameManager != null ? gameManager.Params : null;
            enemy.Configure(stats, levelNumber, paramsRef, targetX, gameManager, HandleEnemyReleased);

            if (!_activeEnemies.Contains(enemy))
            {
                _activeEnemies.Add(enemy);
            }

            return enemy;
        }

        private void HandleEnemyReleased(EnemyController enemy, bool killedByPlayer)
        {
            _activeEnemies.Remove(enemy);

            if (killedByPlayer && enemy.Health != null)
            {
                TotalKilledThisSession++;
                int reward = enemy.Health.ScaledReward;
                if (coinManager != null)
                {
                    coinManager.AddCoins(reward);
                }

                if (_coinPopupPool != null && reward > 0)
                {
                    FloatingCoinText popup = _coinPopupPool.Get();
                    popup.Show(reward, enemy.transform.position + Vector3.up * 0.6f, p => _coinPopupPool.Release(p));
                }

                OnEnemyKilled?.Invoke(enemy);
            }

            _enemyPool.Release(enemy);
        }

        private void HandleTestingModeClick()
        {
            if (gameManager == null ||
                gameManager.CurrentState != GameState.Playing ||
                gameManager.CurrentMode != GameplayMode.TestingMode)
            {
                return;
            }

            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || mainCamera == null)
            {
                return;
            }

            Vector2 screenPos = pointer.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -mainCamera.transform.position.z));
            Collider2D[] hits = Physics2D.OverlapPointAll(worldPos);

            float clickDamage = gameManager.Params != null ? gameManager.Params.testingClickDamage : 20f;
            for (int i = 0; i < hits.Length; i++)
            {
                EnemyHealth health = hits[i].GetComponent<EnemyHealth>();
                if (health != null && !health.IsDead)
                {
                    health.TakeDamage(clickDamage);
                    break;
                }
            }
        }

        private void HandleDemoReset()
        {
            TotalKilledThisSession = 0;
            for (int i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                _activeEnemies[i].ForceDespawn();
            }

            _activeEnemies.Clear();
        }
    }
}
