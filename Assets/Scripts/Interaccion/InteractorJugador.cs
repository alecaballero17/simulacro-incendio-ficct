using UnityEngine;
using UnityEngine.InputSystem;

// Lanza un rayo desde la cámara. Si toca algo interactuable, muestra la indicación
// y, al pulsar E, lo usa.
public class InteractorJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Camera camara;
    [SerializeField] InputActionReference accionInteractuar;
    [SerializeField] IndicacionHUD indicacion;

    [Header("Rayo")]
    [SerializeField] float alcance = 2.5f;
    [SerializeField] AuxilioFicct[] heridas;
    [SerializeField] LayerMask capas;   // Escenario e Interactuable: las paredes tapan el rayo

    void OnEnable()
    {
        accionInteractuar.action.Enable();
    }

    // Si otro script apaga este componente, que no quede un texto colgado en pantalla.
    void OnDisable()
    {
        indicacion.Ocultar();
    }

    void Update()
    {
        IInteractuable objetivo = Detectar();

        if (objetivo == null)
        {
            indicacion.Ocultar();
            return;
        }

        indicacion.Mostrar(objetivo.PuedeInteractuar ? objetivo.TextoIndicacion : objetivo.MotivoBloqueo);

        if (accionInteractuar.action.WasPressedThisFrame() && objetivo.PuedeInteractuar)
        {
            objetivo.Interactuar();
        }
    }

    IInteractuable Detectar()
    {
        var rayo = new Ray(camara.transform.position, camara.transform.forward);
        if (Physics.Raycast(rayo, out var golpe, alcance, capas, QueryTriggerInteraction.Ignore))
        {
            var objetivo = golpe.collider.GetComponentInParent<IInteractuable>();
            if (objetivo != null) return objetivo;
        }

        if (heridas == null) return null;
        float mejor = float.NegativeInfinity;
        IInteractuable encontrado = null;
        foreach (var persona in heridas)
            if (persona != null && persona.BuscarEnMira(rayo, alcance, capas, ref mejor))
                encontrado = persona.Interaccion;
        return encontrado;
    }

    public bool TieneEnMira(IInteractuable esperado) => Detectar() == esperado;

    public bool IntentarUsar(IInteractuable esperado)
    {
        if (Detectar() != esperado || !esperado.PuedeInteractuar) return false;
        esperado.Interactuar();
        return true;
    }
}
