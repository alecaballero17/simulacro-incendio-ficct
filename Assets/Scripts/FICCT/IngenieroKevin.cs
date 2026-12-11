using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class IngenieroKevin : MonoBehaviour
{
    [SerializeField] SimulacroFicct simulacro;
    [SerializeField] Vector3[] recorrido;
    [SerializeField] Vector3 refugio;
    [SerializeField] Transform figura;
    [SerializeField] Transform[] patas;
    [SerializeField] Transform cola;
    [SerializeField] Transform cabeza;
    [SerializeField] Transform cartel;
    [SerializeField] AudioSource voz;

    public bool ASalvo { get; private set; }
    public bool Evacuando { get; private set; }
    public float DistanciaRecorrida { get; private set; }
    public int Maullidos { get; private set; }

    float saludarEn;
    float avisarEn;
    bool avisoEvacuacion;

    NavMeshAgent agente;
    int parada;
    float siguientePaseo;
    float siguienteRuta;
    Vector3 anterior;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.enabled = true;
        anterior = transform.position;
        saludarEn = Time.time + .95f;
    }

    void Update()
    {
        if (!agente.isOnNavMesh) return;
        DistanciaRecorrida += Vector3.Distance(anterior, transform.position);
        anterior = transform.position;

        if (simulacro.Emergencia && !ASalvo) Evacuar();
        else if (!ASalvo) Pasear();
        if (!Evacuando && Maullidos == 0 && Time.time >= saludarEn) Maullar(.96f);
        if (Evacuando && !avisoEvacuacion && Time.time >= avisarEn && !voz.isPlaying)
        {
            avisoEvacuacion = true;
            Maullar(1.05f);
        }

        Animar();
    }

    void Evacuar()
    {
        if (!Evacuando)
        {
            Evacuando = true;
            avisarEn = Time.time + .24f;
            agente.speed = 3.2f;
            agente.acceleration = 10f;
            agente.SetDestination(refugio);
            Debug.Log("[FICCT] Ingeniero Kevin empezó a evacuar");
        }

        if (!agente.pathPending && agente.remainingDistance <= .25f &&
            simulacro.DentroDelPatio(transform.position))
        {
            ASalvo = true;
            agente.ResetPath();
            Debug.Log("[FICCT] Ingeniero Kevin llegó al patio");
        }
        else if (Time.time >= siguienteRuta && !agente.pathPending)
        {
            siguienteRuta = Time.time + .8f;
            if (!agente.hasPath || agente.isPathStale || agente.pathStatus != NavMeshPathStatus.PathComplete)
                agente.SetDestination(refugio);
        }
    }

    void Maullar(float tono)
    {
        voz.pitch = tono;
        voz.Play();
        Maullidos++;
        Debug.Log($"[FICCT] Maullido {Maullidos} de Kevin {(Evacuando ? "al evacuar" : "antes de la alarma")}");
    }

    void Pasear()
    {
        if (Time.time < siguientePaseo || agente.pathPending ||
            agente.hasPath && agente.remainingDistance > .22f) return;

        agente.SetDestination(recorrido[parada]);
        parada = (parada + 1) % recorrido.Length;
        siguientePaseo = Time.time + 1.5f;
    }

    void Animar()
    {
        float intensidad = Mathf.Clamp01(agente.velocity.magnitude / 1.35f);
        float paso = DistanciaRecorrida * (Evacuando ? 11f : 15f);
        float alternancia = Mathf.Sin(paso);
        figura.localPosition = Vector3.up * (Mathf.Abs(alternancia) * .033f * intensidad);
        patas[0].localRotation = Quaternion.Euler(29f * intensidad * alternancia, 0, 0);
        patas[1].localRotation = patas[2].localRotation =
            Quaternion.Euler(-29f * intensidad * alternancia, 0, 0);
        patas[3].localRotation = patas[0].localRotation;
        cola.localRotation = Quaternion.Euler(Evacuando ? 9f : -2f, Mathf.Sin(Time.time * 3.1f) * 13f, 0);
        cabeza.localRotation = Quaternion.Euler(
            Mathf.Sin(Time.time * 2.2f) * Mathf.Lerp(4f, 1.5f, intensidad),
            Mathf.Sin(Time.time * 1.6f) * Mathf.Lerp(13f, 2f, intensidad), 0);
    }

    void LateUpdate()
    {
        Vector3 haciaCamara = simulacro.vista.transform.position - cartel.position;
        cartel.gameObject.SetActive(haciaCamara.sqrMagnitude < 100f);
        if (!cartel.gameObject.activeSelf) return;
        Vector3 plano = Vector3.ProjectOnPlane(haciaCamara, Vector3.up);
        if (plano.sqrMagnitude > .01f) cartel.rotation = Quaternion.LookRotation(-plano);
    }
}
