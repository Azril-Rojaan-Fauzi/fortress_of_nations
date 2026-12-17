using System;
using FortressOfNations.Data;
using FortressOfNations.UI;
using UnityEngine;

namespace FortressOfNations.Enemies
{
    /// <summary>
    /// Manages enemy HP, armor mitigation, level scaling, and World UI updates.
    /// </summary>
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private EnemyWorldUI worldUI;

        public EnemyStats Stats { get; private set; }
        public float MaxHp { get; private set; }
        public float CurrentHp { get; private set; }
        public float ScaledDamage { get; private set; }
        public int ScaledReward { get; private set; }
        public bool IsDead { get; private set; }

        public event Action<EnemyHealth, float> OnDamaged;
        public event Action<EnemyHealth, int> OnDied;

        private void Awake()
        {
            if (worldUI == null)
            {
                worldUI = GetComponentInChildren<EnemyWorldUI>(true);
            }
        }

        public void Initialize(EnemyStats stats, int levelNumber, BalanceParams balanceParams)
        {
            Stats = stats;
            IsDead = false;

            float hpRate = balanceParams != null ? balanceParams.hpScalePerLevel : 0.06f;
            float dmgRate = balanceParams != null ? balanceParams.damageScalePerLevel : 0.04f;
            float rewRate = balanceParams != null ? balanceParams.rewardScalePerLevel : 0.08f;

            MaxHp = BalanceCalculator.ScaleStatForLevel(stats.maxHp, hpRate, levelNumber);
            CurrentHp = MaxHp;
            ScaledDamage = BalanceCalculator.ScaleStatForLevel(stats.damage, dmgRate, levelNumber);

            float scaledCost = BalanceCalculator.ScaleStatForLevel(stats.cost, rewRate, levelNumber);
            float rewardMult = balanceParams != null ? balanceParams.rewardCostMultiplier : BalanceCalculator.DefaultRewardMultiplier;
            ScaledReward = BalanceCalculator.CalculateReward(scaledCost, rewardMult);

            if (worldUI != null)
            {
                worldUI.SetEnemyInfo(stats.enemyName, CurrentHp, MaxHp, stats.armor, stats.cost);
            }
        }

        public float TakeDamage(float rawDamage, float armorPenetration = 0f)
        {
            if (IsDead || rawDamage <= 0f || Stats == null)
            {
                return 0f;
            }

            float effectiveArmor = BalanceCalculator.ClampArmor(Stats.armor * (1f - Mathf.Clamp01(armorPenetration)));
            float effectiveDamage = BalanceCalculator.CalculateEffectiveDamage(rawDamage, effectiveArmor);

            CurrentHp = Mathf.Max(0f, CurrentHp - effectiveDamage);
            OnDamaged?.Invoke(this, effectiveDamage);

            if (worldUI != null)
            {
                worldUI.UpdateHealth(CurrentHp, MaxHp, Stats.armor, Stats.cost);
            }

            if (CurrentHp <= 0f)
            {
                IsDead = true;
                OnDied?.Invoke(this, ScaledReward);
            }

            return effectiveDamage;
        }
    }
}
