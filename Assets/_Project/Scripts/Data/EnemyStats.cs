using UnityEngine;

namespace FortressOfNations.Data
{
    public enum EnemyDomain
    {
        Ground,
        Air
    }

    public enum EnemyArchetype
    {
        Scout,
        Carrier,
        Drone,
        Boss
    }

    public enum BuildCategory
    {
        Balanced,
        AntiSwarm,
        AntiArmor,
        AntiAir
    }

    /// <summary>
    /// Data-driven enemy definition synchronized with one row of the balancing sheet.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyStats", menuName = "Fortress of Nations/Data/Enemy Stats")]
    public class EnemyStats : ScriptableObject
    {
        [Header("Identity")]
        public string enemyId = "scout";
        public string enemyName = "Infantry Scout";
        public EnemyArchetype archetype = EnemyArchetype.Scout;
        public EnemyDomain domain = EnemyDomain.Ground;
        public Sprite icon;

        [Header("Base Stats (Level 1)")]
        [Min(1f)] public float maxHp = 60f;
        [Min(0f)] public float damage = 6f;
        [Min(0.1f)] public float speed = 3.0f;
        [Min(0.1f)] public float cooldown = 1.0f;
        [Range(0f, 0.9f)] public float armor = 0.05f;
        [Min(1)] public int cost = 14;
        [Min(0.1f)] public float rangeMult = 1.0f;

        [Header("Codex Info")]
        [TextArea(2, 4)] public string characteristics;
        public BuildCategory recommendedCounter = BuildCategory.AntiSwarm;

        public float DPS => BalanceCalculator.CalculateDPS(damage, cooldown);
        public float EffectiveHP => BalanceCalculator.CalculateEffectiveHP(maxHp, armor);
        public float PowerScore => BalanceCalculator.CalculatePowerScore(DPS, EffectiveHP);
        public float Threat => BalanceCalculator.CalculateThreat(PowerScore, rangeMult, speed);
        public float ThreatPerCost => BalanceCalculator.CalculateThreatPerCost(Threat, cost);
        public int BaseReward => BalanceCalculator.CalculateReward(cost);
    }
}
