using System.IO;
using FortressOfNations.Data;
using FortressOfNations.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FortressOfNations.Editor
{
    /// <summary>
    /// Automates Phase 2 Visual Foundation: imports sprites, creates UITheme,
    /// builds EnemyWorldUI/FloatingCoinText/TowerCardUI prefabs, and lays out Gameplay.unity.
    /// </summary>
    public static class VisualFoundationSetup
    {
        private const string SpritesFolder = "Assets/_Project/Art/Sprites";
        private const string PrefabsFolder = "Assets/_Project/Prefabs";
        private const string ThemePath = "Assets/_Project/Data/UITheme.asset";
        private const string GameplayScenePath = "Assets/_Project/Scenes/Gameplay.unity";

        [MenuItem("Fortress of Nations/Setup/Run Full Phase 2 Visual Setup")]
        public static void RunFullPhase2Setup()
        {
            if (!File.Exists(GameplayScenePath))
            {
                ProjectFoundationSetup.RunFullPhase1Setup();
            }

            ConfigureSpriteImporters();
            AssignEnemySprites();
            UITheme theme = CreateOrLoadTheme();

            GameObject enemyWorldPrefab = BuildEnemyWorldUIPrefab(theme);
            GameObject floatingCoinPrefab = BuildFloatingCoinPrefab(theme);
            GameObject towerCardPrefab = BuildTowerCardPrefab(theme);

            BuildGameplaySceneLayout(theme, towerCardPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[VisualFoundationSetup] Phase 2 Visual Foundation complete!");
        }

        private static void ConfigureSpriteImporters()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesFolder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }

                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }

                if (dirty)
                {
                    importer.SaveAndReimport();
                }
            }
        }

        private static void AssignEnemySprites()
        {
            AssignSprite("Assets/_Project/Data/Enemies/Enemy_Scout.asset", $"{SpritesFolder}/Enemy_Scout.png");
            AssignSprite("Assets/_Project/Data/Enemies/Enemy_Carrier.asset", $"{SpritesFolder}/Enemy_Carrier.png");
            AssignSprite("Assets/_Project/Data/Enemies/Enemy_Drone.asset", $"{SpritesFolder}/Enemy_Drone.png");
        }

        private static void AssignSprite(string assetPath, string spritePath)
        {
            EnemyStats stats = AssetDatabase.LoadAssetAtPath<EnemyStats>(assetPath);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (stats != null && sprite != null)
            {
                stats.icon = sprite;
                EditorUtility.SetDirty(stats);
            }
        }

        private static UITheme CreateOrLoadTheme()
        {
            UITheme theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<UITheme>();
                AssetDatabase.CreateAsset(theme, ThemePath);
            }

            EditorUtility.SetDirty(theme);
            return theme;
        }

        private static GameObject BuildEnemyWorldUIPrefab(UITheme theme)
        {
            EnsureDirectory(PrefabsFolder);
            string path = $"{PrefabsFolder}/EnemyWorldUI.prefab";

            GameObject root = new GameObject("EnemyWorldUI");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 10;

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(180f, 52f);
            rootRect.localScale = Vector3.one * 0.01f;

            // Name
            TextMeshProUGUI nameTmp = CreateTMP(root.transform, "NameText", "Scout", 14, theme.textPrimary, TextAlignmentOptions.Center);
            RectTransform nameRect = nameTmp.rectTransform;
            nameRect.anchorMin = new Vector2(0f, 0.62f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.offsetMin = Vector2.zero;
            nameRect.offsetMax = Vector2.zero;

            // HP Background
            GameObject bgObj = new GameObject("HP_BG", typeof(RectTransform), typeof(Image));
            bgObj.transform.SetParent(root.transform, false);
            Image bgImg = bgObj.GetComponent<Image>();
            bgImg.color = theme.backgroundPanel;
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0.05f, 0.34f);
            bgRect.anchorMax = new Vector2(0.95f, 0.60f);
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // HP Fill
            GameObject fillObj = new GameObject("HP_Fill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(bgObj.transform, false);
            Image fillImg = fillObj.GetComponent<Image>();
            fillImg.color = theme.dangerHp;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 1f;
            RectTransform fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2f, 2f);
            fillRect.offsetMax = new Vector2(-2f, -2f);

            // Stats line
            TextMeshProUGUI statsTmp = CreateTMP(root.transform, "StatsText", "HP 60 | Arm 5% | Cost 14", 11, theme.textMuted, TextAlignmentOptions.Center);
            RectTransform statsRect = statsTmp.rectTransform;
            statsRect.anchorMin = new Vector2(0f, 0f);
            statsRect.anchorMax = new Vector2(1f, 0.32f);
            statsRect.offsetMin = Vector2.zero;
            statsRect.offsetMax = Vector2.zero;

            EnemyWorldUI worldUI = root.AddComponent<EnemyWorldUI>();
            SerializedObject so = new SerializedObject(worldUI);
            so.FindProperty("nameText").objectReferenceValue = nameTmp;
            so.FindProperty("statsText").objectReferenceValue = statsTmp;
            so.FindProperty("hpFillImage").objectReferenceValue = fillImg;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildFloatingCoinPrefab(UITheme theme)
        {
            EnsureDirectory(PrefabsFolder);
            string path = $"{PrefabsFolder}/FloatingCoinText.prefab";

            GameObject root = new GameObject("FloatingCoinText");
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 20;

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(120f, 40f);
            rootRect.localScale = Vector3.one * 0.012f;

            TextMeshProUGUI amountTmp = CreateTMP(root.transform, "AmountText", "+6", 24, theme.coinReward, TextAlignmentOptions.Center);
            amountTmp.fontStyle = FontStyles.Bold;
            RectTransform amountRect = amountTmp.rectTransform;
            amountRect.anchorMin = Vector2.zero;
            amountRect.anchorMax = Vector2.one;
            amountRect.offsetMin = Vector2.zero;
            amountRect.offsetMax = Vector2.zero;

            FloatingCoinText comp = root.AddComponent<FloatingCoinText>();
            SerializedObject so = new SerializedObject(comp);
            so.FindProperty("amountText").objectReferenceValue = amountTmp;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildTowerCardPrefab(UITheme theme)
        {
            EnsureDirectory(PrefabsFolder);
            string path = $"{PrefabsFolder}/TowerCardUI.prefab";

            GameObject root = new GameObject("TowerCardUI", typeof(RectTransform), typeof(Image), typeof(Button), typeof(UIButtonFeedback));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(210f, 110f);

            Image bg = root.GetComponent<Image>();
            bg.color = theme.panelSurface;

            Button btn = root.GetComponent<Button>();
            ConfigureButtonColors(btn, theme);

            // Icon
            GameObject iconObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconObj.transform.SetParent(root.transform, false);
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.05f, 0.25f);
            iconRect.anchorMax = new Vector2(0.32f, 0.88f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
            Image iconImg = iconObj.GetComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesFolder}/Tower_Sentinel.png");

            // Name & Level
            TextMeshProUGUI nameTmp = CreateTMP(root.transform, "NameText", "Sentinel", 16, theme.textPrimary, TextAlignmentOptions.Left);
            nameTmp.fontStyle = FontStyles.Bold;
            nameTmp.rectTransform.anchorMin = new Vector2(0.36f, 0.68f);
            nameTmp.rectTransform.anchorMax = new Vector2(0.75f, 0.94f);
            nameTmp.rectTransform.offsetMin = Vector2.zero;
            nameTmp.rectTransform.offsetMax = Vector2.zero;

            TextMeshProUGUI lvlTmp = CreateTMP(root.transform, "LevelText", "Lv.1", 14, theme.playerDefense, TextAlignmentOptions.Right);
            lvlTmp.rectTransform.anchorMin = new Vector2(0.75f, 0.68f);
            lvlTmp.rectTransform.anchorMax = new Vector2(0.95f, 0.94f);
            lvlTmp.rectTransform.offsetMin = Vector2.zero;
            lvlTmp.rectTransform.offsetMax = Vector2.zero;

            // Stats
            TextMeshProUGUI statsTmp = CreateTMP(root.transform, "StatsText", "DMG 15 | RNG 4.5 | CD 1s", 11, theme.textMuted, TextAlignmentOptions.Left);
            statsTmp.rectTransform.anchorMin = new Vector2(0.36f, 0.34f);
            statsTmp.rectTransform.anchorMax = new Vector2(0.95f, 0.66f);
            statsTmp.rectTransform.offsetMin = Vector2.zero;
            statsTmp.rectTransform.offsetMax = Vector2.zero;

            // Cost
            TextMeshProUGUI costTmp = CreateTMP(root.transform, "CostText", "80 C", 15, theme.coinReward, TextAlignmentOptions.Left);
            costTmp.fontStyle = FontStyles.Bold;
            costTmp.rectTransform.anchorMin = new Vector2(0.36f, 0.06f);
            costTmp.rectTransform.anchorMax = new Vector2(0.95f, 0.32f);
            costTmp.rectTransform.offsetMin = Vector2.zero;
            costTmp.rectTransform.offsetMax = Vector2.zero;

            TowerCardUI card = root.AddComponent<TowerCardUI>();
            SerializedObject so = new SerializedObject(card);
            so.FindProperty("iconImage").objectReferenceValue = iconImg;
            so.FindProperty("nameText").objectReferenceValue = nameTmp;
            so.FindProperty("levelText").objectReferenceValue = lvlTmp;
            so.FindProperty("statsText").objectReferenceValue = statsTmp;
            so.FindProperty("costText").objectReferenceValue = costTmp;
            so.FindProperty("actionButton").objectReferenceValue = btn;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void BuildGameplaySceneLayout(UITheme theme, GameObject towerCardPrefab)
        {
            Scene scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);

            // Clear old layout if re-running
            string[] generatedRoots = { "Battlefield", "GameplayCanvas", "EventSystem" };
            foreach (string rootName in generatedRoots)
            {
                GameObject existing = GameObject.Find(rootName);
                if (existing != null) Object.DestroyImmediate(existing);
            }

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 5.4f;
                cam.backgroundColor = theme.backgroundPanel;
                cam.clearFlags = CameraClearFlags.SolidColor;
            }

            // Battlefield Root
            GameObject battlefield = new GameObject("Battlefield");
            CreateSpriteObject("Fortress", battlefield.transform, new Vector3(-7.6f, -0.6f, 0f), Vector3.one * 1.1f, $"{SpritesFolder}/Fortress.png", 2);
            GameObject groundLane = CreateSpriteObject("GroundLane", battlefield.transform, new Vector3(0.5f, -1.3f, 0f), new Vector3(7.2f, 1.0f, 1f), $"{SpritesFolder}/LaneGround.png", 0);
            CreatePoint("SpawnPoint_Ground", groundLane.transform, new Vector3(8.5f, -1.3f, 0f));
            CreatePoint("FortressTarget_Ground", groundLane.transform, new Vector3(-6.4f, -1.3f, 0f));

            GameObject airLane = new GameObject("AirLane");
            airLane.transform.SetParent(battlefield.transform);
            CreatePoint("SpawnPoint_Air", airLane.transform, new Vector3(8.5f, 1.7f, 0f));
            CreatePoint("FortressTarget_Air", airLane.transform, new Vector3(-6.4f, 1.7f, 0f));

            GameObject slotsRoot = new GameObject("TowerSlots");
            slotsRoot.transform.SetParent(battlefield.transform);
            float[] slotXs = { -4.5f, -2.5f, -0.5f, 1.5f, 3.5f };
            for (int i = 0; i < slotXs.Length; i++)
            {
                CreateSpriteObject($"TowerSlot_{i + 1}", slotsRoot.transform, new Vector3(slotXs[i], -2.65f, 0f), Vector3.one * 0.85f, $"{SpritesFolder}/TowerSlot.png", 1);
            }

            // Gameplay Canvas (1920x1080)
            GameObject canvasObj = new GameObject("GameplayCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Top Bar
            GameObject topBar = CreatePanel("TopBar", canvasObj.transform, theme.panelSurface, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -90f), Vector2.zero);
            GameObject coinIcon = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            coinIcon.transform.SetParent(topBar.transform, false);
            Image coinImg = coinIcon.GetComponent<Image>();
            coinImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesFolder}/CoinIcon.png");
            coinImg.preserveAspect = true;
            RectTransform coinIconRect = coinIcon.GetComponent<RectTransform>();
            coinIconRect.anchorMin = new Vector2(0f, 0.5f);
            coinIconRect.anchorMax = new Vector2(0f, 0.5f);
            coinIconRect.anchoredPosition = new Vector2(56f, 0f);
            coinIconRect.sizeDelta = new Vector2(48f, 48f);

            TextMeshProUGUI coinText = CreateTMP(topBar.transform, "CoinText", "0", 30, theme.coinReward, TextAlignmentOptions.Left);
            coinText.fontStyle = FontStyles.Bold;
            coinText.rectTransform.anchorMin = new Vector2(0f, 0f);
            coinText.rectTransform.anchorMax = new Vector2(0f, 1f);
            coinText.rectTransform.anchoredPosition = new Vector2(165f, 0f);
            coinText.rectTransform.sizeDelta = new Vector2(160f, 0f);

            TextMeshProUGUI waveText = CreateTMP(topBar.transform, "WaveText", "Wave 1/3", 30, theme.textPrimary, TextAlignmentOptions.Center);
            waveText.fontStyle = FontStyles.Bold;
            waveText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            waveText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            waveText.rectTransform.sizeDelta = new Vector2(300f, 0f);

            CreateUIButton("PauseButton", topBar.transform, "Pause", theme, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-100f, 0f), new Vector2(140f, 54f));
            CreateUIButton("DevPanelButton", topBar.transform, "Dev Data", theme, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-260f, 0f), new Vector2(140f, 54f));

            // Bottom Bar
            GameObject bottomBar = CreatePanel("BottomBar", canvasObj.transform, theme.panelSurface, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 160f));
            GameObject cardsContainer = new GameObject("TowerCardsContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cardsContainer.transform.SetParent(bottomBar.transform, false);
            RectTransform cardsRect = cardsContainer.GetComponent<RectTransform>();
            cardsRect.anchorMin = new Vector2(0.02f, 0.1f);
            cardsRect.anchorMax = new Vector2(0.62f, 0.9f);
            cardsRect.offsetMin = Vector2.zero;
            cardsRect.offsetMax = Vector2.zero;
            HorizontalLayoutGroup hlg = cardsContainer.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childAlignment = TextAnchor.MiddleLeft;

            string[] towerNames = { "Sentinel", "Air Defense", "Artillery", "EMP", "Rail Sniper" };
            string[] towerSprites = { "Tower_Sentinel.png", "Tower_AirDefense.png", "Tower_Artillery.png", "Tower_EMP.png", "Tower_RailSniper.png" };
            for (int i = 0; i < towerNames.Length; i++)
            {
                GameObject cardObj = (GameObject)PrefabUtility.InstantiatePrefab(towerCardPrefab, cardsContainer.transform);
                cardObj.name = $"TowerCard_{towerNames[i].Replace(" ", "")}";
                Transform nameT = cardObj.transform.Find("NameText");
                if (nameT != null) nameT.GetComponent<TextMeshProUGUI>().text = towerNames[i];
                Transform iconT = cardObj.transform.Find("Icon");
                if (iconT != null) iconT.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesFolder}/{towerSprites[i]}");
            }

            // Upgrade Controls Container
            GameObject upgradePanel = new GameObject("UpgradeControlsPanel", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            upgradePanel.transform.SetParent(bottomBar.transform, false);
            RectTransform upgRect = upgradePanel.GetComponent<RectTransform>();
            upgRect.anchorMin = new Vector2(0.64f, 0.15f);
            upgRect.anchorMax = new Vector2(0.98f, 0.85f);
            upgRect.offsetMin = Vector2.zero;
            upgRect.offsetMax = Vector2.zero;
            HorizontalLayoutGroup upgHlg = upgradePanel.GetComponent<HorizontalLayoutGroup>();
            upgHlg.spacing = 10f;
            upgHlg.childControlWidth = true;
            upgHlg.childControlHeight = true;

            string[] upgrades = { "Tower Lv2\n(160)", "Riset Lv1\n(230)", "Tower Lv3\n(420)", "Riset Lv2\n(420)" };
            foreach (string upg in upgrades)
            {
                CreateUIButton($"Btn_{upg.Split('\n')[0].Replace(" ", "")}", upgradePanel.transform, upg, theme, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(140f, 90f));
            }

            // EventSystem with InputSystemUIInputModule
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<EventSystem>().firstSelectedGameObject = null;

            EditorSceneManager.SaveScene(scene, GameplayScenePath);
        }

        private static GameObject CreateSpriteObject(string name, Transform parent, Vector3 pos, Vector3 scale, string spritePath, int sortingOrder)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = pos;
            obj.transform.localScale = scale;
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sortingOrder = sortingOrder;
            return obj;
        }

        private static void CreatePoint(string name, Transform parent, Vector3 worldPos)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, true);
            obj.transform.position = worldPos;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            obj.GetComponent<Image>().color = color;
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return obj;
        }

        private static Button CreateUIButton(string name, Transform parent, string label, UITheme theme, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(UIButtonFeedback));
            obj.transform.SetParent(parent, false);
            obj.GetComponent<Image>().color = Color.white;
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            Button btn = obj.GetComponent<Button>();
            ConfigureButtonColors(btn, theme);

            TextMeshProUGUI txt = CreateTMP(obj.transform, "Label", label, 18, theme.textPrimary, TextAlignmentOptions.Center);
            txt.rectTransform.anchorMin = Vector2.zero;
            txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;

            return btn;
        }

        private static void ConfigureButtonColors(Button btn, UITheme theme)
        {
            ColorBlock cb = btn.colors;
            cb.normalColor = theme.buttonNormal;
            cb.highlightedColor = theme.buttonHover;
            cb.pressedColor = theme.buttonPressed;
            cb.selectedColor = theme.buttonHover;
            cb.disabledColor = theme.buttonDisabled;
            btn.colors = cb;
        }

        private static TextMeshProUGUI CreateTMP(Transform parent, string name, string text, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            return tmp;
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
