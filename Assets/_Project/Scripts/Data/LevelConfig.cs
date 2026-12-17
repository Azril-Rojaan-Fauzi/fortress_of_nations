using System.Collections.Generic;
using UnityEngine;

namespace FortressOfNations.Data
{
    /// <summary>
    /// Level configuration containing 3 waves, spawn rates, enemy ratios, and wave/boss bonuses.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Fortress of Nations/Data/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Header("Level Identity")]
        [Range(1, 5)] public int levelNumber = 1;
        public string levelName = "Level 1";
        public string difficultyLabel = "Easy";
        [TextArea(2, 4)] public string description;
        public Sprite previewImage;

        [Header("Balancing & Economy")]
        [Min(1f)] public float spawnPerMinute = 8f;
        [Range(0f, 1f)] public float scoutRatio = 0.90f;
        [Range(0f, 1f)] public float carrierRatio = 0.10f;
        [Range(0f, 1f)] public float droneRatio = 0.00f;
        [Min(0)] public int waveBonus = 15;
        [Min(0)] public int bossBonus = 0;

        [Header("Waves (3 per Level)")]
        public List<WaveConfig> waves = new List<WaveConfig>();

        [Header("Boss Info")]
        public bool hasBoss;
        public EnemyStats bossStats;
    }
}
