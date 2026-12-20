using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pause screen: opens with ESC or the HUD pause button and stops the game
/// (Time.timeScale = 0). Resume, Settings and Main Menu options.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private PanelAnimator pausePanel;
    [SerializeField] private SettingsMenu settingsMenu;

    [Header("Buttons")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;

    [SerializeField] private GameController gameController;
    [SerializeField] private string menuScene = "MainMenu";

    public bool IsPaused { get; private set; }

    private void Start()
    {
        pausePanel.HideImmediate();
        if (settingsMenu != null)
        {
            settingsMenu.HideImmediate();
            settingsMenu.Closed += OnSettingsClosed;
        }

        if (pauseButton) pauseButton.onClick.AddListener(Pause);
        if (resumeButton) resumeButton.onClick.AddListener(Resume);
        if (settingsButton) settingsButton.onClick.AddListener(OpenSettings);
        if (mainMenuButton) mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private void OnDestroy()
    {
        if (settingsMenu != null) settingsMenu.Closed -= OnSettingsClosed;
    }

    private void Update()
    {
        if (!InputHelper.EscapePressed()) return;
        if (gameController != null && gameController.IsGameOver) return;

        if (settingsMenu != null && settingsMenu.IsOpen) settingsMenu.Close();
        else if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (IsPaused || (gameController != null && gameController.IsGameOver)) return;

        IsPaused = true;
        Time.timeScale = 0f;
        if (gameController != null) gameController.SetPlayAreaActive(false);
        if (pauseButton) pauseButton.interactable = false;
        pausePanel.Show();
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.Hide();
        if (gameController != null) gameController.SetPlayAreaActive(true);
        if (pauseButton) pauseButton.interactable = true;
    }

    private void OpenSettings()
    {
        if (settingsMenu == null) return;
        pausePanel.Hide(() => settingsMenu.Open());
    }

    private void OnSettingsClosed()
    {
        if (IsPaused) pausePanel.Show();
    }

    private void GoToMainMenu()
    {
        SceneFader.LoadScene(menuScene);
    }
}
