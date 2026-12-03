using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    public float aceleracion = 4f;
    public float desaceleracion = 3f;
    public float velocidadGiro = 90f;
    private float velocidadActual = 0f;
    private Rigidbody rb;
    private Vector3 direccionMovimiento;
    private Vector2 playerMovement;
    public float money = 0;
    public int moneycount = 0;
    [SerializeField] private SteeringWheel wheel;
    [SerializeField] private PedalButton botonGas;
    [SerializeField] private PedalButton botonFreno;

    private void OnTriggerEnter(Collider other)
    {
        if (moneycount <= 3)
        {
            if (other.tag == "MoneyBag")
            {
                moneycount++;
                money += 100;
                Debug.Log(money);
                Debug.Log(moneycount);
            }
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
#if ANDROID_BUILD
        wheel.gameObject.SetActive(true);
        botonGas.gameObject.SetActive(true);
        botonFreno.gameObject.SetActive(true);
#else
        wheel.gameObject.SetActive(false);
        botonGas.gameObject.SetActive(false);
        botonFreno.gameObject.SetActive(false);
#endif
    }

    void Update()
    {
#if ANDROID_BUILD
        float gas = botonGas.Pressed ? 1f : 0f;
        float freno = botonFreno.Pressed ? -1f : 0f;
        direccionMovimiento = new Vector3(wheel.TurnDir, 0f, gas + freno);
#else
        direccionMovimiento = new Vector3(playerMovement.x, 0f, playerMovement.y);
#endif
    }

    void FixedUpdate()
    {
        float velocidadReal = Vector3.Dot(rb.linearVelocity, rb.transform.forward);
        if (Mathf.Abs(velocidadReal) < Mathf.Abs(velocidadActual))
        {
            velocidadActual = velocidadReal;
        }

        float objetivo = direccionMovimiento.z * velocidad;
        if (direccionMovimiento.z < 0f) objetivo *= 0.5f;
        float cambio = direccionMovimiento.z == 0f ? desaceleracion : aceleracion;
        velocidadActual = Mathf.MoveTowards(velocidadActual, objetivo, cambio * Time.fixedDeltaTime);

        float giro = direccionMovimiento.x * velocidadGiro * Mathf.Clamp(velocidadActual / velocidad, -1f, 1f) * Time.fixedDeltaTime;
        Quaternion nuevaRotacion = rb.rotation * Quaternion.Euler(0f, giro, 0f);
        rb.angularVelocity = Vector3.zero;
        rb.MoveRotation(nuevaRotacion);

        Vector3 velocidadDeseada = nuevaRotacion * Vector3.forward * velocidadActual;
        velocidadDeseada.y = rb.linearVelocity.y;
        rb.linearVelocity = velocidadDeseada;
    }

    private void OnMove(InputValue action)
    {
        Vector2 value = action.Get<Vector2>();
        playerMovement = value;
    }
}