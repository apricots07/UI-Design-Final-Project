using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fades the screen to black, loads a scene, then fades back in.
/// Call SceneFader.LoadScene("MainMenu") from any script. It builds its own
/// full-screen overlay the first time, so nothing has to be placed in a scene.
/// </summary>
public class SceneFader : MonoBehaviour
{
    private const float FadeDuration = 0.45f;

    private static SceneFader instance;
    private CanvasGroup overlay;
    private bool isLoading;

    public static void LoadScene(string sceneName)
    {
        GetInstance().FadeAndLoad(sceneName);
    }

    private static SceneFader GetInstance()
    {
        if (instance != null) return instance;

        var root = new GameObject("SceneFader");
        DontDestroyOnLoad(root);
        instance = root.AddComponent<SceneFader>();

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        root.AddComponent<CanvasScaler>();
        root.AddComponent<GraphicRaycaster>();

        var image = new GameObject("FadeImage", typeof(RectTransform), typeof(Image));
        image.transform.SetParent(root.transform, false);
        var rect = (RectTransform)image.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        image.GetComponent<Image>().color = Color.black;

        instance.overlay = image.AddComponent<CanvasGroup>();
        instance.overlay.alpha = 0f;
        instance.overlay.blocksRaycasts = false;
        return instance;
    }

    private void FadeAndLoad(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;

        overlay.blocksRaycasts = true;
        overlay.DOKill();
        overlay.DOFade(1f, FadeDuration)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                Time.timeScale = 1f;
                DOTween.KillAll(); // stop tweens that belong to the old scene
                SceneManager.LoadScene(sceneName);

                overlay.alpha = 1f;
                overlay.DOFade(0f, FadeDuration)
                    .SetUpdate(true)
                    .SetDelay(0.1f)
                    .OnComplete(() =>
                    {
                        overlay.blocksRaycasts = false;
                        isLoading = false;
                    });
            });
    }
}
