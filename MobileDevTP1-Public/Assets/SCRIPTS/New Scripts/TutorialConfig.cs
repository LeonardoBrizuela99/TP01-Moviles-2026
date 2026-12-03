using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialConfig : MonoBehaviour
{
    [SerializeField] private PlayerInput Player;
    [SerializeField] private GameObject ParentPlayer1;
    [SerializeField] private GameObject ParentPlayer2;
    [SerializeField] private Camera player1Cam;
    [SerializeField] private Camera player2Cam;

    private void Start()
    {
        PlayerChoose();
    }
    private void PlayerChoose()
    {
        if (PlayerPrefs.GetInt("playerCount") == 1)
        {
            ParentPlayer1.SetActive(true);
            ParentPlayer2.SetActive(false);
        }
        else
        {
            ParentPlayer1.SetActive(true);
            ParentPlayer2.SetActive(true);

            player1Cam.rect = new Rect(0, 0, 0.5f, 1);
            player2Cam.rect = new Rect(0.5f, 0, 0.5f, 1);

        }
    }
}