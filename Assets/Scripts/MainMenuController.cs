using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main Menu: Play, Settings and Quit, plus an entrance animation
/// where the buttons slide in one after another (DOAnchorPos).
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings")]
    [SerializeField] private SettingsMenu settingsMenu;

    [Tooltip("Hidden while the Settings panel is open (title, buttons).")]
    [SerializeField] private GameObject[] menuElements;

    [Header("Entrance Animation")]
    [SerializeField] private float slideDistance = 500f;
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private float stagger = 0.12f;

    [SerializeField] private string gameScene = "Game";

    private void Start()
    {
        Time.timeScale = 1f;

        playButton.onClick.AddListener(Play);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(Quit);

        if (settingsMenu != null)
        {
            settingsMenu.HideImmediate();
            settingsMenu.Closed += OnSettingsClosed;
        }

        PlayEntrance();
    }

    private void OnDestroy()
    {
        if (settingsMenu != null) settingsMenu.Closed -= OnSettingsClosed;
    }

    private void PlayEntrance()
    {
        Button[] buttons = { playButton, settingsButton, quitButton };
        for (int i = 0; i < buttons.Length; i++)
        {
            var rect = (RectTransform)buttons[i].transform;
            Vector2 target = rect.anchoredPosition;
            rect.anchoredPosition = target + Vector2.left * slideDistance;
            rect.DOAnchorPos(target, slideDuration)
                .SetEase(Ease.OutCubic)
                .SetDelay(0.15f + i * stagger);
        }
    }

    public void Play()
    {
        SceneFader.LoadScene(gameScene);
    }

    public void OpenSettings()
    {
        if (settingsMenu == null) return;
        SetMenuVisible(false);
        settingsMenu.Open();
    }

    private void OnSettingsClosed()
    {
        SetMenuVisible(true);
    }

    private void SetMenuVisible(bool visible)
    {
        if (menuElements == null) return;
        foreach (GameObject element in menuElements)
            if (element != null) element.SetActive(visible);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
