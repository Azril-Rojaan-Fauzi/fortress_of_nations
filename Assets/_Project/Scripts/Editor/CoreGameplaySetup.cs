using System.Collections.Generic;
using System.IO;
using FortressOfNations.Core;
using FortressOfNations.Data;
using FortressOfNations.Economy;
using FortressOfNations.Enemies;
using FortressOfNations.UI;
using FortressOfNations.Waves;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FortressOfNations.Editor
{
    /// <summary>
    /// Automates Phase 3 Core Gameplay setup: creates Enemy.prefab and wires
    /// GameManager, CoinManager, EnemyManager, WaveManager, and GameplayHUD in Gameplay.unity.
    /// </summary>
    public static class CoreGameplaySetup
    {
        private const string GameplayScenePath = "Assets/_Project/Scenes/Gameplay.unity";
        private const string PrefabsFolder = "Assets/_Project/Prefabs";
        private const string DataFolder = "Assets/_Project/Data";

        [MenuItem("Fortress of Nations/Setup/Run Phase 3 Core Gameplay Setup")]
        public static void RunPhase3Setup()
        {
            if (!File.Exists($"{PrefabsFolder}/EnemyWorldUI.prefab") || !File.Exists(GameplayScenePath))
            {
                VisualFoundationSetup.RunFullPhase2Setup();
            }

            GameObject enemyPrefab = BuildEnemyPrefab();
            WireGameplayScene(enemyPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CoreGameplaySetup] Phase 3 Core Gameplay setup complete!");
        }

        private static GameObject BuildEnemyPrefab()
        {
            string path = $"{PrefabsFolder}/Enemy.prefab";
            GameObject root = new GameObject("Enemy");

            SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Sprites/Enemy_Scout.png");
            sr.sortingOrder = 5;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.useFullKinematicContacts = true;

            BoxCollider2D col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.0f, 1.0f);
            col.isTrigger = true;

            GameObject worldUIPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsFolder}/EnemyWorldUI.prefab");
            EnemyWorldUI worldUIInstance = null;
            if (worldUIPrefab != null)
            {
                GameObject uiObj = (GameObject)PrefabUtility.InstantiatePrefab(worldUIPrefab, root.transform);
                uiObj.transform.localPosition = new Vector3(0f, 0.85f, 0f);
                worldUIInstance = uiObj.GetComponent<EnemyWorldUI>();
            }

            EnemyHealth health = root.AddComponent<EnemyHealth>();
            SerializedObject healthSo = new SerializedObject(health);
            healthSo.FindProperty("worldUI").objectReferenceValue = worldUIInstance;
            healthSo.ApplyModifiedPropertiesWithoutUndo();

            EnemyController controller = root.AddComponent<EnemyController>();
            SerializedObject ctrlSo = new SerializedObject(controller);
            ctrlSo.FindProperty("spriteRenderer").objectReferenceValue = sr;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void WireGameplayScene(GameObject enemyPrefab)
        {
            Scene scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
            UITheme theme = AssetDatabase.LoadAssetAtPath<UITheme>($"{DataFolder}/UITheme.asset");
            BalanceParams balanceParams = AssetDatabase.LoadAssetAtPath<BalanceParams>($"{DataFolder}/BalanceParams.asset");

            GameObject existingSystems = GameObject.Find("Systems");
            if (existingSystems != null) Object.DestroyImmediate(existingSystems);

            GameObject systems = new GameObject("Systems");

            CoinManager coinManager = systems.AddComponent<CoinManager>();
            GameManager gameManager = systems.AddComponent<GameManager>();
            EnemyManager enemyManager = systems.AddComponent<EnemyManager>();
            WaveManager waveManager = systems.AddComponent<WaveManager>();

            // Configure GameManager
            SerializedObject gmSo = new SerializedObject(gameManager);
            gmSo.FindProperty("balanceParams").objectReferenceValue = balanceParams;
            gmSo.FindProperty("coinManager").objectReferenceValue = coinManager;
            gmSo.ApplyModifiedPropertiesWithoutUndo();

            // Configure EnemyManager
            SerializedObject emSo = new SerializedObject(enemyManager);
            emSo.FindProperty("enemyPrefab").objectReferenceValue = enemyPrefab.GetComponent<EnemyController>();
            GameObject floatingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsFolder}/FloatingCoinText.prefab");
            if (floatingPrefab != null)
            {
                emSo.FindProperty("floatingCoinPrefab").objectReferenceValue = floatingPrefab.GetComponent<FloatingCoinText>();
            }
            emSo.FindProperty("groundSpawnPoint").objectReferenceValue = FindTransform("SpawnPoint_Ground");
            emSo.FindProperty("groundFortressTarget").objectReferenceValue = FindTransform("FortressTarget_Ground");
            emSo.FindProperty("airSpawnPoint").objectReferenceValue = FindTransform("SpawnPoint_Air");
            emSo.FindProperty("airFortressTarget").objectReferenceValue = FindTransform("FortressTarget_Air");
            emSo.FindProperty("gameManager").objectReferenceValue = gameManager;
            emSo.FindProperty("coinManager").objectReferenceValue = coinManager;
            emSo.ApplyModifiedPropertiesWithoutUndo();

            // Configure WaveManager with Levels 1-5
            SerializedObject wmSo = new SerializedObject(waveManager);
            SerializedProperty levelsProp = wmSo.FindProperty("levels");
            levelsProp.ClearArray();
            for (int i = 1; i <= 5; i++)
            {
                LevelConfig lvl = AssetDatabase.LoadAssetAtPath<LevelConfig>($"{DataFolder}/Levels/Level_{i}.asset");
                if (lvl != null)
                {
                    levelsProp.InsertArrayElementAtIndex(levelsProp.arraySize);
                    levelsProp.GetArrayElementAtIndex(levelsProp.arraySize - 1).objectReferenceValue = lvl;
                }
            }
            wmSo.FindProperty("gameManager").objectReferenceValue = gameManager;
            wmSo.FindProperty("enemyManager").objectReferenceValue = enemyManager;
            wmSo.FindProperty("coinManager").objectReferenceValue = coinManager;
            wmSo.ApplyModifiedPropertiesWithoutUndo();

            // Wire GameplayHUD on GameplayCanvas
            GameObject canvasObj = GameObject.Find("GameplayCanvas");
            if (canvasObj != null)
            {
                GameplayHUD hud = canvasObj.GetComponent<GameplayHUD>();
                if (hud == null) hud = canvasObj.AddComponent<GameplayHUD>();

                Transform topBar = canvasObj.transform.Find("TopBar");
                TextMeshProUGUI coinText = topBar != null && topBar.Find("CoinText") != null ? topBar.Find("CoinText").GetComponent<TextMeshProUGUI>() : null;
                TextMeshProUGUI waveText = topBar != null && topBar.Find("WaveText") != null ? topBar.Find("WaveText").GetComponent<TextMeshProUGUI>() : null;

                TextMeshProUGUI fortressHpText = EnsureHudText(topBar, "FortressHpText", "Fortress: 200/200", 22, theme != null ? theme.playerDefense : Color.cyan, new Vector2(0.28f, 0.5f), Vector2.zero, new Vector2(260f, 40f));
                TextMeshProUGUI bonusText = EnsureHudText(canvasObj.transform, "BonusNotificationText", "Wave Bonus +15 Coin!", 34, theme != null ? theme.coinReward : Color.yellow, new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(520f, 60f));
                bonusText.fontStyle = FontStyles.Bold;
                bonusText.gameObject.SetActive(false);

                Button modeBtn = EnsureHudButton(topBar, "TestingModeButton", "Mode: Defense", theme, new Vector2(0.72f, 0.5f), Vector2.zero, new Vector2(180f, 50f));
                Button resetBtn = EnsureHudButton(topBar, "ResetDemoButton", "Reset Demo", theme, new Vector2(0.83f, 0.5f), Vector2.zero, new Vector2(140f, 50f));

                SerializedObject hudSo = new SerializedObject(hud);
                hudSo.FindProperty("coinText").objectReferenceValue = coinText;
                hudSo.FindProperty("waveText").objectReferenceValue = waveText;
                hudSo.FindProperty("fortressHpText").objectReferenceValue = fortressHpText;
                hudSo.FindProperty("bonusNotificationText").objectReferenceValue = bonusText;
                hudSo.FindProperty("modeLabelText").objectReferenceValue = modeBtn != null ? modeBtn.GetComponentInChildren<TextMeshProUGUI>() : null;
                hudSo.FindProperty("toggleModeButton").objectReferenceValue = modeBtn;
                hudSo.FindProperty("resetDemoButton").objectReferenceValue = resetBtn;
                hudSo.FindProperty("gameManager").objectReferenceValue = gameManager;
                hudSo.FindProperty("coinManager").objectReferenceValue = coinManager;
                hudSo.FindProperty("waveManager").objectReferenceValue = waveManager;
                hudSo.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.SaveScene(scene, GameplayScenePath);
        }

        private static Transform FindTransform(string name)
        {
            GameObject go = GameObject.Find(name);
            return go != null ? go.transform : null;
        }

        private static TextMeshProUGUI EnsureHudText(Transform parent, string name, string text, float size, Color color, Vector2 anchor, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            if (parent == null) return null;
            Transform existing = parent.Find(name);
            if (existing != null) return existing.GetComponent<TextMeshProUGUI>();

            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static Button EnsureHudButton(Transform parent, string name, string label, UITheme theme, Vector2 anchor, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            if (parent == null) return null;
            Transform existing = parent.Find(name);
            if (existing != null) return existing.GetComponent<Button>();

            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(UIButtonFeedback));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            Button btn = obj.GetComponent<Button>();
            if (theme != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = theme.buttonNormal;
                cb.highlightedColor = theme.buttonHover;
                cb.pressedColor = theme.buttonPressed;
                cb.disabledColor = theme.buttonDisabled;
                btn.colors = cb;
            }

            EnsureHudText(obj.transform, "Label", label, 16, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, sizeDelta);
            return btn;
        }
    }
}
