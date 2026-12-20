using System;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Juice: opens a panel with a scale-up + fade (DOScale OutBack, DOFade)
/// and closes it with the reverse animation. Used by Settings, Pause and Game Over.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class PanelAnimator : MonoBehaviour
{
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.2f;
    [SerializeField] private float startScale = 0.8f;

    private CanvasGroup canvasGroup;
    private Vector3 baseScale = Vector3.one;
    private bool initialized;

    public bool IsOpen { get; private set; }

    private void Init()
    {
        if (initialized) return;
        initialized = true;
        canvasGroup = GetComponent<CanvasGroup>();
        baseScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
    }

    public void Show() => Show(null);

    public void Show(Action onComplete)
    {
        Init();
        IsOpen = true;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        transform.DOKill();
        canvasGroup.DOKill();

        transform.localScale = baseScale * startScale;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        transform.DOScale(baseScale, openDuration).SetEase(Ease.OutBack).SetUpdate(true);
        canvasGroup.DOFade(1f, openDuration * 0.8f).SetUpdate(true)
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

        transform.DOKill();
        canvasGroup.DOKill();
        canvasGroup.interactable = false;

        transform.DOScale(baseScale * startScale, closeDuration).SetEase(Ease.InBack).SetUpdate(true);
        canvasGroup.DOFade(0f, closeDuration).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);
            transform.localScale = baseScale;
            onComplete?.Invoke();
        });
    }

    /// <summary>Closes instantly, without animation (used at scene start).</summary>
    public void HideImmediate()
    {
        Init();
        IsOpen = false;
        transform.DOKill();
        canvasGroup.DOKill();
        transform.localScale = baseScale;
        gameObject.SetActive(false);
    }
}
