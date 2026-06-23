using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : BaseSingleton<SceneLoader>
{

    [Header("UI Loading")]
    public GameObject loadingScreen;
    public UnityEngine.UI.Image progressBar;

    public void LoadScene(string sceneName, string additiveScene = null)
    {
        StartCoroutine(LoadSceneRoutine(sceneName, additiveScene));
    }

    private IEnumerator LoadSceneRoutine(string sceneName, string additiveScene)
    {
        loadingScreen.SetActive(true);
        progressBar.fillAmount = 0f;

        // Load scene chính (GamePlay)
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            progressBar.fillAmount = op.progress;
            yield return null;
        }

        // Tải xong 90%
        progressBar.fillAmount = 1f;

        // Vào scene
        op.allowSceneActivation = true;

        // Chờ 1 frame để scene kích hoạt xong
        yield return null;

        // Load additive nếu có
        if (!string.IsNullOrEmpty(additiveScene))
        {
            AsyncOperation add = SceneManager.LoadSceneAsync(additiveScene, LoadSceneMode.Additive);
            while (!add.isDone)
                yield return null;
        }

        // Tắt loading
        yield return new WaitForSeconds(0.2f);
        loadingScreen.SetActive(false);
    }
}
