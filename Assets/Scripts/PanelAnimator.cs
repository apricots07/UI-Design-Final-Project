using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Juice: opens a panel with a fade (DOFade) while its content (title, buttons...)
/// scales up (DOScale OutBack), and closes it with the reverse animation.
/// The panel's own background stays full size, so it never shrinks or grows.
/// Used by Settings, Pause and Game Over.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class PanelAnimator : MonoBehaviour
{
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.2f;
    [SerializeField] private float startScale = 0.8f;

    private CanvasGroup canvasGroup;
    private Vector3 originalScale = Vector3.one;
    private Vector3 baseScale = Vector3.one;
    private bool initialized;
    private readonly Dictionary<Transform, Vector3> contentScales = new Dictionary<Transform, Vector3>();

    public bool IsOpen { get; private set; }

    private void Init()
    {
        if (initialized) return;
        initialized = true;
        canvasGroup = GetComponent<CanvasGroup>();
        originalScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
        baseScale = originalScale;

        foreach (Transform child in transform)
            contentScales[child] = child.localScale;
    }

    private void ScaleContent(float factor, float duration, Ease ease)
    {
        foreach (KeyValuePair<Transform, Vector3> pair in contentScales)
        {
            if (pair.Key == null) continue;
            pair.Key.DOKill();
            Vector3 target = pair.Value * factor;
            if (duration <= 0f) pair.Key.localScale = target;
            else pair.Key.DOScale(target, duration).SetEase(ease).SetUpdate(true);
        }
    }

    /// <summary>
    /// Responsive: if the panel is bigger than the screen (e.g. a 4:3 display),
    /// shrink it so the whole panel stays visible.
    /// </summary>
    private void FitToParent()
    {
        var rect = transform as RectTransform;
        var parent = transform.parent as RectTransform;
        baseScale = originalScale;
        if (rect == null || parent == null) return;

        Vector2 size = Vector2.Scale(rect.rect.size, originalScale);
        Vector2 available = parent.rect.size;
        if (size.x <= 0f || size.y <= 0f) return;

        float fit = Mathf.Min(1f, available.x / size.x, available.y / size.y);
        baseScale = originalScale * fit;
    }

    public void Show() => Show(null);

    public void Show(Action onComplete)
    {
        Init();
        IsOpen = true;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        FitToParent();

        canvasGroup.DOKill();
        transform.localScale = baseScale; // the background never changes size

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        ScaleContent(startScale, 0f, Ease.Linear);
        ScaleContent(1f, openDuration, Ease.OutBack);
        canvasGroup.DOFade(1f, openDuration).SetUpdate(true)
            .OnComplete(() => onComplete?.Invoke());
    }

    public void Hide() => Hide(null);

    public void Hide(Action onComplete)
    {
        Init();
        IsOpen = false;
        if (!gameObject.activeSelf)
        {
            onComplete?.Invoke();
            return;
        }

        canvasGroup.DOKill();
        canvasGroup.interactable = false;

        ScaleContent(startScale, closeDuration, Ease.InBack);
        canvasGroup.DOFade(0f, closeDuration).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);
            ScaleContent(1f, 0f, Ease.Linear);
            onComplete?.Invoke();
        });
    }

    /// <summary>Closes instantly, without animation (used at scene start).</summary>
    public void HideImmediate()
    {
        Init();
        IsOpen = false;
        canvasGroup.DOKill();
        ScaleContent(1f, 0f, Ease.Linear);
        gameObject.SetActive(false);
    }
}
