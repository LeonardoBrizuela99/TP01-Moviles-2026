using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public const string LoadingScene = "Loading";
    public static string TargetScene { get; private set; }

    public static void Load(string sceneName)
    {
        TargetScene = sceneName;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(LoadingScene);
    }
}