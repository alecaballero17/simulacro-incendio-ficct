using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public sealed class SimulacroFicct : MonoBehaviour
{
    public ControladorPrimeraPersona controlador;
    public InteractorJugador interactor;
    public Camera vista;
    public Fuego[] focos;
    public PersonaFicct[] personas;
    public IngenieroKevin kevin;
    public TMP_Text estadoKevin;
    public BloqueoRuta bloqueo;
    public SenalEstado senalPrincipal;
    public SenalEstado[] senalesAlternas;
    public Light[] lucesNormales;
    public Light[] lucesEmergencia;
    public Light sol;
    public AudioSource alarma;
    public ParticleSystem chorro;
    public GameObject extintorMano;
    public Transform patio;
    public Vector3 semiextensionPatio = new Vector3(4.5f, 2f, 3f);
    public float limite = 260f;
    public float cierreEn = 19f;
    public TMP_Text estado;
    public TMP_Text relojHud;
    public TMP_Text rescatesHud;
    public TMP_Text patioHud;
    public GameObject tarjetaAviso;
    public UnityEngine.UI.Image indicadorEstado;
    public UnityEngine.UI.Image barraExtintor;
    public TMP_Text objetivos;
    public TMP_Text aviso;
    public TMP_Text salud;
    public TMP_Text herramienta;
    public ResultadosFicct panelResultados;
    public Transform botiquin;
    public GameObject reticula;
    public UnityEngine.UI.Image barra;
    public UnityEngine.UI.Image overlayHumo;

    public bool Emergencia { get; private set; }
    public bool Atendiendo { get; private set; }
    public int Atendidas { get; private set; }
    public bool Terminado { get; private set; }
    public bool Exito { get; private set; }
    public bool RutaCerrada { get; private set; }
    public bool Equipado { get; private set; }
    public int Rescatadas { get; private set; }
    public int Evacuadas { get; private set; }
    public int Apagados { get; private set; }
    public float Tiempo { get; private set; }
    public float Vida { get; private set; } = 100f;
    public float Carga { get; private set; } = 100f;
    public Transform Jugador => controlador.transform;

    float avisoHasta;
    float esperaPatio;
    float enfriamiento;
    Fuego focoRociado;

    void Start()
    {
        panelResultados.gameObject.SetActive(false);
        extintorMano.SetActive(false);
        senalPrincipal.MostrarNormal("SALIDA PRINCIPAL");
        foreach (var senal in senalesAlternas) senal.MostrarNormal(NombreRuta(senal));
        Avisar("Localiza el pulsador rojo. Inspecciona las rutas antes de activar la alarma.");
        RefrescarHUD();
    }

    public void IniciarEmergencia()
    {
        if (Emergencia || Terminado) return;
        Emergencia = true;
        alarma.Play();
        sol.intensity *= 0.7f;
        foreach (var luz in lucesNormales) luz.enabled = false;
        foreach (var luz in lucesEmergencia) luz.enabled = true;
        senalPrincipal.MostrarEmergencia("EVACUAR");
        foreach (var senal in senalesAlternas) senal.MostrarEmergencia(NombreRuta(senal));
        foreach (var persona in personas) persona.Alarma();
        Avisar("Alarma activada. Rescata a tres personas y llega al patio.");
        Debug.Log("[FICCT] Alarma activada");
    }

    public void RecogerExtintor()
    {
        Equipado = true;
        extintorMano.SetActive(true);
        Avisar("Extintor equipado. Mantén clic izquierdo apuntando a un foco pequeño.");
    }

    public bool PuedeAtender(PersonaFicct persona) =>
        Emergencia && !Terminado && !Atendiendo && !persona.Auxilio.Atendida;

    public void Atender(PersonaFicct persona)
    {
        if (PuedeAtender(persona)) StartCoroutine(EntregarBotiquin(persona));
    }

    System.Collections.IEnumerator EntregarBotiquin(PersonaFicct persona)
    {
        Atendiendo = true;
        Avisar($"Entregando un botiquín a {persona.nombreVisible}…");
        yield return persona.Auxilio.RecibirBotiquin(botiquin, vista);
        Atendidas++;
        Atendiendo = false;
    }

    public void RegistrarLlegada(PersonaFicct persona)
    {
        Evacuadas++;
        if (!persona.Guiada) return;
        Rescatadas++;
        Avisar($"{persona.nombreVisible} llegó al patio. Rescates {Rescatadas}/3.");
        Debug.Log($"[FICCT] Rescate {Rescatadas}: {persona.nombreVisible}");
    }

    public bool DentroDelPatio(Vector3 posicion)
    {
        Vector3 d = posicion - patio.position;
        return Mathf.Abs(d.x) <= semiextensionPatio.x &&
            Mathf.Abs(d.y) <= semiextensionPatio.y &&
            Mathf.Abs(d.z) <= semiextensionPatio.z;
    }

    public void Avisar(string mensaje)
    {
        aviso.text = mensaje;
        tarjetaAviso.SetActive(true);
        avisoHasta = Time.time + 3.8f;
    }

    void Update()
    {
        if (Terminado)
        {
            if (Keyboard.current?.rKey.wasPressedThisFrame == true)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            if (Application.isEditor) Cursor.lockState = CursorLockMode.None;
            else Application.Quit();
        }

        if (Equipado)
        {
            UsarExtintor(Mouse.current?.leftButton.isPressed == true || DemoFicct.Rociar);
        }

        if (Emergencia) ActualizarEmergencia();
        RefrescarHUD();
    }

    void ActualizarEmergencia()
    {
        Tiempo += Time.deltaTime;
        if (!RutaCerrada && Tiempo >= cierreEn)
        {
            RutaCerrada = true;
            bloqueo.Bloquear();
            senalPrincipal.MostrarCerrada();
            Avisar("Salida principal bloqueada. Usa la salida de emergencia al sur.");
            Debug.Log("[FICCT] Ruta principal cerrada");
        }

        foreach (var luz in lucesEmergencia)
            luz.intensity = 4.0f + Mathf.PingPong(Time.time * 2.3f, 1f) * 1.8f;

        float exposicion = 0f;
        foreach (var foco in focos)
        {
            if (Tiempo >= foco.retraso) foco.Encender();
            exposicion = Mathf.Max(exposicion, foco.Exposicion(Jugador.position, controlador.Agachado));
        }

        Vida = Mathf.Max(0f, Vida - exposicion * Time.deltaTime);
        overlayHumo.color = new Color(0.34f, 0.22f, 0.16f, Mathf.MoveTowards(
            overlayHumo.color.a, exposicion > 0 ? 0.27f : 0f, Time.deltaTime * 0.55f));

        if (Vida <= 0f) { Terminar(false, "La exposición al humo y al fuego agotó tu salud."); return; }
        if (Tiempo >= limite) { Terminar(false, "Se agotó el tiempo de evacuación."); return; }

        if (!DentroDelPatio(Jugador.position))
        {
            esperaPatio = 0f;
            return;
        }

        if (Rescatadas >= 3) { Terminar(true, "Llegaste al punto de encuentro con las tres personas."); return; }
        int guiadas = 0;
        foreach (var persona in personas)
            if (persona.Guiada) guiadas++;
        if (guiadas == 3)
        {
            if (esperaPatio == 0f) Avisar("Espera en el patio a que lleguen las personas que te siguen.");
            esperaPatio += Time.deltaTime;
        }
        else
        {
            esperaPatio += Time.deltaTime;
            if (esperaPatio >= 3f) Terminar(false, "Llegaste al patio sin guiar a las tres personas.");
        }
    }

    void UsarExtintor(bool disparar)
    {
        if (!disparar || Carga <= 0f)
        {
            if (chorro.isEmitting) chorro.Stop();
            focoRociado = null;
            enfriamiento = 0f;
            return;
        }

        if (!chorro.isEmitting) chorro.Play();
        Carga = Mathf.Max(0f, Carga - 9f * Time.deltaTime);
        Fuego foco = null;
        Ray rayo = new Ray(vista.transform.position, vista.transform.forward);
        foreach (var impacto in Physics.RaycastAll(rayo, 5f, ~0, QueryTriggerInteraction.Collide))
        {
            var candidato = impacto.collider.GetComponentInParent<Fuego>();
            if (candidato == null || !candidato.Encendido) continue;
            if (Physics.Raycast(rayo, impacto.distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
            foco = candidato;
            break;
        }

        if (foco != focoRociado)
        {
            focoRociado = foco;
            enfriamiento = 0f;
            if (foco != null && foco.grande) Avisar("Fuego grande. Busca otra ruta y evacúa.");
        }

        if (foco == null || foco.grande) return;
        enfriamiento += Time.deltaTime;
        if (enfriamiento >= 1.05f && foco.Apagar())
        {
            Apagados++;
            Avisar("Foco pequeño controlado.");
            Debug.Log("[FICCT] Foco pequeño apagado");
        }
    }

    string EstadoKevin => kevin.ASalvo ? "A salvo en el patio" : Emergencia ? "En camino al patio" : "Mascota de la FICCT";

    static string NombreRuta(SenalEstado senal) =>
        senal.name.Contains("ESCALERAS") ? "ESCALERAS" : senal.name.Contains("PATIO") ? "PATIO SUR" : "SALIDA SUR";

    void RefrescarHUD()
    {
        estado.text = Emergencia ? "EVACUACIÓN" : "FICCT";
        indicadorEstado.color = Emergencia ? new Color(1f, .47f, .33f) : new Color(.36f, .89f, .72f);
        relojHud.text = Emergencia
            ? System.TimeSpan.FromSeconds(Mathf.Max(0, Mathf.Ceil(limite - Tiempo))).ToString(@"mm\:ss")
            : "—";
        rescatesHud.text = $"{Rescatadas}/3";
        patioHud.text = $"{Evacuadas}/{personas.Length}";
        objetivos.text = !Emergencia ? "Activa el pulsador de alarma" :
            RutaCerrada ? "Salida de emergencia · sur" : "Guía a los heridos al patio";
        salud.text = $"{Vida:0}%";
        barra.fillAmount = Vida / 100f;
        barra.color = Vida > 30 ? new Color(.36f, .88f, .71f) : new Color(1f, .45f, .37f);
        herramienta.text = Equipado ? $"<b>EXTINTOR</b>      {Carga:0}%\nClic izq.   Rociar" : "E   Interactuar      C   Agacharse";
        barraExtintor.gameObject.SetActive(Equipado);
        barraExtintor.fillAmount = Carga / 100f;
        if (kevin != null && estadoKevin != null)
            estadoKevin.text = $"<b>Ingeniero Kevin</b>\n{EstadoKevin}";
        if (Time.time > avisoHasta && tarjetaAviso.activeSelf) tarjetaAviso.SetActive(false);
    }

    void Terminar(bool exito, string motivo)
    {
        Terminado = true;
        Exito = exito;
        alarma.Stop();
        chorro.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        controlador.enabled = false;
        interactor.enabled = false;
        reticula.SetActive(false);
        panelResultados.Mostrar(this, motivo, kevin == null ? "—" : EstadoKevin);
        Debug.Log($"[FICCT] Resultado: éxito={Exito}; tiempo={Tiempo:F1}; rescates={Rescatadas}; patio={Evacuadas}; extintor={Apagados}");
    }
}

