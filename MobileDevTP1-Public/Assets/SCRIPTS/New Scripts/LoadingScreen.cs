using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Slider progressBar;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float minTime = 1.5f;
    [SerializeField] private float fadeTime = 0.4f;

    private IEnumerator Start()
    {
        string target = SceneLoader.TargetScene;
        if (string.IsNullOrEmpty(target)) target = "Menu";

        canvasGroup.alpha = 0f;
        yield return Fade(0f, 1f);

        yield return Resources.UnloadUnusedAssets();

        AsyncOperation operation = SceneManager.LoadSceneAsync(target);
        operation.allowSceneActivation = false;

        float elapsed = 0f;
        while (operation.progress < 0.9f || elapsed < minTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float real = Mathf.Clamp01(operation.progress / 0.9f);
            float timed = Mathf.Clamp01(elapsed / minTime);
            progressBar.value = Mathf.Min(real, timed);
            yield return null;
        }

        progressBar.value = 1f;
        operation.allowSceneActivation = true;
    }

    private IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        while (time < fadeTime)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, time / fadeTime);
            yield return null;
        }
        canvasGroup.alpha = to;
    }
}