using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TutorialMinigame : MonoBehaviour
{

    [SerializeField] private Vector2 playerMovement;
    [SerializeField] private float money = 0;
    [SerializeField] private bool isCorrect;
    [SerializeField] private int steps = 0;
    [SerializeField] private int stepsBags = 0;
    [SerializeField] private Animator animator;
    [SerializeField] private Animator animatorBag;
    [SerializeField] private PedalButton botonIzquierda;
    [SerializeField] private PedalButton botonAbajo;
    [SerializeField] private PedalButton botonDerecha;
    [SerializeField] private PedalButton botonArriba;
    [SerializeField] private float delayAfterFinish = 1.5f;
    [SerializeField] private string fallbackScene = "Gameplay";

    private bool finished = false;

    public bool IsFinished => finished;


    void Start()
    {
        bool isCorrect = false;
        Debug.Log(PlayerPrefs.GetInt("playerCount"));


#if ANDROID_BUILD
        SetButtons(true);
#else
        SetButtons(false);
#endif
    }

    void Update()
    {
        if (finished) return;

#if ANDROID_BUILD
        float x = (botonDerecha.Pressed ? 1f : 0f) - (botonIzquierda.Pressed ? 1f : 0f);
        float y = ((botonArriba != null && botonArriba.Pressed) ? 1f : 0f) - (botonAbajo.Pressed ? 1f : 0f);
        playerMovement = new Vector2(x, y);
#endif

        if (playerMovement.y > 0 && steps == 0)
        {
            Debug.Log("up");
            steps = 1;
            stepsBags = 1;
            animator.SetInteger("Steps", 1);
            animatorBag.SetInteger("stepsBags", 1);
            Debug.Log(steps);
            Debug.Log(stepsBags);
        }
        if (playerMovement.x < 0 && steps == 1)
        {
            Debug.Log("left");
            steps = 2;
            stepsBags = 2;

            animatorBag.SetInteger("stepsBags", 2);
            Debug.Log(steps);
            Debug.Log(stepsBags);
        }
        if (playerMovement.x > 0 && steps == 3)
        {
            Debug.Log("right");
            steps = 4;
            stepsBags = 4;

            animator.SetInteger("Steps", 3);
            animatorBag.SetInteger("stepsBags", 4);
            Debug.Log(steps);
            Debug.Log(stepsBags);
        }
        if (playerMovement.y < 0 && steps == 2)
        {
            Debug.Log("Down");
            steps = 3;
            stepsBags = 3;
            animatorBag.SetInteger("stepsBags", 3);
            Debug.Log(stepsBags);
            Debug.Log(steps);
        }
        if (steps == 4)
        {
            finished = true;
        }
    }


    private void OnStep(InputValue action)
    {
        Vector2 value = action.Get<Vector2>();
        playerMovement = value;
    }

    private void SetButtons(bool active)
    {
        if (botonArriba != null) botonArriba.gameObject.SetActive(active);
        if (botonIzquierda != null) botonIzquierda.gameObject.SetActive(active);
        if (botonAbajo != null) botonAbajo.gameObject.SetActive(active);
        if (botonDerecha != null) botonDerecha.gameObject.SetActive(active);
    }

    public void StartFinish()
    {
        StartCoroutine(FinishTutorial());
    }

    private IEnumerator FinishTutorial()
    {

        yield return new WaitForSeconds(delayAfterFinish);

        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.FinishTutorial();
        }
        else
        {

            SceneManager.LoadScene(fallbackScene);
        }
    }

}