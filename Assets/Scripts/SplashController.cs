using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Splash screen: the logo animates in, the loading bar fills (DOFillAmount),
/// a "done" animation plays when it is full (DOPunchScale), then the
/// Main Menu opens automatically.
/// </summary>
public class SplashController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingFill;
    [SerializeField] private TMP_Text loadingText;

    [Header("Timing")]
    [SerializeField] private float logoDuration = 1.0f;
    [SerializeField] private float fillDuration = 2.5f;
    [SerializeField] private float waitAfterDone = 0.8f;
    [SerializeField] private string nextScene = "MainMenu";

    private void Start()
    {
        Time.timeScale = 1f;

        CanvasGroup logoGroup = GetOrAdd<CanvasGroup>(logo.gameObject);
        CanvasGroup barGroup = GetOrAdd<CanvasGroup>(loadingBar.gameObject);

        Vector3 logoScale = logo.localScale;
        logo.localScale = logoScale * 0.6f;
        logoGroup.alpha = 0f;
        barGroup.alpha = 0f;
        loadingFill.type = Image.Type.Filled;
        loadingFill.fillMethod = Image.FillMethod.Horizontal;
        loadingFill.fillAmount = 0f;

        if (loadingText != null)
        {
            loadingText.text = "LOADING...";
            loadingText.alpha = 0f;
        }

        Sequence sequence = DOTween.Sequence();

        // 1. Logo animation
        sequence.Append(logoGroup.DOFade(1f, logoDuration));
        sequence.Join(logo.DOScale(logoScale, logoDuration).SetEase(Ease.OutBack));

        // 2. Loading bar appears and fills
        sequence.Append(barGroup.DOFade(1f, 0.3f));
        if (loadingText != null) sequence.Join(loadingText.DOFade(1f, 0.3f));
        sequence.Append(loadingFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad));

        // 3. "Done" animation
        sequence.AppendCallback(() =>
        {
            if (loadingText != null) loadingText.text = "READY";
            AudioManager.PlayClick();
        });
        sequence.Append(loadingBar.DOPunchScale(new Vector3(0.12f, 0.35f, 0f), 0.45f, 8, 0.5f));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.12f, 0.45f, 6, 0.5f));
        sequence.Join(loadingFill.DOColor(Color.white, 0.15f).SetLoops(2, LoopType.Yoyo));

        // 4. Open the Main Menu automatically
        sequence.AppendInterval(waitAfterDone);
        sequence.OnComplete(() => SceneFader.LoadScene(nextScene));
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }
}
