
using UnityEngine;

public class TitlePulseEffect : MonoBehaviour
{
    [Header("Title Animation")]
    [SerializeField] private float pulseSpeed = 1.5f;

    [SerializeField, Range(0f, 0.15f)]
    private float scaleAmount = 0.035f;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = 1f +
            Mathf.Sin(Time.unscaledTime * pulseSpeed) * scaleAmount;

        transform.localScale = originalScale * pulse;
    }
}
