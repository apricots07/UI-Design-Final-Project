using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings screen. Used in the Main Menu and in the Pause menu.
/// Audio tab: master / music / SFX volume. Video tab: resolution, display mode,
/// graphics quality, VSync, brightness. Gameplay tab: sensitivity and toggles.
/// Every value is saved in PlayerPrefs. Opens and closes with PanelAnimator.
/// </summary>
[RequireComponent(typeof(PanelAnimator))]
public class SettingsMenu : MonoBehaviour
{
    public const string BrightnessKey = "Brightness";
    public static event Action<float> BrightnessChanged;

    [Header("Tabs")]
    [SerializeField] private Button audioTabButton;
    [SerializeField] private Button videoTabButton;
    [SerializeField] private Button gameplayTabButton;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject gameplayPanel;
    [Tooltip("Background of a closed tab.")]
    [SerializeField] private Sprite tabSprite;
    [Tooltip("Background of the open tab.")]
    [SerializeField] private Sprite activeTabSprite;

    [Header("Audio")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Video")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown displayModeDropdown;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle vSyncToggle;
    [SerializeField] private Slider brightnessSlider;

    [Header("Gameplay")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Toggle invertYToggle;
    [SerializeField] private Toggle subtitlesToggle;
    [SerializeField] private Toggle promptsToggle;

    [Header("Back")]
    [SerializeField] private Button backButton;
    [Tooltip("Close with ESC. Turn off when another script (Pause) handles ESC.")]
    [SerializeField] private bool closeWithEscape = true;

    /// <summary>Called after the closing animation has finished.</summary>
    public event Action Closed;

    private PanelAnimator panelAnimator;
    private readonly List<Resolution> resolutions = new List<Resolution>();
    private bool initialized;

    public bool IsOpen => panelAnimator != null && panelAnimator.IsOpen;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (initialized) return;
        initialized = true;
        panelAnimator = GetComponent<PanelAnimator>();

        if (audioTabButton) audioTabButton.onClick.AddListener(() => ShowTab(audioPanel));
        if (videoTabButton) videoTabButton.onClick.AddListener(() => ShowTab(videoPanel));
        if (gameplayTabButton) gameplayTabButton.onClick.AddListener(() => ShowTab(gameplayPanel));
        if (backButton)
        {
            backButton.onClick.AddListener(Close);
            backButton.transform.SetAsLastSibling(); // keep it above the tab panels so it gets the click
        }

        SetupSlider(masterVolumeSlider, AudioManager.MasterVolumeKey, 1f, v => AudioListener.volume = v);
        SetupSlider(musicVolumeSlider, AudioManager.MusicVolumeKey, 0.6f, v =>
        {
            if (AudioManager.Instance) AudioManager.Instance.SetMusicVolume(v);
        });
        SetupSlider(sfxVolumeSlider, AudioManager.SfxVolumeKey, 0.8f, v =>
        {
            if (AudioManager.Instance) AudioManager.Instance.SetSfxVolume(v);
        });
        SetupSlider(brightnessSlider, BrightnessKey, 1f, v => BrightnessChanged?.Invoke(v));
        SetupSlider(sensitivitySlider, "MouseSensitivity", 0.5f, null);

        SetupToggle(vSyncToggle, "VSync", true, on => QualitySettings.vSyncCount = on ? 1 : 0);
        SetupToggle(invertYToggle, "InvertY", false, null);
        SetupToggle(subtitlesToggle, "Subtitles", true, null);
        SetupToggle(promptsToggle, "InteractionPrompts", true, null);

        SetupQualityDropdown();
        SetupDisplayModeDropdown();
        SetupResolutionDropdown();
    }

    private void Update()
    {
        if (closeWithEscape && IsOpen && InputHelper.EscapePressed())
            Close();
    }

    // ---------- Open / Close ----------

    public void Open()
    {
        Initialize();
        ShowTab(audioPanel);
        panelAnimator.Show();
    }

    public void Close()
    {
        PlayerPrefs.Save();
        panelAnimator.Hide(() => Closed?.Invoke());
    }

    public void HideImmediate()
    {
        Initialize();
        panelAnimator.HideImmediate();
    }

    private void ShowTab(GameObject panel)
    {
        if (panel == null) return;

        foreach (GameObject tab in new[] { audioPanel, videoPanel, gameplayPanel })
            if (tab != null) tab.SetActive(tab == panel);

        // The open tab gets the bright plate, the others the dark one.
        SetTabLook(audioTabButton, panel == audioPanel);
        SetTabLook(videoTabButton, panel == videoPanel);
        SetTabLook(gameplayTabButton, panel == gameplayPanel);

        // Small juice: the new tab fades in.
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        if (group == null) group = panel.AddComponent<CanvasGroup>();
        group.DOKill();
        group.alpha = 0f;
        group.DOFade(1f, 0.2f).SetUpdate(true);
    }

    private void SetTabLook(Button tabButton, bool active)
    {
        if (tabButton == null || tabSprite == null || activeTabSprite == null) return;
        if (tabButton.targetGraphic is Image image)
        {
            image.sprite = active ? activeTabSprite : tabSprite;
            image.type = Image.Type.Sliced;
        }
    }

    // ---------- Controls ----------

    private static void SetupSlider(Slider slider, string key, float defaultValue, Action<float> apply)
    {
        if (slider == null) return;

        float saved = PlayerPrefs.GetFloat(key, defaultValue);
        // Set the value before adding our listener, so the % labels update too.
        slider.value = Mathf.Lerp(slider.minValue, slider.maxValue, saved);
        apply?.Invoke(saved);

        slider.onValueChanged.AddListener(value =>
        {
            float normalized = Mathf.InverseLerp(slider.minValue, slider.maxValue, value);
            PlayerPrefs.SetFloat(key, normalized);
            apply?.Invoke(normalized);
        });
    }

    private static void SetupToggle(Toggle toggle, string key, bool defaultValue, Action<bool> apply)
    {
        if (toggle == null) return;

        bool saved = PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
        toggle.SetIsOnWithoutNotify(saved);
        apply?.Invoke(saved);

        toggle.onValueChanged.AddListener(isOn =>
        {
            PlayerPrefs.SetInt(key, isOn ? 1 : 0);
            apply?.Invoke(isOn);
        });
    }

    private void SetupQualityDropdown()
    {
        if (qualityDropdown == null) return;

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        qualityDropdown.RefreshShownValue();
        qualityDropdown.onValueChanged.AddListener(index =>
        {
            QualitySettings.SetQualityLevel(index, true);
            PlayerPrefs.SetInt("Quality", index);
        });
    }

    private void SetupDisplayModeDropdown()
    {
        if (displayModeDropdown == null) return;

        displayModeDropdown.ClearOptions();
        displayModeDropdown.AddOptions(new List<string> { "Fullscreen", "Borderless", "Windowed" });

        int current = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen ? 0
            : Screen.fullScreenMode == FullScreenMode.FullScreenWindow ? 1 : 2;
        displayModeDropdown.SetValueWithoutNotify(current);
        displayModeDropdown.RefreshShownValue();

        displayModeDropdown.onValueChanged.AddListener(index =>
        {
            Screen.fullScreenMode = index == 0 ? FullScreenMode.ExclusiveFullScreen
                : index == 1 ? FullScreenMode.FullScreenWindow
                : FullScreenMode.Windowed;
        });
    }

    private void SetupResolutionDropdown()
    {
        if (resolutionDropdown == null) return;

        resolutions.Clear();
        var labels = new List<string>();
        int currentIndex = 0;

        foreach (Resolution resolution in Screen.resolutions)
        {
            string label = resolution.width + " x " + resolution.height;
            if (labels.Contains(label)) continue;

            labels.Add(label);
            resolutions.Add(resolution);
            if (resolution.width == Screen.width && resolution.height == Screen.height)
                currentIndex = labels.Count - 1;
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(labels);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(index =>
        {
            Resolution r = resolutions[index];
            Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
        });
    }
}
