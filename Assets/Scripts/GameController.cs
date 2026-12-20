using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Core mechanic of The Last Patient:
/// patient files appear in the dark hospital. Click them before they fade.
/// Win: collect the target number of files. Lose: lives reach 0 or time runs out.
/// </summary>
public class GameController : MonoBehaviour
{
    [Header("Rules")]
    [SerializeField] private int targetFiles = 15;
    [SerializeField] private float timeLimit = 60f;
    [SerializeField] private int startLives = 3;

    [Header("Difficulty (start → end)")]
    [SerializeField] private float spawnIntervalStart = 1.6f;
    [SerializeField] private float spawnIntervalEnd = 0.9f;
    [SerializeField] private float lifetimeStart = 4.5f;
    [SerializeField] private float lifetimeEnd = 2.5f;

    [Header("References")]
    [SerializeField] private RectTransform playArea;
    [SerializeField] private PatientFilePickup pickupPrefab;
    [SerializeField] private GameHUD hud;
    [SerializeField] private EndScreen endScreen;
    [SerializeField] private Image background;

    public bool IsGameOver { get; private set; }
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public float TimeLeft { get; private set; }

    private readonly List<PatientFilePickup> activePickups = new List<PatientFilePickup>();
    private float spawnTimer;
    private Color backgroundBaseColor = Color.white;

    private void Start()
    {
        Time.timeScale = 1f;
        Score = 0;
        Lives = startLives;
        TimeLeft = timeLimit;
        spawnTimer = 1f;

        hud.SetScore(Score, targetFiles, false);
        hud.SetLives(Lives, false);
        hud.SetTime(TimeLeft);

        if (background != null)
        {
            backgroundBaseColor = background.color;
            ApplyBrightness(PlayerPrefs.GetFloat(SettingsMenu.BrightnessKey, 1f));
        }
        SettingsMenu.BrightnessChanged += ApplyBrightness;
    }

    private void OnDestroy()
    {
        SettingsMenu.BrightnessChanged -= ApplyBrightness;
    }

    private void Update()
    {
        if (IsGameOver) return;

        TimeLeft -= Time.deltaTime;
        hud.SetTime(TimeLeft);

        if (TimeLeft <= 0f)
        {
            EndGame(false, "The lights went out.");
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnPickup();
            spawnTimer = Mathf.Lerp(spawnIntervalStart, spawnIntervalEnd, Progress);
        }
    }

    /// <summary>0 at the start of the round, 1 at the end.</summary>
    private float Progress => 1f - Mathf.Clamp01(TimeLeft / timeLimit);

    private void SpawnPickup()
    {
        PatientFilePickup pickup = Instantiate(pickupPrefab, playArea);
        var rect = (RectTransform)pickup.transform;

        // Random point inside the play area, kept away from the edges.
        Rect area = playArea.rect;
        Vector2 half = rect.rect.size * 0.5f;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(
            Random.Range(area.xMin + half.x, area.xMax - half.x),
            Random.Range(area.yMin + half.y, area.yMax - half.y));

        activePickups.Add(pickup);
        pickup.Init(Mathf.Lerp(lifetimeStart, lifetimeEnd, Progress), OnCollected, OnExpired);
    }

    private void OnCollected(PatientFilePickup pickup)
    {
        activePickups.Remove(pickup);
        if (IsGameOver) return;

        Score++;
        hud.SetScore(Score, targetFiles, true);
        hud.ShowNotification("+1 PATIENT FILE");
        AudioManager.PlayPickup();

        if (Score >= targetFiles)
            EndGame(true, "You found every file before the lights died.");
    }

    private void OnExpired(PatientFilePickup pickup)
    {
        activePickups.Remove(pickup);
        if (IsGameOver) return;

        Lives--;
        hud.SetLives(Lives, true);
        AudioManager.PlayLoseLife();

        if (Lives <= 0)
            EndGame(false, "Too many files were lost in the dark.");
    }

    private void EndGame(bool won, string reason)
    {
        if (IsGameOver) return;
        IsGameOver = true;

        foreach (PatientFilePickup pickup in activePickups)
            if (pickup != null) Destroy(pickup.gameObject);
        activePickups.Clear();

        int finalScore = Score * 100 + (won ? Mathf.CeilToInt(TimeLeft) * 10 + Lives * 50 : 0);

        if (won) AudioManager.PlayWin();
        else AudioManager.PlayGameOver();

        endScreen.Show(won, reason, Score, targetFiles, finalScore);
    }

    /// <summary>Used by the Pause menu: stop clicks on the files while paused.</summary>
    public void SetPlayAreaActive(bool active)
    {
        CanvasGroup group = playArea.GetComponent<CanvasGroup>();
        if (group == null) group = playArea.gameObject.AddComponent<CanvasGroup>();
        group.interactable = active;
        group.blocksRaycasts = active;
    }

    private void ApplyBrightness(float value)
    {
        if (background == null) return;
        float factor = Mathf.Lerp(0.4f, 1.2f, value);
        Color c = backgroundBaseColor * factor;
        c.a = backgroundBaseColor.a;
        background.color = c;
    }
}
