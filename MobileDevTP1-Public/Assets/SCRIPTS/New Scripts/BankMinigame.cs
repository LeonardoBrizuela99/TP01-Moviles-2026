using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BankMinigame : MonoBehaviour
{
    [SerializeField] private Vector2 playerMovement;
    [SerializeField] private float money = 0;
    [SerializeField] private bool isCorrect;
    [SerializeField] private int steps = 0;
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement truck;
    [SerializeField] private PedalButton botonIzquierda;
    [SerializeField] private PedalButton botonAbajo;
    [SerializeField] private PedalButton botonDerecha;

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private string actionName = "Step";
    [SerializeField] private bool findButtonsInChildren = true;

    [SerializeField] private Graphic[] stepGraphics;
    [SerializeField] private Color doneColor = Color.green;
    [SerializeField] private int pointsPerBag = 100;

    private InputAction stepAction;
    private bool closed = false;
    private Color[] normalColors;

    void Awake()
    {
        normalColors = new Color[stepGraphics.Length];
        for (int i = 0; i < stepGraphics.Length; i++)
        {
            if (stepGraphics[i] != null) normalColors[i] = stepGraphics[i].color;
        }

        if (!findButtonsInChildren) return;
        foreach (PedalButton button in GetComponentsInChildren<PedalButton>(true))
        {
            if (button.name == "BotonIzquierda") botonIzquierda = button;
            if (button.name == "BotonAbajo") botonAbajo = button;
            if (button.name == "BotonDerecha") botonDerecha = button;
        }
    }

    void Start()
    {
#if ANDROID_BUILD
        botonIzquierda.gameObject.SetActive(true);
        botonAbajo.gameObject.SetActive(true);
        botonDerecha.gameObject.SetActive(true);
#else
        botonIzquierda.gameObject.SetActive(false);
        botonAbajo.gameObject.SetActive(false);
        botonDerecha.gameObject.SetActive(false);
#endif
    }

    void OnEnable()
    {
        closed = false;
        steps = 0;
        ResetColors();
        if (animator != null) animator.SetInteger("Steps", 0);

        if (playerInput != null)
            stepAction = playerInput.actions.FindAction(actionName);
    }

    void OnDisable()
    {
        ResetColors();
    }

    void Update()
    {
#if ANDROID_BUILD
        float x = (botonDerecha.Pressed ? 1f : 0f) - (botonIzquierda.Pressed ? 1f : 0f);
        float y = botonAbajo.Pressed ? -1f : 0f;
        playerMovement = new Vector2(x, y);
#else
        if (stepAction != null)
            playerMovement = stepAction.ReadValue<Vector2>();
#endif

        if (truck.moneycount > 0)
        {
            if (playerMovement.x < 0 && steps == 0)
            {
                steps++;
                SetDone(0);
                animator.SetInteger("Steps", 1);
            }
            if (playerMovement.y < 0 && steps == 1)
            {
                steps++;
                SetDone(1);
                animator.SetInteger("Steps", 2);
            }
            if (playerMovement.x > 0 && steps == 2)
            {
                steps++;
                SetDone(2);
                animator.SetInteger("Steps", 3);
                truck.moneycount--;
                truck.money += pointsPerBag;
            }
            if (steps == 3)
            {
                steps = 0;
                StartCoroutine(WaitForReset());
            }
        }
        else if (!closed)
        {
            closed = true;
            GameEvents.current.OnMinigameTriggerExit(truck);
        }
    }

    private void OnStep(InputValue action)
    {
        playerMovement = action.Get<Vector2>();
    }

    private void SetDone(int index)
    {
        if (index < stepGraphics.Length && stepGraphics[index] != null)
            stepGraphics[index].color = doneColor;
    }

    private void ResetColors()
    {
        if (normalColors == null) return;
        for (int i = 0; i < stepGraphics.Length; i++)
        {
            if (stepGraphics[i] != null) stepGraphics[i].color = normalColors[i];
        }
    }

    private IEnumerator WaitForReset()
    {
        yield return new WaitForSeconds(1.0f);
        animator.SetInteger("Steps", 0);
        steps = 0;
        ResetColors();
    }
}