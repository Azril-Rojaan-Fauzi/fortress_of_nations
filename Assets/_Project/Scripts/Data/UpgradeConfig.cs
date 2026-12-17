using UnityEngine;

namespace FortressOfNations.Data
{
    public enum UpgradeType
    {
        TowerLv2,
        ResearchLv1,
        TowerLv3,
        ResearchLv2
    }

    /// <summary>
    /// Data-driven upgrade configuration matching the balancing economy table.
    /// </summary>
    [CreateAssetMenu(fileName = "UpgradeConfig", menuName = "Fortress of Nations/Data/Upgrade Config")]
    public class UpgradeConfig : ScriptableObject
    {
        public UpgradeType upgradeType = UpgradeType.TowerLv2;
        public string displayName = "Tower Lv2";
        [Min(0)] public int cost = 160;
        [Min(1f)] public float effectMultiplier = 1.50f;
        [Range(1, 5)] public int recommendedLevel = 2;
        [TextArea(2, 3)] public string description;
    }
}
