using UnityEngine;

namespace FortressOfNations.Data
{
    /// <summary>
    /// Data-driven tower definition for Sentinel, Air Defense, Artillery, EMP, and Rail Sniper.
    /// </summary>
    [CreateAssetMenu(fileName = "TowerStats", menuName = "Fortress of Nations/Data/Tower Stats")]
    public class TowerStats : ScriptableObject
    {
        [Header("Identity")]
        public string towerId = "sentinel";
        public string towerName = "Sentinel";
        public BuildCategory buildCategory = BuildCategory.Balanced;
        public Sprite icon;
        [TextArea(2, 3)] public string description;

        [Header("Combat Stats")]
        [Min(0f)] public float damage = 15f;
        [Min(0.5f)] public float range = 4.5f;
        [Min(0.1f)] public float cooldown = 1.0f;
        public bool canTargetGround = true;
        public bool canTargetAir = true;

        [Header("Special Properties")]
        [Range(0f, 1f)] public float armorPenetration = 0f;
        [Min(0f)] public float splashRadius = 0f;
        [Range(0f, 0.9f)] public float slowPercent = 0f;
        [Min(0f)] public float slowDuration = 0f;

        [Header("Economy")]
        [Min(0)] public int buildCost = 80;
    }
}
