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
    [SerializeField] private RectTransform botonesP1;
    [SerializeField] private RectTransform botonesP2;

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
            AnchorButtons(botonesP1, 0.5f);
        }
        else
        {
            multi = true;
            ParentPlayer1.SetActive(true);
            ParentPlayer2.SetActive(true);

            player1Cam.rect = new Rect(0, 0, 0.5f, 1);
            player2Cam.rect = new Rect(0.5f, 0, 0.5f, 1);

            AnchorButtons(botonesP1, 0.25f);
            AnchorButtons(botonesP2, 0.75f);
        }
    }

    private void AnchorButtons(RectTransform buttons, float overlayX)
    {
        if (buttons == null) return;

        Canvas canvas = buttons.GetComponentInParent<Canvas>();
        bool overlay = canvas != null && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
        float x = overlay ? overlayX : 0.5f;

        buttons.anchorMin = new Vector2(x, 0f);
        buttons.anchorMax = new Vector2(x, 0f);
        buttons.anchoredPosition = Vector2.zero;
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