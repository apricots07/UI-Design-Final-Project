
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreenController : MonoBehaviour
{
    [Header("End Screen References")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text endTitle;
    [SerializeField] private TMP_Text endDescription;

    private void Start()
    {
        endPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        // F9: Game Over test
        if (Input.GetKeyDown(KeyCode.F9))
        {
            ShowGameOver();
        }

        // F10: Win test
        if (Input.GetKeyDown(KeyCode.F10))
        {
            ShowWin();
        }
    }

    public void ShowGameOver()
    {
        endTitle.text = "GAME OVER";
        endDescription.text = "Your journey has come to an end.";

        endPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowWin()
    {
        endTitle.text = "YOU SURVIVED";
        endDescription.text = "You have escaped the hospital.";

        endPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
