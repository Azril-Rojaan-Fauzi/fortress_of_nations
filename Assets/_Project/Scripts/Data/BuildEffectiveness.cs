using System;
using System.Collections.Generic;
using UnityEngine;

namespace FortressOfNations.Data
{
    [Serializable]
    public struct BuildEffectivenessRow
    {
        public BuildCategory buildCategory;
        public float vsScout;
        public float vsCarrier;
        public float vsDrone;
    }

    /// <summary>
    /// Matrix of build effectiveness multipliers against each enemy archetype (PRD Section 7).
    /// </summary>
    [CreateAssetMenu(fileName = "BuildEffectiveness", menuName = "Fortress of Nations/Data/Build Effectiveness")]
    public class BuildEffectiveness : ScriptableObject
    {
        public List<BuildEffectivenessRow> rows = new List<BuildEffectivenessRow>
        {
            new BuildEffectivenessRow { buildCategory = BuildCategory.Balanced, vsScout = 1.05f, vsCarrier = 1.00f, vsDrone = 1.00f },
            new BuildEffectivenessRow { buildCategory = BuildCategory.AntiSwarm, vsScout = 1.20f, vsCarrier = 0.95f, vsDrone = 0.70f },
            new BuildEffectivenessRow { buildCategory = BuildCategory.AntiArmor, vsScout = 0.90f, vsCarrier = 1.35f, vsDrone = 0.95f },
            new BuildEffectivenessRow { buildCategory = BuildCategory.AntiAir, vsScout = 0.95f, vsCarrier = 0.85f, vsDrone = 1.30f }
        };

        public float GetMultiplier(BuildCategory build, EnemyArchetype archetype)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].buildCategory != build)
                {
                    continue;
                }

                switch (archetype)
                {
                    case EnemyArchetype.Scout:
                        return rows[i].vsScout;
                    case EnemyArchetype.Carrier:
                        return rows[i].vsCarrier;
                    case EnemyArchetype.Drone:
                        return rows[i].vsDrone;
                    default:
                        return 1.0f;
                }
            }

            return 1.0f;
        }
    }
}
