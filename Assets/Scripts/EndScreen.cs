using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Game Over / Win screen. Shows the result and the score with an entrance
/// animation: the panel scales + fades in, the title punches and the score
/// counts up (DOTween.To). Restart, Main Menu and Quit buttons.
/// </summary>
[RequireComponent(typeof(PanelAnimator))]
public class EndScreen : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    [Header("Colours")]
    [SerializeField] private Color winColor = new Color(1f, 0.97f, 0.86f);
    [SerializeField] private Color loseColor = new Color(0.75f, 0.1f, 0.08f);

    [SerializeField] private string gameScene = "Game";
    [SerializeField] private string menuScene = "MainMenu";

    private PanelAnimator panelAnimator;

    private void Awake()
    {
        panelAnimator = GetComponent<PanelAnimator>();
        panelAnimator.HideImmediate();

        if (restartButton) restartButton.onClick.AddListener(() => SceneFader.LoadScene(gameScene));
        if (mainMenuButton) mainMenuButton.onClick.AddListener(() => SceneFader.LoadScene(menuScene));
        if (quitButton) quitButton.onClick.AddListener(Quit);
    }

    public void Show(bool won, string reason, int files, int targetFiles, int finalScore)
    {
        titleText.text = won ? "YOU SURVIVED" : "GAME OVER";
        titleText.color = won ? winColor : loseColor;
        descriptionText.text = reason + "\nPatient files: " + files + " / " + targetFiles;
        scoreText.text = "SCORE  0";

        panelAnimator.Show(() =>
        {
            titleText.transform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 6, 0.5f).SetUpdate(true);

            int shown = 0;
            DOTween.To(() => shown, value =>
                {
                    shown = value;
                    scoreText.text = "SCORE  " + shown;
                }, finalScore, 1.2f)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .OnComplete(() => scoreText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f).SetUpdate(true));
        });
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
