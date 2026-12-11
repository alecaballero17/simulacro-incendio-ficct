using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

public sealed class DemoFicct : MonoBehaviour
{
    public SimulacroFicct simulacro;
    public InteraccionFicct alarma;
    public InteraccionFicct extintor;
    public Vector3 apoyoExtintor;
    public Vector3 puntoSalida;
    public PersonaFicct[] guias;
    public Fuego focoPequeno;
    public Fuego focoGrande;

    public static bool Conduce { get; private set; }
    public static bool Rociar { get; private set; }

    bool prueba;
    bool falloEsperado;
    bool fallo;
    bool grabando;
    string directorio;
    int fotograma;
    Vector3 direccion;
    Vector3 mira;
    bool agachado;
    bool correr;

    IEnumerator Start()
    {
        string[] args = Environment.GetCommandLineArgs();
        prueba = Array.IndexOf(args, "-ficct-test") >= 0;
        falloEsperado = Array.IndexOf(args, "-ficct-test-fallo") >= 0;
        bool demo = Array.IndexOf(args, "-ficct-demo") >= 0;
        if (!prueba && !demo && !falloEsperado) yield break;

        Conduce = true;
        RunInBackground();
        int captura = Array.IndexOf(args, "-ficct-frames");
        if (demo && captura >= 0 && captura + 1 < args.Length)
        {
            directorio = Path.GetFullPath(args[captura + 1]);
            Directory.CreateDirectory(directorio);
            grabando = true;
            StartCoroutine(Grabar());
        }

        mira = simulacro.Jugador.forward;
        yield return new WaitForSeconds(prueba || falloEsperado ? .8f : 4f);
        foreach (var persona in simulacro.personas)
            if (!persona.Agente.isOnNavMesh) { Fallar("Agente fuera del NavMesh: " + persona.name); yield break; }

        Vector3 origenRuta = new Vector3(8f, .02f, 0f);
        Vector3 destinoRuta = new Vector3(14f, .02f, 0f);
        float rutaNormal = LargoRuta(origenRuta, destinoRuta);
        if (rutaNormal < 0 || rutaNormal > 10f) { Fallar("No existe acceso directo a la salida principal."); yield break; }

        if (!prueba && !falloEsperado)
        {
            simulacro.Avisar("Recorre el edificio. El pulsador rojo está en el pasillo de la planta baja.");
            yield return Pausa(4f);
        }
        yield return Usar(alarma, EnPlantaBaja(alarma.transform.position + Vector3.forward * 1.55f), alarma.transform.position);
        if (fallo) yield break;
        if (!simulacro.Emergencia) { Fallar("El pulsador no inició la emergencia."); yield break; }

        if (falloEsperado)
        {
            yield return Ir(simulacro.patio.position);
            yield return new WaitUntil(() => fallo || simulacro.Terminado);
            if (!fallo && !simulacro.Exito && simulacro.Rescatadas == 0)
                Salir("Fallo por llegar sin activar los rescates verificado.", 0);
            else Fallar("El simulacro no informó el fracaso esperado.");
            yield break;
        }

        yield return Usar(extintor, EnPlantaBaja(extintor.transform.position + Vector3.forward * 1.38f), extintor.transform.position);
        if (fallo) yield break;
        yield return Ir(apoyoExtintor);
        if (fallo) yield break;
        Vector3 blanco = focoPequeno.transform.position + Vector3.up * .73f;
        yield return Mirar(blanco, .65f);
        agachado = true;
        yield return Mirar(blanco, .38f);
        Rociar = true;
        yield return Mirar(blanco, 1.60f);
        Rociar = false;
        agachado = false;
        if (!focoPequeno.Apagado) { Fallar("El raycast de extintor no apagó el foco pequeño."); yield break; }
        yield return new WaitUntil(() => simulacro.RutaCerrada || simulacro.Terminado);
        yield return Pausa(1.35f);
        float rutaAlterna = LargoRuta(origenRuta, destinoRuta);
        if (rutaAlterna < 0 || rutaAlterna < rutaNormal + 9f)
        {
            Fallar($"El cierre no redirigió el NavMesh. Antes {rutaNormal:F1}, después {rutaAlterna:F1}.");
            yield break;
        }
        Debug.Log($"[FICCT][PRUEBA] Ruta este: {rutaNormal:F1} m antes y {rutaAlterna:F1} m tras el cierre.");
        Vector3 bordeHumo = focoGrande.transform.position + Vector3.left * 2f;
        if (!focoGrande.Encendido || focoGrande.Apagar() ||
            focoGrande.Exposicion(bordeHumo, false) <= focoGrande.Exposicion(bordeHumo, true) ||
            focoGrande.Exposicion(bordeHumo, true) <= 0f)
        {
            Fallar("El incendio grande o la protección al agacharse incumple la prueba.");
            yield break;
        }
        Debug.Log("[FICCT][PRUEBA] Incendio grande activo. Agacharse reduce el daño del humo.");

        foreach (var persona in guias)
        {
            Vector3 p = persona.transform.position;
            Vector3 acceso = p + Vector3.back * Mathf.Sign(p.z) * 1.36f;
            yield return Usar(persona.GetComponent<InteraccionFicct>(), acceso, p + Vector3.up * 1.13f);
            if (fallo) yield break;
            Debug.Log("[FICCT][PRUEBA] Interacción de rescate: " + persona.nombreVisible);
            if (!prueba) yield return Pausa(3.4f);
        }

        yield return Ir(puntoSalida);
        if (fallo) yield break;
        yield return Ir(simulacro.patio.position);
        if (fallo) yield break;
        float limite = Time.time + 55f;
        while (!simulacro.Terminado && Time.time < limite)
        {
            mira = new Vector3(0, .04f, 1);
            yield return null;
        }
        if (!simulacro.Exito || simulacro.Rescatadas != 3)
        {
            Fallar($"El resultado esperado era éxito con 3 rescates. Rescates reales: {simulacro.Rescatadas}.");
            yield break;
        }

        Debug.Log($"[FICCT][PRUEBA] Partida completa: {simulacro.Rescatadas} rescates, {simulacro.Evacuadas} personas en el patio, {simulacro.Apagados} foco apagado.");
        if (prueba) { Salir("Verificación completa.", 0); yield break; }

        while (Time.unscaledTime < 126f) yield return null;
        yield return new WaitForSecondsRealtime(4f);
        Salir("Demostración completa.", 0);
    }

    static Vector3 EnPlantaBaja(Vector3 p) => new Vector3(p.x, .04f, p.z);

    void RunInBackground()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = prueba || falloEsperado ? 100 : 30;
        Time.timeScale = prueba || falloEsperado ? 2.6f : 1f;
    }

    void Update()
    {
        if (Conduce && !simulacro.Terminado && !fallo)
            simulacro.controlador.Conducir(direccion, mira, agachado, correr);
    }

    IEnumerator Usar(InteraccionFicct objetivo, Vector3 parada, Vector3 blanco)
    {
        yield return Ir(parada);
        if (fallo) yield break;
        yield return Mirar(blanco, .72f);
        if (!simulacro.interactor.IntentarUsar(objetivo))
            Fallar($"No se pudo usar {objetivo.name} desde {simulacro.Jugador.position}.");
    }

    IEnumerator Mirar(Vector3 blanco, float segundos)
    {
        float hasta = Time.time + segundos;
        while (Time.time < hasta)
        {
            mira = blanco - simulacro.vista.transform.position;
            yield return null;
        }
    }

    IEnumerator Pausa(float segundos)
    {
        direccion = Vector3.zero;
        yield return new WaitForSeconds(segundos);
    }

    IEnumerator Ir(Vector3 objetivo)
    {
        if (!NavMesh.SamplePosition(objetivo,out var destino,1.4f,NavMesh.AllAreas))
        {
            Fallar("No hay NavMesh en " + objetivo);
            yield break;
        }
        float vencer = Time.time + 52f;
        var ruta = new NavMeshPath();
        while (!simulacro.Terminado && Time.time < vencer)
        {
            Vector3 actual = simulacro.Jugador.position;
            if (Vector3.Distance(actual, destino.position) < .36f) break;
            if (!NavMesh.SamplePosition(actual,out var inicio,1.65f,NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(inicio.position,destino.position,NavMesh.AllAreas,ruta) ||
                ruta.status != NavMeshPathStatus.PathComplete)
            {
                Fallar($"No hay recorrido de {actual} a {destino.position}.");
                yield break;
            }

            Vector3[] esquinas = ruta.corners;
            for (int i = 1; i < esquinas.Length; i++)
            {
                Vector3 esquina = esquinas[i];
                float vencerEsquina = Time.time + 7.5f;
                while (Time.time < vencerEsquina && !simulacro.Terminado)
                {
                    Vector3 distancia = esquina - simulacro.Jugador.position;
                    Vector3 horizontal = Vector3.ProjectOnPlane(distancia,Vector3.up);
                    if (horizontal.magnitude < (i == esquinas.Length - 1 ? .23f : .19f)) break;
                    direccion = horizontal.normalized * Mathf.Clamp(horizontal.magnitude * 2f,.26f,1f);
                    mira = new Vector3(direccion.x,-.075f,direccion.z);
                    correr = (prueba || falloEsperado) && horizontal.magnitude > 1.1f;
                    yield return null;
                }
                if (Time.time >= vencerEsquina) break;
            }
        }
        direccion = Vector3.zero;
        correr = false;
        if (!simulacro.Terminado && Vector3.Distance(simulacro.Jugador.position,destino.position) >= .50f)
            Fallar($"No se llegó a {destino.position}. Posición final {simulacro.Jugador.position}.");
    }

    static float LargoRuta(Vector3 a, Vector3 b)
    {
        var ruta = new NavMeshPath();
        if (!NavMesh.SamplePosition(a,out var inicio,.8f,NavMesh.AllAreas) ||
            !NavMesh.SamplePosition(b,out var fin,.8f,NavMesh.AllAreas) ||
            !NavMesh.CalculatePath(inicio.position,fin.position,NavMesh.AllAreas,ruta) ||
            ruta.status != NavMeshPathStatus.PathComplete) return -1;
        float total = 0;
        var puntos = ruta.corners;
        for (int i=1;i<puntos.Length;i++) total+=Vector3.Distance(puntos[i-1],puntos[i]);
        return total;
    }

    IEnumerator Grabar()
    {
        var fin = new WaitForEndOfFrame();
        var pausa = new WaitForSecondsRealtime(1f/20f);
        while (grabando)
        {
            yield return fin;
            ScreenCapture.CaptureScreenshot(Path.Combine(directorio,$"ficct-{fotograma++:00000}.png"));
            yield return pausa;
        }
    }

    void Fallar(string mensaje)
    {
        fallo = true;
        Debug.LogError("[FICCT][PRUEBA] " + mensaje);
        Salir(mensaje, 2);
    }

    void Salir(string mensaje,int resultado)
    {
        grabando = false;
        Debug.Log("[FICCT] " + mensaje);
        Application.Quit(resultado);
    }

    void OnDestroy()
    {
        Conduce = false;
        Rociar = false;
    }
}

