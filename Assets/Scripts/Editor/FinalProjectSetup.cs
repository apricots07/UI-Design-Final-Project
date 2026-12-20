using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// One-click setup for the final project (The Last Patient).
/// Tools ▸ The Last Patient ▸ Run Full Setup
///   1. Organizes folders and file names (Scenes, Scripts, Art/UI, Fonts, Prefabs, Audio).
///   2. Fixes import settings (UI images → Sprite, sensible Max Size).
///   3. Wires the Splash, MainMenu and Game scenes to the new scripts.
///   4. Sets the Build order: 0 Splash · 1 MainMenu · 2 Game.
/// Safe to run more than once. Removed files go to the OS trash (recoverable).
/// </summary>
public static class FinalProjectSetup
{
    private const string OldRoot = "Assets/Main Menu";

    private const string SplashScene = "Assets/Scenes/Splash.unity";
    private const string MainMenuScene = "Assets/Scenes/MainMenu.unity";
    private const string GameScene = "Assets/Scenes/Game.unity";

    private static readonly string[] OldScriptTypes =
    {
        "MainMenuSettingsOpener", "SettingsPanelController", "SettingsTabController",
        "PauseMenuController", "EndScreenController", "LoadingBarFill",
        "TitlePulseEffect", "UIButtonHoverEffect"
    };

    private static readonly List<string> Log = new List<string>();

    // ------------------------------------------------------------------ entry points

    [MenuItem("Tools/The Last Patient/Run Full Setup")]
    public static void RunAll()
    {
        if (!Application.isBatchMode &&
            !EditorUtility.DisplayDialog("The Last Patient – Setup",
                "This organizes folders, renames files and rewires the Splash, MainMenu and Game scenes.\n\n" +
                "Commit your work to Git first so you can compare.\n\nContinue?", "Run setup", "Cancel"))
            return;

        Log.Clear();
        if (!Application.isBatchMode) EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

        OrganizeProject();
        SetupSplashScene();
        SetupMainMenuScene();
        SetupGameScene();
        SetBuildOrder();
        CleanupOldFiles();
        FitBackground(SplashScene, "Background");
        FitBackground(MainMenuScene, "BackgroundImage");
        FitBackground(GameScene, "GameplayBG");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(SplashScene);

        string report = string.Join("\n", Log);
        File.WriteAllText("Logs/FinalProjectSetup.txt", report);
        Debug.Log("[Setup] Finished.\n" + report);

        if (!Application.isBatchMode)
            EditorUtility.DisplayDialog("The Last Patient – Setup", "Done! Press Play in the Splash scene.\n\nDetails: Logs/FinalProjectSetup.txt", "OK");
    }

    /// <summary>
    /// Responsive backgrounds: keep the image's aspect ratio and cover the whole screen
    /// (AspectRatioFitter, Envelope Parent) instead of stretching it on 4:3 or other ratios.
    /// </summary>
    [MenuItem("Tools/The Last Patient/Fix Background Aspect")]
    public static void FixBackgroundAspect()
    {
        if (!Application.isBatchMode) EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        string current = SceneManager.GetActiveScene().path;

        FitBackground(SplashScene, "Background");
        FitBackground(MainMenuScene, "BackgroundImage");
        FitBackground(GameScene, "GameplayBG");

        if (!string.IsNullOrEmpty(current)) EditorSceneManager.OpenScene(current);
        Debug.Log("[Setup] Backgrounds now keep their aspect ratio on every screen size.");
    }

    private static void FitBackground(string scenePath, string objectName)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        GameObject go = Find(scene, objectName);
        Image image = go != null ? go.GetComponent<Image>() : null;
        if (image == null || image.sprite == null)
        {
            Debug.LogWarning($"[Setup] Background '{objectName}' not found in {scenePath}");
            return;
        }

        var rect = (RectTransform)go.transform;
        Vector2 parentSize = ((RectTransform)rect.parent).rect.size;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = parentSize; // never 0 wide, so children keep valid positions
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;

        var fitter = GetOrAdd<AspectRatioFitter>(go);
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        image.preserveAspect = false;

        Save(scene);
    }

    /// <summary>Used from the command line: Unity -batchmode -executeMethod FinalProjectSetup.RunBatch</summary>
    public static void RunBatch()
    {
        try
        {
            RunAll();
            EditorApplication.Exit(0);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[Setup] FAILED: " + e);
            EditorApplication.Exit(1);
        }
    }

    // ------------------------------------------------------------------ 1. folders & names

    private static void OrganizeProject()
    {
        foreach (string folder in new[] { "Assets/Scenes", "Assets/Scripts", "Assets/Art", "Assets/Art/UI",
                     "Assets/Fonts", "Assets/Fonts/SpecialElite", "Assets/Fonts/IMFellEnglishSC",
                     "Assets/Prefabs", "Assets/Audio" })
            EnsureFolder(folder);

        // Unity template leftovers and duplicate scenes
        Trash("Assets/Scenes/SampleScene.unity");
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OldRoot + "/Scenes/MainMenu.unity") != null)
            Trash("Assets/Scenes/MainMenu.unity"); // old Week 9 copy, the real one is in Main Menu/Scenes
        Trash("Assets/Pause Menu.unity");           // pause lives in the Game scene
        Trash("Assets/TutorialInfo");
        Trash("Assets/Readme.asset");

        // Scenes
        Move(OldRoot + "/Scenes/Splash.unity", SplashScene);
        Move(OldRoot + "/Scenes/MainMenu.unity", MainMenuScene);
        Move(OldRoot + "/Scenes/Game.unity", GameScene);

        // Scripts (file name must match class name)
        if (AssetDatabase.IsValidFolder(OldRoot + "/Scripts"))
        {
            foreach (string guid in AssetDatabase.FindAssets("t:MonoScript", new[] { OldRoot + "/Scripts" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string file = Path.GetFileName(path);
                if (file == "Effect.cs") file = "QuitButtonEffect.cs";
                Move(path, "Assets/Scripts/" + file);
            }
        }

        // Images
        Move(OldRoot + "/Images/Back.jpeg", "Assets/Art/UI/UI_Background_MainMenu.jpeg");
        Move(OldRoot + "/Images/game screen.png", "Assets/Art/UI/UI_Background_Game.png");
        Move(OldRoot + "/Images/splash.png", "Assets/Art/UI/UI_Background_Splash.png");
        Move(OldRoot + "/Images/fill.png", "Assets/Art/UI/UI_Bar_LoadingFill.png");
        Move(OldRoot + "/Images/Vignette-PNG-Free-Image.png", "Assets/Art/UI/UI_Overlay_Vignette.png");

        // Fonts
        Move(OldRoot + "/Fonts/buttons/SpecialElite-Regular.ttf", "Assets/Fonts/SpecialElite/SpecialElite-Regular.ttf");
        Move(OldRoot + "/Fonts/buttons/SpecialElite-Regular SDF.asset", "Assets/Fonts/SpecialElite/SpecialElite_SDF.asset");
        Move(OldRoot + "/Fonts/buttons/LICENSE.txt", "Assets/Fonts/SpecialElite/LICENSE.txt");
        Move(OldRoot + "/Fonts/title/IMFellEnglishSC-Regular.ttf", "Assets/Fonts/IMFellEnglishSC/IMFellEnglishSC-Regular.ttf");
        Move(OldRoot + "/Fonts/title/IMFellEnglishSC-Regular SDF.asset", "Assets/Fonts/IMFellEnglishSC/IMFellEnglishSC_SDF.asset");
        Move(OldRoot + "/Fonts/title/IMFellEnglishSC-Regular SDF.mat", "Assets/Fonts/IMFellEnglishSC/IMFellEnglishSC_SDF_Custom.mat");
        Move(OldRoot + "/Fonts/title/OFL.txt", "Assets/Fonts/IMFellEnglishSC/OFL.txt");

        FixImportSettings();
        AssetDatabase.Refresh();
    }

    private static void FixImportSettings()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/UI" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;

            string name = Path.GetFileNameWithoutExtension(path);
            int maxSize = name.StartsWith("UI_Background") ? 2048
                : name.StartsWith("UI_Overlay") ? 1024
                : name.StartsWith("UI_Bar") ? 512
                : name.StartsWith("UI_Panel") ? 128
                : 256;

            // Keep the existing sprite mode (Multiple/Single): changing it breaks scene references.
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
            }
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = path.EndsWith(".png");
            importer.maxTextureSize = maxSize;
            if (name == "UI_Panel_Rounded") importer.spriteBorder = new Vector4(32, 32, 32, 32);
            importer.SaveAndReimport();
        }

        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) continue;

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = path.Contains("Music_") ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        Log.Add("Import settings: UI images set to Sprite (2D and UI) with sized Max Size; audio load types set.");
    }

    // ------------------------------------------------------------------ 2. Splash

    private static void SetupSplashScene()
    {
        Scene scene = EditorSceneManager.OpenScene(SplashScene, OpenSceneMode.Single);
        StripOldScripts(scene);

        Rename(scene, "BackGround", "Background");
        Rename(scene, "Blur", "BlurOverlay");

        GameObject logo = Find(scene, "GameLogo");
        GameObject bar = Find(scene, "LoadingBar");
        Image fill = FindChild(bar, "Fill")?.GetComponent<Image>();
        if (fill != null && fill.sprite == null)
            fill.sprite = Load<Sprite>("Assets/Art/UI/UI_Bar_LoadingFill.png"); // Filled images need a sprite

        // Loading text under the bar
        TMP_Text logoText = logo.GetComponent<TMP_Text>();
        GameObject loadingTextGo = FindChild(bar, "LoadingText") ?? CreateText("LoadingText", bar.transform, logoText, 32, TextAlignmentOptions.Center);
        SetRect(loadingTextGo, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0, -16), new Vector2(500, 50));
        loadingTextGo.GetComponent<TMP_Text>().text = "LOADING...";

        GameObject manager = FindOrCreateRoot(scene, "SplashManager");
        var splash = GetOrAdd<SplashController>(manager);
        SetRef(splash, "logo", logo.transform);
        SetRef(splash, "loadingBar", bar.transform);
        SetRef(splash, "loadingFill", fill);
        SetRef(splash, "loadingText", loadingTextGo.GetComponent<TMP_Text>());

        // Audio lives here and survives scene loads
        GameObject audioGo = FindOrCreateRoot(scene, "AudioManager");
        var audio = GetOrAdd<AudioManager>(audioGo);
        SetRef(audio, "musicClip", Load<AudioClip>("Assets/Audio/Music_Ambient_Hospital.wav"));
        SetRef(audio, "clickClip", Load<AudioClip>("Assets/Audio/SFX_UI_Click.wav"));
        SetRef(audio, "pickupClip", Load<AudioClip>("Assets/Audio/SFX_Game_Pickup.wav"));
        SetRef(audio, "loseLifeClip", Load<AudioClip>("Assets/Audio/SFX_Game_LoseLife.wav"));
        SetRef(audio, "winClip", Load<AudioClip>("Assets/Audio/SFX_Game_Win.wav"));
        SetRef(audio, "gameOverClip", Load<AudioClip>("Assets/Audio/SFX_Game_Over.wav"));

        Save(scene);
    }

    // ------------------------------------------------------------------ 3. Main Menu

    private static void SetupMainMenuScene()
    {
        Scene scene = EditorSceneManager.OpenScene(MainMenuScene, OpenSceneMode.Single);

        // Remember which objects the old settings opener hid, before removing it.
        var oldMenuElements = new List<GameObject>();
        foreach (MonoBehaviour mb in AllComponents<MonoBehaviour>(scene))
        {
            if (mb == null || mb.GetType().Name != "MainMenuSettingsOpener") continue;
            SerializedProperty list = new SerializedObject(mb).FindProperty("mainMenuElements");
            for (int i = 0; list != null && i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue is GameObject go) oldMenuElements.Add(go);
        }

        StripOldScripts(scene);
        RenameUnderParent(scene, "Canvas", "Image", "BackgroundImage");
        Rename(scene, "blur", "BlurOverlay");
        RenameButton(scene, "Settings", "SettingsButton");
        RenameButton(scene, "Quit", "QuitButton");
        RenameSettingsPanel(scene);

        GameObject title = Find(scene, "GameTitle");
        GetOrAdd<TitleBreathing>(title);

        SettingsMenu settings = SetupSettingsPanel(scene, closeWithEscape: true);

        GameObject manager = FindOrCreateRoot(scene, "MainMenuManager");
        var menu = GetOrAdd<MainMenuController>(manager);
        Button play = Find(scene, "PlayButton").GetComponent<Button>();
        Button settingsButton = Find(scene, "SettingsButton").GetComponent<Button>();
        Button quit = Find(scene, "QuitButton").GetComponent<Button>();
        SetRef(menu, "playButton", play);
        SetRef(menu, "settingsButton", settingsButton);
        SetRef(menu, "quitButton", quit);
        SetRef(menu, "settingsMenu", settings);

        if (oldMenuElements.Count == 0)
            oldMenuElements.AddRange(new[] { title, play.gameObject, settingsButton.gameObject, quit.gameObject });
        SetRefArray(menu, "menuElements", oldMenuElements.Cast<Object>().ToArray());

        AddPunchToAllButtons(scene);
        ClearAllPersistentListeners(scene);

        // Reusable styled button prefab
        if (Load<GameObject>("Assets/Prefabs/StyledButton.prefab") == null)
        {
            GameObject copy = Object.Instantiate(quit.gameObject);
            copy.name = "StyledButton";
            PrefabUtility.SaveAsPrefabAsset(copy, "Assets/Prefabs/StyledButton.prefab");
            Object.DestroyImmediate(copy);
            Log.Add("Created Prefabs/StyledButton.prefab");
        }

        Save(scene);
    }

    // ------------------------------------------------------------------ 4. Game

    private static void SetupGameScene()
    {
        Scene scene = EditorSceneManager.OpenScene(GameScene, OpenSceneMode.Single);
        StripOldScripts(scene);
        RenameSettingsPanel(scene);

        GameObject canvas = Find(scene, "Canvas");
        GameObject hudGo = Find(scene, "HUD");
        GameObject pausePanel = Find(scene, "PausePanel");
        GameObject endPanel = Find(scene, "EndPanel");

        // --- clear names
        GameObject resumeText = FindChild(Find(scene, "ResumeButton"), "resumetitle");
        if (resumeText) resumeText.name = "ResumeText";
        RenameChildButton(endPanel, "RetryButton", "RestartButton", "RestartText");
        RenameChildButton(endPanel, "MainMenuButton", "MainMenuButton", "MainMenuText");
        RenameChildButton(endPanel, "QuitButton", "QuitButton", "QuitText");

        TMP_Text titleFont = Find(scene, "PauseTitle").GetComponent<TMP_Text>();
        TMP_Text bodyFont = Find(scene, "ResumeText").GetComponent<TMP_Text>();

        // --- HUD
        GameObject crosshair = Find(scene, "Crosshair");
        if (crosshair) crosshair.SetActive(false);

        TMP_Text objective = Find(scene, "ObjectiveText").GetComponent<TMP_Text>();
        objective.text = "Find 15 patient files before the lights die.";

        TMP_Text hint = Find(scene, "InteractionPrompt").GetComponent<TMP_Text>();
        hint.text = "Click the patient files before they fade into the dark!";

        GameObject notification = Find(scene, "DocumentNotification");
        notification.SetActive(true);

        GameObject scoreGo = FindChild(hudGo, "ScoreText") ?? CreateText("ScoreText", hudGo.transform, bodyFont, 44, TextAlignmentOptions.Left);
        SetRect(scoreGo, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(50, -30), new Vector2(520, 70));

        GameObject timeGo = FindChild(hudGo, "TimeText") ?? CreateText("TimeText", hudGo.transform, titleFont, 64, TextAlignmentOptions.Center);
        SetRect(timeGo, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -15), new Vector2(300, 80));

        GameObject lives = FindChild(hudGo, "LivesContainer");
        if (lives == null)
        {
            lives = new GameObject("LivesContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            lives.transform.SetParent(hudGo.transform, false);
            var layout = lives.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 12;
            layout.childAlignment = TextAnchor.MiddleRight;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            for (int i = 1; i <= 3; i++)
            {
                var heart = new GameObject("LifeVial" + i, typeof(RectTransform), typeof(Image));
                heart.transform.SetParent(lives.transform, false);
                ((RectTransform)heart.transform).sizeDelta = new Vector2(52, 104);
                var image = heart.GetComponent<Image>();
                image.sprite = Load<Sprite>("Assets/Art/UI/UI_Icon_BloodVial.png");
                image.preserveAspect = true;
                image.raycastTarget = false;
            }
        }
        SetRect(lives, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-150, -30), new Vector2(240, 110));

        GameObject pauseButton = FindChild(hudGo, "PauseButton");
        if (pauseButton == null)
        {
            pauseButton = new GameObject("PauseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            pauseButton.transform.SetParent(hudGo.transform, false);
            pauseButton.GetComponent<Image>().sprite = Load<Sprite>("Assets/Art/UI/UI_Icon_Pause.png");
            pauseButton.GetComponent<Image>().preserveAspect = true;
        }
        SetRect(pauseButton, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -25), new Vector2(84, 84));

        // --- play area (behind the HUD) and damage flash (in front)
        GameObject playArea = FindChild(canvas, "PlayArea");
        if (playArea == null)
        {
            playArea = new GameObject("PlayArea", typeof(RectTransform), typeof(CanvasGroup));
            playArea.transform.SetParent(canvas.transform, false);
        }
        var playRect = (RectTransform)playArea.transform;
        playRect.anchorMin = Vector2.zero;
        playRect.anchorMax = Vector2.one;
        playRect.offsetMin = new Vector2(140, 160);
        playRect.offsetMax = new Vector2(-140, -260);

        GameObject flash = FindChild(canvas, "DamageFlash");
        if (flash == null)
        {
            flash = new GameObject("DamageFlash", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            flash.transform.SetParent(canvas.transform, false);
            var image = flash.GetComponent<Image>();
            image.sprite = Load<Sprite>("Assets/Art/UI/UI_Overlay_Vignette.png");
            image.color = new Color(0.75f, 0.05f, 0.05f, 1f);
            image.raycastTarget = false;
            var group = flash.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }
        var flashRect = (RectTransform)flash.transform;
        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.offsetMin = flashRect.offsetMax = Vector2.zero;

        // Order: background, play area, HUD, flash, then the panels on top
        GameObject background = Find(scene, "GameplayBG");
        background.transform.SetSiblingIndex(0);
        playArea.transform.SetSiblingIndex(1);
        hudGo.transform.SetSiblingIndex(2);
        flash.transform.SetSiblingIndex(3);

        // --- pickup prefab
        PatientFilePickup pickupPrefab = CreatePickupPrefab();

        // --- HUD component
        var hud = GetOrAdd<GameHUD>(hudGo);
        SetRef(hud, "scoreText", scoreGo.GetComponent<TMP_Text>());
        SetRef(hud, "timeText", timeGo.GetComponent<TMP_Text>());
        SetRef(hud, "livesContainer", lives.transform);
        SetRefArray(hud, "hearts", lives.GetComponentsInChildren<Image>(true).Cast<Object>().ToArray());
        SetRef(hud, "fullSprite", Load<Sprite>("Assets/Art/UI/UI_Icon_BloodVial.png"));
        SetRef(hud, "emptySprite", Load<Sprite>("Assets/Art/UI/UI_Icon_BloodVial_Empty.png"));
        SetRef(hud, "damageFlash", flash.GetComponent<CanvasGroup>());
        SetRef(hud, "notification", notification.transform);
        SetRef(hud, "notificationText", Find(scene, "DocumentNotificationText").GetComponent<TMP_Text>());
        SetRef(hud, "hintText", hint);

        // --- End screen (Game Over / Win)
        GameObject finalScore = FindChild(endPanel, "FinalScoreText") ?? CreateText("FinalScoreText", endPanel.transform, titleFont, 56, TextAlignmentOptions.Center);
        SetRect(finalScore, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(800, 70));
        finalScore.transform.SetSiblingIndex(2);

        var end = GetOrAdd<EndScreen>(endPanel);
        SetRef(end, "titleText", Find(scene, "EndTitle").GetComponent<TMP_Text>());
        SetRef(end, "descriptionText", Find(scene, "EndDescription").GetComponent<TMP_Text>());
        SetRef(end, "scoreText", finalScore.GetComponent<TMP_Text>());
        SetRef(end, "restartButton", FindChild(endPanel, "RestartButton").GetComponent<Button>());
        SetRef(end, "mainMenuButton", FindChild(endPanel, "MainMenuButton").GetComponent<Button>());
        SetRef(end, "quitButton", FindChild(endPanel, "QuitButton")?.GetComponent<Button>());

        // --- Settings + Pause
        SettingsMenu settings = SetupSettingsPanel(scene, closeWithEscape: false);
        GetOrAdd<PanelAnimator>(pausePanel);

        GameObject manager = FindOrCreateRoot(scene, "GameManager");
        var game = GetOrAdd<GameController>(manager);
        SetRef(game, "playArea", playArea.transform);
        SetRef(game, "pickupPrefab", pickupPrefab);
        SetRef(game, "hud", hud);
        SetRef(game, "endScreen", end);
        SetRef(game, "background", background.GetComponent<Image>());

        var pause = GetOrAdd<PauseMenu>(manager);
        SetRef(pause, "pausePanel", pausePanel.GetComponent<PanelAnimator>());
        SetRef(pause, "settingsMenu", settings);
        SetRef(pause, "pauseButton", pauseButton.GetComponent<Button>());
        SetRef(pause, "resumeButton", FindChild(pausePanel, "ResumeButton").GetComponent<Button>());
        SetRef(pause, "settingsButton", FindChild(pausePanel, "SettingsButton").GetComponent<Button>());
        SetRef(pause, "mainMenuButton", FindChild(pausePanel, "MainMenuButton").GetComponent<Button>());
        SetRef(pause, "gameController", game);

        AddPunchToAllButtons(scene);
        ClearAllPersistentListeners(scene);
        Save(scene);
    }

    private static PatientFilePickup CreatePickupPrefab()
    {
        const string path = "Assets/Prefabs/PatientFilePickup.prefab";
        var existing = Load<GameObject>(path);
        if (existing != null) return existing.GetComponent<PatientFilePickup>();

        var go = new GameObject("PatientFilePickup", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CanvasGroup), typeof(PatientFilePickup));
        ((RectTransform)go.transform).sizeDelta = new Vector2(150, 150);
        var image = go.GetComponent<Image>();
        image.sprite = Load<Sprite>("Assets/Art/UI/UI_Icon_PatientFile.png");
        image.preserveAspect = true;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        Log.Add("Created " + path);
        return prefab.GetComponent<PatientFilePickup>();
    }

    // ------------------------------------------------------------------ shared: settings panel

    private static void RenameSettingsPanel(Scene scene)
    {
        GameObject panel = Find(scene, "SettingsPanel");
        if (panel == null) return;
        RenameChild(panel, "Audio Button", "AudioTabButton");
        RenameChild(panel, "VideoButton", "VideoTabButton");
        RenameChild(panel, "GamePlayButton", "GameplayTabButton");
        RenameChild(panel, "CloseButton", "BackButton");
        RenameChild(panel, "CloseSettingsButton", "BackText");
    }

    private static SettingsMenu SetupSettingsPanel(Scene scene, bool closeWithEscape)
    {
        GameObject panel = Find(scene, "SettingsPanel");
        GetOrAdd<CanvasGroup>(panel);
        GetOrAdd<PanelAnimator>(panel);
        var settings = GetOrAdd<SettingsMenu>(panel);

        SetRef(settings, "audioTabButton", Comp<Button>(panel, "AudioTabButton"));
        SetRef(settings, "videoTabButton", Comp<Button>(panel, "VideoTabButton"));
        SetRef(settings, "gameplayTabButton", Comp<Button>(panel, "GameplayTabButton"));
        SetRef(settings, "audioPanel", FindChild(panel, "AudioPanel"));
        SetRef(settings, "videoPanel", FindChild(panel, "VideoPanel"));
        SetRef(settings, "gameplayPanel", FindChild(panel, "GamePlayPanel"));
        SetRef(settings, "tabSprite", Load<Sprite>("Assets/Art/UI/UI_Button_Tab.png"));
        SetRef(settings, "activeTabSprite", Load<Sprite>("Assets/Art/UI/UI_Button_Tab_Active.png"));

        SetRef(settings, "masterVolumeSlider", Comp<Slider>(panel, "MasterVolumeSlider"));
        SetRef(settings, "musicVolumeSlider", Comp<Slider>(panel, "MusicVolumeSlider"));
        SetRef(settings, "sfxVolumeSlider", Comp<Slider>(panel, "SFXVolumeSlider"));

        SetRef(settings, "resolutionDropdown", Comp<TMP_Dropdown>(panel, "ResolutionDropdown"));
        SetRef(settings, "displayModeDropdown", Comp<TMP_Dropdown>(panel, "DisplayModeDropdown"));
        SetRef(settings, "qualityDropdown", Comp<TMP_Dropdown>(panel, "GraphicsQualityDropdown"));
        SetRef(settings, "vSyncToggle", Comp<Toggle>(panel, "VSyncToggle"));
        SetRef(settings, "brightnessSlider", Comp<Slider>(panel, "BrightnessSlider"));

        SetRef(settings, "sensitivitySlider", Comp<Slider>(panel, "MouseSensitivitySlider"));
        SetRef(settings, "invertYToggle", Comp<Toggle>(panel, "InvertYAxisToggle"));
        SetRef(settings, "subtitlesToggle", Comp<Toggle>(panel, "SubtitlesToggle"));
        SetRef(settings, "promptsToggle", Comp<Toggle>(panel, "InteractionPromptsToggle"));

        SetRef(settings, "backButton", Comp<Button>(panel, "BackButton"));
        var so = new SerializedObject(settings);
        so.FindProperty("closeWithEscape").boolValue = closeWithEscape;
        so.ApplyModifiedPropertiesWithoutUndo();
        return settings;
    }

    // ------------------------------------------------------------------ 5. build order & cleanup

    private static void SetBuildOrder()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SplashScene, true),
            new EditorBuildSettingsScene(MainMenuScene, true),
            new EditorBuildSettingsScene(GameScene, true),
        };
        Log.Add("Build order: 0 Splash · 1 MainMenu · 2 Game");
    }

    private static void CleanupOldFiles()
    {
        foreach (string type in OldScriptTypes)
            Trash("Assets/Scripts/" + type + ".cs");
        Trash(OldRoot + "/Scripts/GameManager.prefab");

        DeleteFolderIfEmpty(OldRoot + "/Scripts");
        DeleteFolderIfEmpty(OldRoot + "/Scenes");
        DeleteFolderIfEmpty(OldRoot + "/Images");
        DeleteFolderIfEmpty(OldRoot + "/Fonts/buttons");
        DeleteFolderIfEmpty(OldRoot + "/Fonts/title");
        DeleteFolderIfEmpty(OldRoot + "/Fonts");
        DeleteFolderIfEmpty(OldRoot);
    }

    // ------------------------------------------------------------------ helpers: scene

    private static void StripOldScripts(Scene scene)
    {
        foreach (GameObject go in AllObjects(scene))
        {
            foreach (MonoBehaviour mb in go.GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                if (OldScriptTypes.Contains(mb.GetType().Name))
                {
                    Log.Add($"{scene.name}: removed old {mb.GetType().Name} from {go.name}");
                    Object.DestroyImmediate(mb);
                }
            }
            int missing = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            if (missing > 0) Log.Add($"{scene.name}: removed {missing} missing script(s) from {go.name}");
        }
    }

    private static void AddPunchToAllButtons(Scene scene)
    {
        foreach (Button button in AllComponents<Button>(scene))
            if (button.GetComponent<ButtonPunch>() == null)
                button.gameObject.AddComponent<ButtonPunch>();
    }

    /// <summary>All buttons are now wired from code, so the old Inspector OnClick entries are removed.</summary>
    private static void ClearAllPersistentListeners(Scene scene)
    {
        foreach (Button b in AllComponents<Button>(scene)) ClearEvent(b.onClick);
        foreach (Slider s in AllComponents<Slider>(scene)) ClearEvent(s.onValueChanged);
        foreach (Toggle t in AllComponents<Toggle>(scene)) ClearEvent(t.onValueChanged);
        foreach (TMP_Dropdown d in AllComponents<TMP_Dropdown>(scene)) ClearEvent(d.onValueChanged);
    }

    private static void ClearEvent(UnityEventBase unityEvent)
    {
        for (int i = unityEvent.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(unityEvent, i);
    }

    private static IEnumerable<GameObject> AllObjects(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                yield return t.gameObject;
    }

    private static IEnumerable<T> AllComponents<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (T c in root.GetComponentsInChildren<T>(true))
                yield return c;
    }

    private static GameObject Find(Scene scene, string name)
    {
        return AllObjects(scene).FirstOrDefault(go => go.name == name);
    }

    private static GameObject FindChild(GameObject parent, string name)
    {
        if (parent == null) return null;
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t != parent.transform && t.name == name) return t.gameObject;
        return null;
    }

    private static T Comp<T>(GameObject parent, string name) where T : Component
    {
        GameObject go = FindChild(parent, name);
        if (go == null) Log.Add($"WARNING: '{name}' not found under {parent.name}");
        return go != null ? go.GetComponent<T>() : null;
    }

    private static GameObject FindOrCreateRoot(Scene scene, string name)
    {
        GameObject go = scene.GetRootGameObjects().FirstOrDefault(r => r.name == name);
        if (go != null) return go;
        go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        return go;
    }

    private static void Rename(Scene scene, string from, string to)
    {
        GameObject go = Find(scene, from);
        if (go != null) go.name = to;
    }

    private static void RenameUnderParent(Scene scene, string parent, string from, string to)
    {
        GameObject p = Find(scene, parent);
        if (p == null) return;
        foreach (Transform child in p.transform)
            if (child.name == from) { child.name = to; return; }
    }

    private static void RenameButton(Scene scene, string from, string to)
    {
        GameObject go = AllObjects(scene).FirstOrDefault(g => g.name == from && g.GetComponent<Button>() != null);
        if (go != null) go.name = to;
    }

    private static void RenameChild(GameObject parent, string from, string to)
    {
        GameObject go = FindChild(parent, from);
        if (go != null) go.name = to;
    }

    private static void RenameChildButton(GameObject parent, string from, string to, string textName)
    {
        GameObject button = FindChild(parent, from);
        if (button == null) return;
        button.name = to;
        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null) text.gameObject.name = textName;
    }

    private static GameObject CreateText(string name, Transform parent, TMP_Text style, float size, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        if (style != null)
        {
            text.font = style.font;
            text.fontSharedMaterial = style.fontSharedMaterial;
            text.color = style.color;
        }
        text.fontSize = size;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.text = name;
        Log.Add("Created " + name);
        return go;
    }

    private static void SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    private static void SetRef(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        SerializedProperty prop = so.FindProperty(field);
        if (prop == null) { Log.Add($"WARNING: field {field} not found on {target}"); return; }
        if (value == null) Log.Add($"WARNING: {target.GetType().Name}.{field} is empty");
        prop.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetRefArray(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target);
        SerializedProperty prop = so.FindProperty(field);
        prop.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Save(Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Log.Add("Saved scene " + scene.path);
    }

    // ------------------------------------------------------------------ helpers: assets

    private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    private static void Move(string from, string to)
    {
        if (from == to) return;
        if (AssetDatabase.LoadMainAssetAtPath(from) == null && !AssetDatabase.IsValidFolder(from)) return;
        if (AssetDatabase.LoadMainAssetAtPath(to) != null) { Log.Add($"SKIP move, target exists: {to}"); return; }

        string error = AssetDatabase.MoveAsset(from, to);
        Log.Add(string.IsNullOrEmpty(error) ? $"Moved {from} → {to}" : $"ERROR moving {from}: {error}");
    }

    private static void Trash(string path)
    {
        if (AssetDatabase.LoadMainAssetAtPath(path) == null && !AssetDatabase.IsValidFolder(path)) return;
        if (AssetDatabase.MoveAssetToTrash(path)) Log.Add("Moved to trash: " + path);
    }

    private static void DeleteFolderIfEmpty(string path)
    {
        if (!AssetDatabase.IsValidFolder(path)) return;
        if (AssetDatabase.FindAssets("", new[] { path }).Length == 0 && AssetDatabase.GetSubFolders(path).Length == 0)
        {
            AssetDatabase.DeleteAsset(path);
            Log.Add("Removed empty folder " + path);
        }
    }
}
