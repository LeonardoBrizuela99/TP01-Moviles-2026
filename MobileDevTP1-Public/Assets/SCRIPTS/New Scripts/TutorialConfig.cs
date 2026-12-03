using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialConfig : MonoBehaviour
{
    [SerializeField] private PlayerInput Player;
    [SerializeField] private GameObject ParentPlayer1;
    [SerializeField] private GameObject ParentPlayer2;
    [SerializeField] private Camera player1Cam;
    [SerializeField] private Camera player2Cam;
    [SerializeField] private TutorialMinigame minigameP1;
    [SerializeField] private TutorialMinigame minigameP2;

    private bool multi;
    private bool done;

    private void Start()
    {
        PlayerChoose();
    }

    private void PlayerChoose()
    {
        if (PlayerPrefs.GetInt("playerCount") == 1)
        {
            multi = false;
            ParentPlayer1.SetActive(true);
            ParentPlayer2.SetActive(false);
        }
        else
        {
            multi = true;
            ParentPlayer1.SetActive(true);
            ParentPlayer2.SetActive(true);

            player1Cam.rect = new Rect(0, 0, 0.5f, 1);
            player2Cam.rect = new Rect(0.5f, 0, 0.5f, 1);
        }
    }

    private void Update()
    {
        if (done) return;
        if (!minigameP1.IsFinished) return;
        if (multi && !minigameP2.IsFinished) return;

        done = true;
        minigameP1.StartFinish();
    }
}