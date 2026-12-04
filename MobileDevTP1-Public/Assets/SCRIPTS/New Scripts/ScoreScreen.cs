using TMPro;
using UnityEngine;

public class ScoreScreen : MonoBehaviour
{
    [SerializeField] private float currentTimer;
    [SerializeField] public GameObject canva;
    [SerializeField] public TextMeshProUGUI text;
    [SerializeField] public TextMeshProUGUI textP2;
    [SerializeField] public TextMeshProUGUI textScore;
    [SerializeField] private PlayerMovement truck;
    [SerializeField] private PlayerMovement truckP2;
    [SerializeField] private GameObject pauseButton;

    private bool finished = false;

    void Update()
    {
        currentTimer = currentTimer - Time.deltaTime;

        string tiempo = Mathf.CeilToInt(Mathf.Max(currentTimer, 0f)).ToString();
        text.text = tiempo;
        if (textP2 != null) textP2.text = tiempo;

        if (currentTimer < 0)
        {
            canva.SetActive(true);
            if (pauseButton != null) pauseButton.SetActive(false);
            textScore.text = BuildScoreText();

            if (!finished)
            {
                finished = true;
                GameEvents.current.OnScoreScreenEnter();
            }
        }
    }

    private string BuildScoreText()
    {
        int scoreP1 = Mathf.RoundToInt(truck.money);
        if (truckP2 == null) return "Score: " + scoreP1;

        int scoreP2 = Mathf.RoundToInt(truckP2.money);
        string result;
        if (scoreP1 > scoreP2) result = "P1 wins!";
        else if (scoreP2 > scoreP1) result = "P2 wins!";
        else result = "It's a draw!";

        return "Score P1: " + scoreP1 + "\nScore P2: " + scoreP2 + "\n" + result;
    }
}