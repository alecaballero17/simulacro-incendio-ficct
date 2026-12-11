using UnityEngine;
using UnityEngine.AI;

// Conserva las partículas, la luz y el audio del foco de la escena de clase.
public class Fuego : MonoBehaviour
{
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;
    public float retraso;
    public bool grande;
    public bool Encendido { get; private set; }
    public bool Apagado { get; private set; }
    public float Edad { get; private set; }
    Collider zona;

    void Awake()
    {
        zona = GetComponent<Collider>();
        zona.enabled = false;
        luz.enabled = false;
        // El cierre de la ruta lo controla BloqueoRuta. El humo no altera el NavMesh.
        GetComponent<NavMeshObstacle>().enabled = false;
    }

    public void Encender()
    {
        if (Encendido || Apagado) return;
        Encendido = true;
        zona.enabled = true;
        luz.enabled = true;
        llamas.Play();
        humo.Play();
        sonido.Play();
    }

    public bool Apagar()
    {
        if (!Encendido || grande) return false;
        Encendido = false;
        Apagado = true;
        zona.enabled = false;
        luz.enabled = false;
        llamas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        humo.Stop();
        sonido.Stop();
        return true;
    }

    void Update()
    {
        if (!Encendido) return;
        Edad += Time.deltaTime;
        float crecimiento = Mathf.Clamp01(Edad / 24f);
        float escala = Mathf.Lerp(0.6f, grande ? 2.4f : 1.15f, crecimiento);
        luz.intensity = intensidadLuz * escala *
            (0.6f + 0.4f * Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f));
        llamas.transform.localScale = Vector3.one * escala;
        humo.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, 1.6f, crecimiento);
    }

    public float Exposicion(Vector3 posicion, bool agachado)
    {
        Vector3 distancia = posicion - transform.position;
        if (!Encendido || Mathf.Abs(distancia.y) > 1.55f) return 0f;
        float metros = new Vector2(distancia.x, distancia.z).magnitude;
        float radio = Mathf.Lerp(2.4f, grande ? 5.2f : 3.2f, Mathf.Clamp01(Edad / 22f));
        float humoLocal = metros < radio ? (agachado ? 1.6f : 5.5f) : 0f;
        return humoLocal + (metros < (grande ? 1.25f : 0.65f) ? 14f : 0f);
    }
}

