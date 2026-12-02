using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }

    public enum Mode { Single, Multi }
    public Mode CurrentMode { get; private set; } = Mode.Single;


    public bool TutorialDone { get; private set; } = false;

    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private string tutorialSceneName = "Tutorial";
    [SerializeField] private string singleSceneName = "Gameplay";
    [SerializeField] private string multiSceneName = "GameplayMultiplayer";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetMode(Mode mode)
    {
        CurrentMode = mode;
    }


    public void StartGame()
    {
        if (!TutorialDone)
        {
            SceneManager.LoadScene(tutorialSceneName);
        }
        else
        {
            LoadGameScene();
        }
    }


    public void FinishTutorial()
    {
        TutorialDone = true;
        LoadGameScene();
    }


    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    private void LoadGameScene()
    {
        string scene = CurrentMode == Mode.Single ? singleSceneName : multiSceneName;
        SceneManager.LoadScene(scene);
    }

    public DifficultyData CurrentDifficulty { get; private set; }

    public void SetDifficulty(DifficultyData difficulty)
    {
        CurrentDifficulty = difficulty;
    }
}