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
            if (truckP2 != null)
                textScore.text = "P1: " + truck.money.ToString() + "\nP2: " + truckP2.money.ToString();
            else
                textScore.text = ("Score:") + truck.money.ToString();

            if (!finished)
            {
                finished = true;
                GameEvents.current.OnScoreScreenEnter();
            }
        }
    }
}