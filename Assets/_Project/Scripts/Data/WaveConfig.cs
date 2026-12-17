using System;
using System.Collections.Generic;
using UnityEngine;

namespace FortressOfNations.Data
{
    [Serializable]
    public struct WaveSpawnWeight
    {
        public EnemyStats enemy;
        [Range(0f, 1f)] public float ratio;
    }

    /// <summary>
    /// Wave configuration kept separate from EnemyStats (FR-36).
    /// </summary>
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "Fortress of Nations/Data/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        [Min(1)] public int globalWaveNumber = 1;
        [Min(10f)] public float durationSeconds = 60f;
        [Min(1f)] public float spawnPerMinute = 8f;
        public List<WaveSpawnWeight> composition = new List<WaveSpawnWeight>();

        [Header("Boss (Wave 10 / Wave 15)")]
        public bool hasBoss;
        public EnemyStats bossStats;
    }
}
