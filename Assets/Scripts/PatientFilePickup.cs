using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A patient file that appears in the dark hospital. Click it before it fades away.
/// It pops in (DOScale OutBack), slowly shrinks while its time runs out,
/// and flies up when it is collected.
/// </summary>
[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public class PatientFilePickup : MonoBehaviour
{
    private Action<PatientFilePickup> onCollected;
    private Action<PatientFilePickup> onExpired;
    private Sequence lifeSequence;
    private bool finished;

    public void Init(float lifetime, Action<PatientFilePickup> collected, Action<PatientFilePickup> expired)
    {
        onCollected = collected;
        onExpired = expired;

        GetComponent<Button>().onClick.AddListener(Collect);

        CanvasGroup group = GetComponent<CanvasGroup>();
        transform.localScale = Vector3.zero;
        transform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-15f, 15f));

        lifeSequence = DOTween.Sequence();
        lifeSequence.Append(transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));
        lifeSequence.Append(transform.DOScale(0.55f, lifetime).SetEase(Ease.InQuad));
        lifeSequence.Join(group.DOFade(0.35f, lifetime).SetEase(Ease.InQuad));
        lifeSequence.OnComplete(Expire);
    }

    private void Collect()
    {
        if (finished) return;
        finished = true;
        lifeSequence.Kill();

        GetComponent<Button>().interactable = false;
        var rect = (RectTransform)transform;
        CanvasGroup group = GetComponent<CanvasGroup>();

        onCollected?.Invoke(this);

        Sequence collect = DOTween.Sequence();
        collect.Append(transform.DOScale(1.4f, 0.12f));
        collect.Append(rect.DOAnchorPosY(rect.anchoredPosition.y + 120f, 0.35f).SetEase(Ease.OutQuad));
        collect.Join(group.DOFade(0f, 0.35f));
        collect.OnComplete(() => Destroy(gameObject));
    }

    private void Expire()
    {
        if (finished) return;
        finished = true;
        onExpired?.Invoke(this);

        transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() => Destroy(gameObject));
    }

    private void OnDestroy()
    {
        lifeSequence?.Kill();
        transform.DOKill();
    }
}
