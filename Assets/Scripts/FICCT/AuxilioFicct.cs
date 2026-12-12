using System.Collections;
using UnityEngine;

public sealed class AuxilioFicct : MonoBehaviour
{
    public PersonaFicct persona;
    public Vector3 inclinacion;
    public float descenso;
    Renderer[] renderizadores;
    bool visibles = true;
    public bool Atendiendo { get; private set; }
    public bool Atendida { get; private set; }

    Vector3 dePie;
    Quaternion recta;
    Quaternion piernaIzquierda;
    Quaternion piernaDerecha;

    void Start()
    {
        dePie = persona.cuerpo.localPosition;
        recta = persona.cuerpo.localRotation;
        piernaIzquierda = persona.piernaIzquierda.localRotation;
        piernaDerecha = persona.piernaDerecha.localRotation;
        renderizadores = persona.cuerpo.GetComponentsInChildren<Renderer>();
        Postura(1f);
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
