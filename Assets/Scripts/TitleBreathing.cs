using DG.Tweening;
using UnityEngine;

/// <summary>
/// Juice: the title slowly "breathes" (DOScale with an endless Yoyo loop).
/// </summary>
public class TitleBreathing : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.05f;
    [SerializeField] private float duration = 1.6f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = baseScale;
        transform.DOScale(baseScale * scaleAmount, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
    }
}
