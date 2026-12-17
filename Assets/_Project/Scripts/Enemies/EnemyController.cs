using System;
using FortressOfNations.Core;
using FortressOfNations.Data;
using UnityEngine;

namespace FortressOfNations.Enemies
{
    /// <summary>
    /// Moves an enemy straight left using Rigidbody2D.linearVelocity and attacks the fortress at the boundary.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyHealth))]
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Rigidbody2D _rb;
        private EnemyHealth _health;
        private GameManager _gameManager;
        private float _fortressTargetX;
        private float _attackTimer;
        private float _slowMultiplier = 1f;
        private float _slowTimer;
        private bool _isAtFortress;
        private Action<EnemyController, bool> _onRelease;

        public EnemyStats Stats => _health != null ? _health.Stats : null;
        public EnemyHealth Health => _health;
        public bool IsAirUnit => Stats != null && Stats.domain == EnemyDomain.Air;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<EnemyHealth>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDied += HandleDied;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDied -= HandleDied;
            }

            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
            }
        }

        public void Configure(
            EnemyStats stats,
            int levelNumber,
            BalanceParams balanceParams,
            float fortressTargetX,
            GameManager gameManager,
            Action<EnemyController, bool> onRelease)
        {
            _fortressTargetX = fortressTargetX;
            _gameManager = gameManager;
            _onRelease = onRelease;
            _attackTimer = 0f;
            _slowMultiplier = 1f;
            _slowTimer = 0f;
            _isAtFortress = false;

            if (spriteRenderer != null && stats.icon != null)
            {
                spriteRenderer.sprite = stats.icon;
                spriteRenderer.color = Color.white;
            }

            _health.Initialize(stats, levelNumber, balanceParams);
        }

        public void ApplySlow(float slowPercent, float duration)
        {
            float clamped = Mathf.Clamp(slowPercent, 0f, 0.9f);
            _slowMultiplier = Mathf.Min(_slowMultiplier, 1f - clamped);
            _slowTimer = Mathf.Max(_slowTimer, duration);
        }

        private void FixedUpdate()
        {
            if (_health == null || _health.IsDead || Stats == null)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (_slowTimer > 0f)
            {
                _slowTimer -= Time.fixedDeltaTime;
                if (_slowTimer <= 0f)
                {
                    _slowMultiplier = 1f;
                }
            }

            if (!_isAtFortress && transform.position.x <= _fortressTargetX)
            {
                _isAtFortress = true;
                _rb.linearVelocity = Vector2.zero;
            }

            if (!_isAtFortress)
            {
                _rb.linearVelocity = Vector2.left * (Stats.speed * _slowMultiplier);
            }
            else
            {
                _rb.linearVelocity = Vector2.zero;
                _attackTimer -= Time.fixedDeltaTime;
                if (_attackTimer <= 0f)
                {
                    _attackTimer = Mathf.Max(0.1f, Stats.cooldown);
                    if (_gameManager != null)
                    {
                        _gameManager.DamageFortress(_health.ScaledDamage);
                    }
                }
            }
        }

        private void HandleDied(EnemyHealth health, int reward)
        {
            _rb.linearVelocity = Vector2.zero;
            _onRelease?.Invoke(this, true);
        }

        public void ForceDespawn()
        {
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
            }

            _onRelease?.Invoke(this, false);
        }
    }
}
