using System;
using System.Globalization;
using System.IO;
using FortressOfNations.Data;
using UnityEditor;
using UnityEngine;

namespace FortressOfNations.Editor
{
    /// <summary>
    /// Imports EnemyStats ScriptableObjects from a CSV exported from the balancing sheet.
    /// </summary>
    public static class EnemyCsvImporter
    {
        private const string DefaultCsvPath = "Assets/_Project/Data/Enemies/enemies_sheet.csv";
        private const string OutputFolder = "Assets/_Project/Data/Enemies";

        [MenuItem("Fortress of Nations/Data/Import EnemyStats from Default CSV")]
        public static void ImportDefaultCsv()
        {
            ImportFromPath(DefaultCsvPath);
        }

        [MenuItem("Fortress of Nations/Data/Import EnemyStats from File...")]
        public static void ImportFromDialog()
        {
            string path = EditorUtility.OpenFilePanel("Select Enemy Balancing CSV", OutputFolder, "csv");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            ImportFromPath(path);
        }

        public static int ImportFromPath(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogError($"[EnemyCsvImporter] CSV file not found at: {filePath}");
                return 0;
            }

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length <= 1)
            {
                Debug.LogWarning("[EnemyCsvImporter] CSV contains no data rows.");
                return 0;
            }

            EnsureFolder(OutputFolder);
            int importedCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 11)
                {
                    Debug.LogWarning($"[EnemyCsvImporter] Skipping malformed row {i + 1}: {line}");
                    continue;
                }

                string enemyId = cols[0].Trim();
                string assetPath = $"{OutputFolder}/{ToAssetName(enemyId)}.asset";
                EnemyStats stats = AssetDatabase.LoadAssetAtPath<EnemyStats>(assetPath);
                if (stats == null)
                {
                    stats = ScriptableObject.CreateInstance<EnemyStats>();
                    AssetDatabase.CreateAsset(stats, assetPath);
                }

                stats.enemyId = enemyId;
                stats.enemyName = cols[1].Trim();
                stats.archetype = ParseEnum(cols[2].Trim(), EnemyArchetype.Scout);
                stats.domain = ParseEnum(cols[3].Trim(), EnemyDomain.Ground);
                stats.maxHp = ParseFloat(cols[4]);
                stats.damage = ParseFloat(cols[5]);
                stats.speed = ParseFloat(cols[6]);
                stats.cooldown = ParseFloat(cols[7]);
                stats.armor = BalanceCalculator.ClampArmor(ParseFloat(cols[8]));
                stats.cost = Mathf.RoundToInt(ParseFloat(cols[9]));
                stats.rangeMult = ParseFloat(cols[10]);

                if (cols.Length > 11)
                {
                    stats.recommendedCounter = ParseEnum(cols[11].Trim(), BuildCategory.Balanced);
                }

                if (cols.Length > 12)
                {
                    stats.characteristics = cols[12].Trim();
                }

                EditorUtility.SetDirty(stats);
                importedCount++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[EnemyCsvImporter] Imported/updated {importedCount} EnemyStats assets.");
            return importedCount;
        }

        private static string ToAssetName(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId))
            {
                return "EnemyStats";
            }

            return "Enemy_" + char.ToUpperInvariant(enemyId[0]) + enemyId.Substring(1);
        }

        private static float ParseFloat(string value)
        {
            return float.Parse(value.Trim(), CultureInfo.InvariantCulture);
        }

        private static TEnum ParseEnum<TEnum>(string value, TEnum fallback) where TEnum : struct
        {
            return Enum.TryParse(value, true, out TEnum parsed) ? parsed : fallback;
        }

        private static void EnsureFolder(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Directory.CreateDirectory(folder);
                AssetDatabase.Refresh();
            }
        }
    }
}
