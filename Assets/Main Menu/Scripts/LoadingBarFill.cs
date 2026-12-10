
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingBarFill : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private float loadingDuration = 4f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        fillImage.fillAmount = 0f;
        StartCoroutine(FillLoadingBar());
    }

    private IEnumerator FillLoadingBar()
    {
        float elapsedTime = 0f;

        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;

            fillImage.fillAmount =
                Mathf.Clamp01(elapsedTime / loadingDuration);

            yield return null;
        }

        fillImage.fillAmount = 1f;

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(nextSceneName);
    }
}
