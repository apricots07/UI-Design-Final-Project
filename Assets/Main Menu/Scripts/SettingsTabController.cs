
using UnityEngine;

public class SettingsTabController : MonoBehaviour
{
    [Header("Settings Panels")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject videoPanel;
    [SerializeField] private GameObject gamePlayPanel;

    private void Start()
    {
        ShowAudio();
    }

    public void ShowAudio()
    {
        audioPanel.SetActive(true);
        videoPanel.SetActive(false);
        gamePlayPanel.SetActive(false);
    }

    public void ShowVideo()
    {
        audioPanel.SetActive(false);
        videoPanel.SetActive(true);
        gamePlayPanel.SetActive(false);
    }

    public void ShowGamePlay()
    {
        audioPanel.SetActive(false);
        videoPanel.SetActive(false);
        gamePlayPanel.SetActive(true);
    }
}
