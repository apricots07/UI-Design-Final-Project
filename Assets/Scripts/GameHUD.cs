using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Game Play HUD: score, time and lives, all updated from code.
/// Each change has its own small juice effect.
/// </summary>
public class GameHUD : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private RectTransform livesContainer;
    [Tooltip("One blood vial per life.")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullSprite;
    [SerializeField] private Sprite emptySprite;

    [Header("Feedback")]
    [SerializeField] private CanvasGroup damageFlash;
    [SerializeField] private RectTransform notification;
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private TMP_Text hintText;

    [Header("Colours")]
    [SerializeField] private Color normalColor = new Color(0.82f, 0.784f, 0.706f);
    [SerializeField] private Color highlightColor = new Color(1f, 0.97f, 0.86f);
    [SerializeField] private Color dangerColor = new Color(0.86f, 0.15f, 0.12f);

    private int lastSecond = -1;
    private Vector2 notificationBasePos;
    private Vector2 livesBasePos;
    private CanvasGroup notificationGroup;

    private void Awake()
    {
        if (damageFlash != null) damageFlash.alpha = 0f;
        if (livesContainer != null) livesBasePos = livesContainer.anchoredPosition;

        if (notification != null)
        {
            notificationBasePos = notification.anchoredPosition;
            notificationGroup = notification.GetComponent<CanvasGroup>();
            if (notificationGroup == null) notificationGroup = notification.gameObject.AddComponent<CanvasGroup>();
            notificationGroup.alpha = 0f;
        }
    }

    private void Start()
    {
        // The hint fades away after a few seconds.
        if (hintText != null)
        {
            hintText.alpha = 1f;
            hintText.DOFade(0f, 1f).SetDelay(4f);
        }
    }

    public void SetScore(int score, int target, bool animate)
    {
        scoreText.text = "FILES  " + score + " / " + target;
        if (!animate) return;

        // Juice: pop + bright flash
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 8, 0.6f);
        scoreText.DOKill();
        scoreText.color = highlightColor;
        scoreText.DOColor(normalColor, 0.4f);
    }

    public void SetTime(float secondsLeft)
    {
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, secondsLeft));
        if (seconds == lastSecond) return;
        lastSecond = seconds;

        timeText.text = (seconds / 60).ToString("0") + ":" + (seconds % 60).ToString("00");

        // Juice: the last 10 seconds tick red
        if (seconds <= 10 && seconds > 0)
        {
            timeText.transform.DOKill(true);
            timeText.transform.DOPunchScale(Vector3.one * 0.2f, 0.35f, 6, 0.5f);
            timeText.DOKill();
            timeText.color = dangerColor;
            timeText.DOColor(Color.Lerp(dangerColor, normalColor, 0.4f), 0.6f);
        }
        else if (seconds > 10)
        {
            timeText.color = normalColor;
        }
    }

    public void SetLives(int lives, bool animate)
    {
        Color emptyTint = new Color(0.75f, 0.7f, 0.65f, 0.8f);

        for (int i = 0; i < hearts.Length; i++)
        {
            bool alive = i < lives;
            Image vial = hearts[i];
            bool wasFull = vial.sprite != emptySprite;

            if (!alive && animate && wasFull)
            {
                // Juice: the vial jolts, cracks and drains (sprite swap) then dims
                vial.transform.DOKill(true);
                vial.transform.DOShakeRotation(0.4f, new Vector3(0f, 0f, 25f), 20);
                vial.transform.DOPunchScale(Vector3.one * 0.35f, 0.25f, 8, 0.5f);
                if (emptySprite != null) vial.sprite = emptySprite;
                vial.color = Color.white;
                vial.DOColor(emptyTint, 0.4f);
            }
            else if (!animate)
            {
                vial.transform.localScale = Vector3.one;
                vial.transform.localRotation = Quaternion.identity;
                if (fullSprite != null && emptySprite != null) vial.sprite = alive ? fullSprite : emptySprite;
                vial.color = alive ? Color.white : emptyTint;
            }
        }

        if (!animate) return;

        // Juice: the hearts shake and the screen flashes red
        if (livesContainer != null)
        {
            livesContainer.DOKill(true);
            livesContainer.anchoredPosition = livesBasePos;
            livesContainer.DOShakeAnchorPos(0.4f, 18f, 20);
        }

        if (damageFlash != null)
        {
            damageFlash.DOKill();
            damageFlash.alpha = 0.85f;
            damageFlash.DOFade(0f, 0.6f);
        }
    }

    public void ShowNotification(string message)
    {
        if (notification == null) return;
        if (notificationText != null) notificationText.text = message;

        notification.DOKill();
        notificationGroup.DOKill();
        notification.anchoredPosition = notificationBasePos + Vector2.down * 40f;
        notificationGroup.alpha = 1f;

        Sequence sequence = DOTween.Sequence().SetTarget(notification);
        sequence.Append(notification.DOAnchorPos(notificationBasePos, 0.25f).SetEase(Ease.OutBack));
        sequence.AppendInterval(0.6f);
        sequence.Append(notificationGroup.DOFade(0f, 0.3f));
    }
}
