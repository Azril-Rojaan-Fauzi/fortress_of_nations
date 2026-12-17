using System.Collections.Generic;
using System.IO;
using FortressOfNations.Data;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FortressOfNations.Editor
{
    /// <summary>
    /// Automates Phase 1 Project Foundation setup: creates the 4 required scenes,
    /// registers them in Build Settings, and generates initial ScriptableObject data assets.
    /// </summary>
    public static class ProjectFoundationSetup
    {
        private const string ScenesFolder = "Assets/_Project/Scenes";
        private const string DataFolder = "Assets/_Project/Data";

        private static readonly string[] SceneNames =
        {
            "MainMenu",
            "LevelSelect",
            "Gameplay",
            "DevPanel"
        };

        [MenuItem("Fortress of Nations/Setup/Run Full Phase 1 Setup")]
        public static void RunFullPhase1Setup()
        {
            CreateScenesAndRegisterBuildSettings();
            CreateInitialDataAssets();
            Debug.Log("[ProjectFoundationSetup] Phase 1 Setup complete!");
        }

        [MenuItem("Fortress of Nations/Setup/1. Create Scenes & Build Settings")]
        public static void CreateScenesAndRegisterBuildSettings()
        {
            if (!Directory.Exists(ScenesFolder))
            {
                Directory.CreateDirectory(ScenesFolder);
            }

            string previousScenePath = SceneManager.GetActiveScene().path;
            var buildScenes = new List<EditorBuildSettingsScene>();
            ColorUtility.TryParseHtmlString("#1B2430", out Color bgColor);

            foreach (string sceneName in SceneNames)
            {
                string scenePath = $"{ScenesFolder}/{sceneName}.unity";
                if (!File.Exists(scenePath))
                {
                    Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                    Camera mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        mainCam.orthographic = true;
                        mainCam.orthographicSize = 5.4f;
                        mainCam.backgroundColor = bgColor;
                        mainCam.clearFlags = CameraClearFlags.SolidColor;
                    }

                    EditorSceneManager.SaveScene(newScene, scenePath);
                }

                buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
            }

            EditorBuildSettings.scenes = buildScenes.ToArray();

            if (!string.IsNullOrEmpty(previousScenePath) && File.Exists(previousScenePath))
            {
                EditorSceneManager.OpenScene(previousScenePath);
            }

            AssetDatabase.Refresh();
            Debug.Log("[ProjectFoundationSetup] Created/verified 4 scenes and updated Build Settings.");
        }

        [MenuItem("Fortress of Nations/Setup/2. Create Initial Data Assets")]
        public static void CreateInitialDataAssets()
        {
            EnemyCsvImporter.ImportDefaultCsv();
            CreateOrLoadAsset<BalanceParams>($"{DataFolder}/BalanceParams.asset");
            CreateOrLoadAsset<BuildEffectiveness>($"{DataFolder}/BuildEffectiveness.asset");

            CreateUpgrades();
            CreateLevelsAndWaves();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProjectFoundationSetup] Created initial ScriptableObject data assets.");
        }

        private static void CreateUpgrades()
        {
            string folder = $"{DataFolder}/Upgrades";
            EnsureDirectory(folder);

            CreateUpgrade($"{folder}/Upgrade_TowerLv2.asset", UpgradeType.TowerLv2, "Tower Lv2", 160, 1.50f, 2);
            CreateUpgrade($"{folder}/Upgrade_ResearchLv1.asset", UpgradeType.ResearchLv1, "Riset Lv1", 230, 1.55f, 3);
            CreateUpgrade($"{folder}/Upgrade_TowerLv3.asset", UpgradeType.TowerLv3, "Tower Lv3", 420, 1.48f, 4);
            CreateUpgrade($"{folder}/Upgrade_ResearchLv2.asset", UpgradeType.ResearchLv2, "Riset Lv2", 420, 1.34f, 5);
        }

        private static void CreateUpgrade(
            string path,
            UpgradeType type,
            string displayName,
            int cost,
            float multiplier,
            int recommendedLevel)
        {
            UpgradeConfig asset = CreateOrLoadAsset<UpgradeConfig>(path);
            asset.upgradeType = type;
            asset.displayName = displayName;
            asset.cost = cost;
            asset.effectMultiplier = multiplier;
            asset.recommendedLevel = recommendedLevel;
            EditorUtility.SetDirty(asset);
        }

        private static void CreateLevelsAndWaves()
        {
            string levelsFolder = $"{DataFolder}/Levels";
            string wavesFolder = $"{DataFolder}/Levels/Waves";
            EnsureDirectory(levelsFolder);
            EnsureDirectory(wavesFolder);

            EnemyStats scout = AssetDatabase.LoadAssetAtPath<EnemyStats>($"{DataFolder}/Enemies/Enemy_Scout.asset");
            EnemyStats carrier = AssetDatabase.LoadAssetAtPath<EnemyStats>($"{DataFolder}/Enemies/Enemy_Carrier.asset");
            EnemyStats drone = AssetDatabase.LoadAssetAtPath<EnemyStats>($"{DataFolder}/Enemies/Enemy_Drone.asset");

            var levelDefs = new[]
            {
                (level: 1, diff: "Easy", spm: 8f, s: 0.90f, c: 0.10f, d: 0.00f, waveBonus: 15, bossBonus: 0, hasBoss: false),
                (level: 2, diff: "Normal", spm: 10f, s: 0.80f, c: 0.10f, d: 0.10f, waveBonus: 20, bossBonus: 0, hasBoss: false),
                (level: 3, diff: "Normal+", spm: 12f, s: 0.73f, c: 0.12f, d: 0.15f, waveBonus: 25, bossBonus: 0, hasBoss: false),
                (level: 4, diff: "Hard", spm: 14f, s: 0.60f, c: 0.15f, d: 0.25f, waveBonus: 30, bossBonus: 120, hasBoss: true),
                (level: 5, diff: "Extreme", spm: 16f, s: 0.53f, c: 0.22f, d: 0.25f, waveBonus: 35, bossBonus: 250, hasBoss: true)
            };

            foreach (var def in levelDefs)
            {
                LevelConfig levelAsset = CreateOrLoadAsset<LevelConfig>($"{levelsFolder}/Level_{def.level}.asset");
                levelAsset.levelNumber = def.level;
                levelAsset.levelName = $"Level {def.level}";
                levelAsset.difficultyLabel = def.diff;
                levelAsset.spawnPerMinute = def.spm;
                levelAsset.scoutRatio = def.s;
                levelAsset.carrierRatio = def.c;
                levelAsset.droneRatio = def.d;
                levelAsset.waveBonus = def.waveBonus;
                levelAsset.bossBonus = def.bossBonus;
                levelAsset.hasBoss = def.hasBoss;
                levelAsset.waves = new List<WaveConfig>();

                for (int w = 1; w <= 3; w++)
                {
                    int globalWave = (def.level - 1) * 3 + w;
                    WaveConfig waveAsset = CreateOrLoadAsset<WaveConfig>($"{wavesFolder}/Wave_{globalWave:00}.asset");
                    waveAsset.globalWaveNumber = globalWave;
                    waveAsset.durationSeconds = 60f;
                    waveAsset.spawnPerMinute = def.spm;
                    waveAsset.hasBoss = (globalWave == 10 || globalWave == 15);
                    waveAsset.composition = new List<WaveSpawnWeight>
                    {
                        new WaveSpawnWeight { enemy = scout, ratio = def.s },
                        new WaveSpawnWeight { enemy = carrier, ratio = def.c },
                        new WaveSpawnWeight { enemy = drone, ratio = def.d }
                    };

                    EditorUtility.SetDirty(waveAsset);
                    levelAsset.waves.Add(waveAsset);
                }

                EditorUtility.SetDirty(levelAsset);
            }
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
