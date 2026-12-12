using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class PersonaFicct : MonoBehaviour
{
    public SimulacroFicct simulacro;
    public string nombreVisible;
    public bool necesitaAyuda;
    public bool desorientada;
    public Vector3[] recorrido;
    public Transform cuerpo;
    public Transform piernaIzquierda;
    public Transform piernaDerecha;
    public Vector3 plazaPatio;
    public float velocidad;

    public AuxilioFicct Auxilio { get; set; }

    public bool Guiada { get; private set; }
    public bool EnPatio { get; private set; }
    public NavMeshAgent Agente { get; private set; }
    int destino;
    float actualizar;
    Vector3 reposo;

    void Awake()
    {
        Agente = GetComponent<NavMeshAgent>();
        Auxilio = GetComponent<AuxilioFicct>();
        Agente.speed = velocidad;
        reposo = cuerpo.localPosition;
    }

    void Start()
    {
        Agente.enabled = true;
    }

    public void Guiar()
    {
        if (EnPatio || Guiada) return;
        Guiada = true;
        // La cápsula sirve para seleccionar al herido. Tras atenderlo,
        // el agente esquiva a los demás sin cerrar el paso al jugador.
        if (TryGetComponent<CapsuleCollider>(out var interaccion))
            interaccion.enabled = false;
        actualizar = 0f;
        Agente.speed = 4.1f;
        Agente.stoppingDistance = 1.18f + (Agente.avoidancePriority % 3) * .14f;
        Agente.autoBraking = true;
        simulacro.Avisar($"{nombreVisible} ya puede caminar. Guíale al patio.");
    }

    void Update()
    {
        if (!Agente.isOnNavMesh || simulacro.Terminado || necesitaAyuda && !Guiada) return;
        float marcha = Agente.velocity.magnitude;
        float paso = Mathf.Sin(Time.time * 11f + Agente.avoidancePriority);
        cuerpo.localPosition = reposo + Vector3.up * (Mathf.Abs(paso) * Mathf.Min(marcha, 3f) * 0.018f);
        piernaIzquierda.localRotation = Quaternion.Euler(paso * marcha * 7f, 0f, 0f);
        piernaDerecha.localRotation = Quaternion.Euler(-paso * marcha * 7f, 0f, 0f);

        if (EnPatio) return;
        if (simulacro.Emergencia && simulacro.DentroDelPatio(transform.position))
        {
            EnPatio = true;
            Agente.stoppingDistance = .16f;
            Agente.SetDestination(plazaPatio);
            simulacro.RegistrarLlegada(this);
            return;
        }

        if (Time.time < actualizar) return;
        actualizar = Time.time + 0.58f + Agente.avoidancePriority * 0.003f;
        if (simulacro.Emergencia)
        {
            if (!necesitaAyuda || Guiada && simulacro.DentroDelPatio(simulacro.Jugador.position))
            {
                Agente.stoppingDistance = .16f;
                Agente.SetDestination(plazaPatio);
            }
            else if (Guiada && NavMesh.SamplePosition(simulacro.Jugador.position, out var muestra, 1.2f, NavMesh.AllAreas))
                Agente.SetDestination(muestra.position);
            return;
        }

        if (!necesitaAyuda && recorrido.Length > 0 && !Agente.pathPending &&
            (!Agente.hasPath || Agente.remainingDistance < 0.45f))
        {
            Agente.SetDestination(recorrido[destino]);
            destino = (destino + 1) % recorrido.Length;
        }
    }

    public void Alarma()
    {
        actualizar = Time.time + 0.06f * (Agente.avoidancePriority % 11);
        if (necesitaAyuda && Agente.isOnNavMesh) Agente.ResetPath();
    }
}

