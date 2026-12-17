using UnityEngine;

namespace FortressOfNations.Data
{
    /// <summary>
    /// Global balancing parameters from PRD Section 7 (modifiable without touching code).
    /// </summary>
    [CreateAssetMenu(fileName = "BalanceParams", menuName = "Fortress of Nations/Data/Balance Params")]
    public class BalanceParams : ScriptableObject
    {
        [Header("Level Scaling")]
        public float hpScalePerLevel = 0.06f;
        public float damageScalePerLevel = 0.04f;
        public float rewardScalePerLevel = 0.08f;
        public float levelDurationMinutes = 3f;

        [Header("Economy & TTE")]
        [Range(0.1f, 1f)] public float killEfficiency = 0.90f;
        public float rewardCostMultiplier = 0.40f;
        public float healthyTteMinMinutes = 1.5f;
        public float healthyTteMaxMinutes = 6.0f;
        public float upgradeEfficiencyThreshold = 1.5f;

        [Header("Threat & Flow")]
        public float threatSpeedCoefficient = 0.10f;
        public float threatBaseSpeed = 2.0f;
        public float threatBalanceTolerance = 0.15f;
        public float flowZoneMin = 0.90f;
        public float flowZoneMax = 1.15f;

        [Header("Combat & Testing")]
        [Range(0f, 0.9f)] public float maxArmor = 0.90f;
        public float testingClickDamage = 20f;
    }
}
