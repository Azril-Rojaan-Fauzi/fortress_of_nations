using System;
using UnityEngine;

namespace FortressOfNations.Data
{
    /// <summary>
    /// Pure, stateless balancing formulas synchronized with the PRD and balancing sheet.
    /// </summary>
    public static class BalanceCalculator
    {
        public const float MinArmor = 0f;
        public const float MaxArmor = 0.9f;
        public const float DefaultSpeedCoefficient = 0.10f;
        public const float DefaultBaseSpeed = 2.0f;
        public const float DefaultRewardMultiplier = 0.4f;
        public const float DefaultBalanceTolerance = 0.15f;

        /// <summary>
        /// Clamps armor to the valid [0, 0.9] range.
        /// </summary>
        public static float ClampArmor(float armor)
        {
            return Mathf.Clamp(armor, MinArmor, MaxArmor);
        }

        /// <summary>
        /// DPS = Damage / Cooldown.
        /// </summary>
        public static float CalculateDPS(float damage, float cooldown)
        {
            if (cooldown <= 0f)
            {
                return 0f;
            }

            return damage / cooldown;
        }

        /// <summary>
        /// Effective HP = HP / (1 - Armor), with Armor clamped to [0, 0.9].
        /// </summary>
        public static float CalculateEffectiveHP(float hp, float armor)
        {
            float clampedArmor = ClampArmor(armor);
            return hp / (1f - clampedArmor);
        }

        /// <summary>
        /// PowerScore = DPS * Effective HP.
        /// </summary>
        public static float CalculatePowerScore(float dps, float effectiveHP)
        {
            return dps * effectiveHP;
        }

        /// <summary>
        /// Threat = PowerScore * RangeMult * (1 + speedCoeff * (Speed - baseSpeed)).
        /// </summary>
        public static float CalculateThreat(
            float powerScore,
            float rangeMult,
            float speed,
            float speedCoefficient = DefaultSpeedCoefficient,
            float baseSpeed = DefaultBaseSpeed)
        {
            float speedFactor = 1f + speedCoefficient * (speed - baseSpeed);
            return powerScore * rangeMult * speedFactor;
        }

        /// <summary>
        /// Convenience overload computing Threat directly from raw enemy stats.
        /// </summary>
        public static float CalculateThreatFromStats(
            float hp,
            float damage,
            float cooldown,
            float armor,
            float rangeMult,
            float speed,
            float speedCoefficient = DefaultSpeedCoefficient,
            float baseSpeed = DefaultBaseSpeed)
        {
            float dps = CalculateDPS(damage, cooldown);
            float effHp = CalculateEffectiveHP(hp, armor);
            float powerScore = CalculatePowerScore(dps, effHp);
            return CalculateThreat(powerScore, rangeMult, speed, speedCoefficient, baseSpeed);
        }

        /// <summary>
        /// Effective Damage = Damage * (1 - Armor), with Armor clamped to [0, 0.9].
        /// </summary>
        public static float CalculateEffectiveDamage(float rawDamage, float armor)
        {
            if (rawDamage <= 0f)
            {
                return 0f;
            }

            float clampedArmor = ClampArmor(armor);
            return rawDamage * (1f - clampedArmor);
        }

        /// <summary>
        /// Coin Reward = Cost * 0.4, rounded using MidpointRounding.AwayFromZero.
        /// </summary>
        public static int CalculateReward(float cost, float rewardMultiplier = DefaultRewardMultiplier)
        {
            double raw = (double)cost * rewardMultiplier;
            return (int)Math.Round(raw, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Threat per Cost = Threat / Cost.
        /// </summary>
        public static float CalculateThreatPerCost(float threat, float cost)
        {
            if (cost <= 0f)
            {
                return 0f;
            }

            return threat / cost;
        }

        /// <summary>
        /// Returns true when Threat per Cost is within +/- tolerance (default 15%) of the average.
        /// </summary>
        public static bool IsThreatBalanced(
            float threatPerCost,
            float averageThreatPerCost,
            float tolerance = DefaultBalanceTolerance)
        {
            if (averageThreatPerCost <= 0f)
            {
                return false;
            }

            float deviation = Math.Abs(threatPerCost - averageThreatPerCost) / averageThreatPerCost;
            return deviation <= tolerance + 1e-5f;
        }

        /// <summary>
        /// TTE (minutes) = Upgrade Cost / Income per Minute.
        /// </summary>
        public static float CalculateTTE(float upgradeCost, float incomePerMinute)
        {
            if (incomePerMinute <= 0f)
            {
                return float.PositiveInfinity;
            }

            return upgradeCost / incomePerMinute;
        }

        /// <summary>
        /// Scales a base stat geometrically for the given 1-based level number.
        /// </summary>
        public static float ScaleStatForLevel(float baseValue, float ratePerLevel, int levelNumber)
        {
            int exponent = Mathf.Max(0, levelNumber - 1);
            return baseValue * Mathf.Pow(1f + ratePerLevel, exponent);
        }
    }
}
