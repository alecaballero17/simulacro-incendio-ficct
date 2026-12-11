using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;
    [SerializeField] InputActionReference accionAgacharse;
    [SerializeField] LayerMask capasTecho = ~0;

    public bool Agachado { get; private set; }
    float alturaOriginal;
    Vector3 centroOriginal;
    float camaraOriginal;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float gravedad = -20f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaOriginal = controlador.height;
        centroOriginal = controlador.center;
        camaraOriginal = camara.localPosition.y;
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionMirar.action.Enable();
        accionCorrer.action.Enable();
        accionAgacharse?.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (DemoFicct.Conduce) return;
        ActualizarPostura(accionAgacharse?.action.IsPressed() == true);
        Mirar();
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Mover(Vector3.ClampMagnitude(direccion, 1f), accionCorrer.action.IsPressed());
    }

    void Mirar()
    {
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        // El cuerpo gira a los lados y solo la cámara mira arriba y abajo.
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover(Vector3 direccion, bool correr)
    {
        float velocidad = Agachado ? velocidadCaminar * 0.61f :
            correr ? velocidadCorrer : velocidadCaminar;
        Vector3 movimiento = direccion * velocidad;

        // La gravedad acumula velocidad hacia abajo mientras el jugador no toca el suelo.
        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    void ActualizarPostura(bool solicitar)
    {
        float alturaBaja = Mathf.Max(controlador.radius * 2f, alturaOriginal * 0.58f);
        if (!solicitar && Agachado)
        {
            float baseCapsula = centroOriginal.y - alturaOriginal * 0.5f;
            var arriba = transform.position + Vector3.up * (baseCapsula + alturaOriginal - controlador.radius);
            if (Physics.CheckSphere(arriba, controlador.radius * 0.9f, capasTecho, QueryTriggerInteraction.Ignore))
                solicitar = true;
        }

        Agachado = solicitar;
        float altura = Agachado ? alturaBaja : alturaOriginal;
        controlador.height = altura;
        controlador.center = centroOriginal - Vector3.up * ((alturaOriginal - altura) * 0.5f);
        Vector3 posicion = camara.localPosition;
        posicion.y = Mathf.MoveTowards(posicion.y, camaraOriginal - (alturaOriginal - altura), Time.deltaTime * 3.2f);
        camara.localPosition = posicion;
    }

    public void Conducir(Vector3 direccion, Vector3 mirar, bool agacharse, bool correr)
    {
        ActualizarPostura(agacharse);
        Vector3 plano = Vector3.ProjectOnPlane(mirar, Vector3.up);
        if (plano.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(plano), Time.deltaTime * 210f);
            float inclinacion = -Mathf.Atan2(mirar.y, plano.magnitude) * Mathf.Rad2Deg;
            giroVertical = Mathf.MoveTowards(giroVertical, inclinacion, Time.deltaTime * 150f);
            camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
        }
        Mover(direccion, correr);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}
