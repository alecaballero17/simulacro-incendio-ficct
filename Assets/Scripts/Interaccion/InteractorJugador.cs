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
        return Physics.Raycast(rayo, out var golpe, alcance, capas, QueryTriggerInteraction.Ignore)
            ? golpe.collider.GetComponentInParent<IInteractuable>()
            : null;
    }

    public bool IntentarUsar(IInteractuable esperado)
    {
        if (Detectar() != esperado || !esperado.PuedeInteractuar) return false;
        esperado.Interactuar();
        return true;
    }
}
