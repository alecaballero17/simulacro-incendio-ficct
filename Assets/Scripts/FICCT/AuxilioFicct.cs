using System.Collections;
using UnityEngine;

public sealed class AuxilioFicct : MonoBehaviour
{
    public PersonaFicct persona;
    public Vector3 inclinacion;
    public float descenso;
    Renderer[] renderizadores;
    bool visibles = true;
    public InteraccionFicct Interaccion { get; private set; }
    public bool Atendiendo { get; private set; }
    public bool Atendida { get; private set; }

    Vector3 dePie;
    Quaternion recta;
    Quaternion piernaIzquierda;
    Quaternion piernaDerecha;

    void Start()
    {
        Interaccion = GetComponent<InteraccionFicct>();
        dePie = persona.cuerpo.localPosition;
        recta = persona.cuerpo.localRotation;
        piernaIzquierda = persona.piernaIzquierda.localRotation;
        piernaDerecha = persona.piernaDerecha.localRotation;
        renderizadores = persona.cuerpo.GetComponentsInChildren<Renderer>();
        Postura(1f);
    }

    public bool BuscarEnMira(Ray mira, float alcance, int capas, ref float mejor)
    {
        if (Atendida || Atendiendo || Interaccion == null) return false;
        bool encontrado = false;
        encontrado |= EvaluarPunto(mira, alcance, capas, new Vector3(0, 1.10f, 0), ref mejor);
        encontrado |= EvaluarPunto(mira, alcance, capas, new Vector3(-.22f, 1.14f, 0), ref mejor);
        encontrado |= EvaluarPunto(mira, alcance, capas, new Vector3(.22f, 1.14f, 0), ref mejor);
        encontrado |= EvaluarPunto(mira, alcance, capas, new Vector3(0, 1.49f, 0), ref mejor);
        return encontrado;
    }

    bool EvaluarPunto(Ray mira, float alcance, int capas, Vector3 local, ref float mejor)
    {
        Vector3 delta = persona.cuerpo.TransformPoint(local) - mira.origin;
        float distancia = delta.magnitude;
        if (distancia > alcance || distancia < .05f) return false;
        Vector3 direccion = delta / distancia;
        float alineacion = Vector3.Dot(mira.direction, direccion);
        float puntuacion = alineacion - distancia * .014f;
        if (alineacion < .89f || puntuacion <= mejor) return false;
        if (Physics.Raycast(mira.origin, direccion, out var golpe, distancia,
            capas, QueryTriggerInteraction.Ignore) && !golpe.transform.IsChildOf(transform))
            return false;
        mejor = puntuacion;
        return true;
    }

    public IEnumerator RecibirBotiquin(Transform botiquin, Camera vista)
    {
        Atendiendo = true;
        var camara = vista.transform;
        botiquin.gameObject.SetActive(true);
        for (float t = 0; t < 1.25f; t += Time.deltaTime)
        {
            float entrega = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.2f, .84f, t));
            Vector3 inicio = camara.TransformPoint(new Vector3(.22f, -.23f, .72f));
            Vector3 destino = persona.cuerpo.TransformPoint(new Vector3(0, .91f, .23f));
            botiquin.position = Vector3.Lerp(inicio, destino, entrega) +
                Vector3.up * (Mathf.Sin(entrega * Mathf.PI) * .13f);
            botiquin.rotation = Quaternion.Slerp(camara.rotation, transform.rotation, entrega);
            Postura(1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.74f, 1.25f, t)));
            yield return null;
        }

        botiquin.gameObject.SetActive(false);
        Postura(0f);
        Atendiendo = false;
        Atendida = true;
        persona.Guiar();
        Debug.Log($"[FICCT] Botiquín entregado a {persona.nombreVisible}; se levantó y empezó a seguir");
    }

    void LateUpdate()
    {
        if (!Atendida) return;
        var ojo = persona.simulacro.vista.transform.position;
        bool mostrar = (ojo - transform.position - Vector3.up * 1.12f).sqrMagnitude >
            (visibles ? .60f * .60f : .76f * .76f);
        if (mostrar == visibles) return;
        visibles = mostrar;
        foreach (var pieza in renderizadores) pieza.enabled = visibles;
    }

    void Postura(float peso)
    {
        persona.cuerpo.localPosition = dePie - Vector3.up * (descenso * peso);
        persona.cuerpo.localRotation = recta * Quaternion.Euler(inclinacion * peso);
        persona.piernaIzquierda.localRotation = piernaIzquierda * Quaternion.Euler(-53f * peso, 0, -7f * peso);
        persona.piernaDerecha.localRotation = piernaDerecha * Quaternion.Euler(36f * peso, 0, 8f * peso);
    }
}
