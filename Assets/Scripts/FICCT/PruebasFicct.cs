using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed class PruebasFicct : MonoBehaviour
{
    public SimulacroFicct simulacro;
    static bool reiniciando;

    IEnumerator Start()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-ficct-test-mateo") >= 0)
        {
            yield return ProbarMateo();
            yield break;
        }
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-ficct-test-seguridad") < 0) yield break;
        yield return null;
        if (reiniciando)
        {
            SiguientePartida();
            yield break;
        }

        var jugador = simulacro.controlador;
        var capsula = jugador.GetComponent<CharacterController>();
        var origen = jugador.transform.position;
        for (int nivel = 0; nivel < 4; nivel++)
        {
            float y = .05f + 3.6f * nivel;
            if (!Barrera(capsula, new Vector3(-.55f,y,0), Vector3.forward, 2.25f, "tabique aula piso " + (nivel+1))) yield break;
            if (!Barrera(capsula, new Vector3(10.6f,y,3), Vector3.right, 12f, "fachada este piso " + (nivel+1))) yield break;
            if (!Barrera(capsula, new Vector3(-5.1f,y,-1.2f), Vector3.left, 6.3f, "muro de escaleras piso " + (nivel+1))) yield break;
            if (nivel == 3) continue;
            if (!Barrera(capsula,new Vector3(-10.1f,y+.87f,-1.45f),Vector3.right,9.15f,"baranda ida tramo "+(nivel+1))) yield break;
            if (!Barrera(capsula,new Vector3(-8.05f,y+2.68f,-1.45f),Vector3.left,9.15f,"baranda retorno tramo "+(nivel+1))) yield break;
            if (!Barrera(capsula,new Vector3(-8.8f,y+1.8f,1.92f),Vector3.forward,2.79f,"descanso tramo "+(nivel+1))) yield break;
        }

        if (!Barrera(capsula,new Vector3(0,.05f,-22.6f),Vector3.back,24f,"perímetro sur") ||
            !Barrera(capsula,new Vector3(0,.05f,10),Vector3.forward,11f,"perímetro norte") ||
            !Barrera(capsula,new Vector3(-12.8f,.05f,-2),Vector3.left,14f,"perímetro oeste") ||
            !Barrera(capsula,new Vector3(16.6f,.05f,-2),Vector3.right,18f,"perímetro este")) yield break;

        jugador.Teletransportar(origen);
        yield return null;
        if (!LucesNormalesActivas())
        {
            Fallar("La partida no empezó con las luces normales y la luz de día encendidas.");
            yield break;
        }
        simulacro.IniciarEmergencia();
        var encendidas = Array.FindAll(FindObjectsByType<Light>(), luz => luz.isActiveAndEnabled);
        if (encendidas.Length != simulacro.lucesEmergencia.Length || simulacro.lucesEmergencia.Length == 0 ||
            Array.Exists(encendidas, luz => Array.IndexOf(simulacro.lucesEmergencia, luz) < 0))
        {
            Fallar("Al sonar la alarma deben quedar encendidas solo las luces de emergencia.");
            yield break;
        }
        Debug.Log($"[FICCT][SEGURIDAD] Luz de día y luces normales apagadas. Solo {encendidas.Length} luces de emergencia encendidas.");
        jugador.Teletransportar(simulacro.patio.position + Vector3.up * .07f);
        float hasta = Time.time + 7.5f;
        while (!simulacro.Terminado && Time.time < hasta) yield return null;
        if (!simulacro.Terminado || !simulacro.panelResultados.gameObject.activeSelf)
        {
            Fallar("No se abrió la pantalla final antes de probar R.");
            yield break;
        }

        Keyboard teclado = InputSystem.AddDevice<Keyboard>();
        reiniciando = true;
        InputSystem.QueueStateEvent(teclado, new KeyboardState(Key.R));
        yield return new WaitForSecondsRealtime(4f);
        Fallar("La pulsación real de R no recargó la escena.");
    }

    IEnumerator ProbarMateo()
    {
        yield return null;
        var mateo = Array.Find(simulacro.personas, persona => persona.nombreVisible == "Mateo");
        if (mateo == null) { Fallar("Mateo no está en la escena."); yield break; }

        simulacro.IniciarEmergencia();
        var jugador = simulacro.controlador;
        jugador.enabled = false;
        var camara = simulacro.vista.transform;
        var objetivo = mateo.Auxilio.Interaccion;
        Vector3 torso = mateo.cuerpo.TransformPoint(new Vector3(0,1.10f,0));
        Vector3 lugar = mateo.transform.position;

        foreach (int sentido in new[] { -1, 1 })
        {
            jugador.Teletransportar(lugar + new Vector3(0,.02f,sentido*1.24f));
            Physics.SyncTransforms();
            camara.LookAt(torso);
            if (!simulacro.interactor.TieneEnMira(objetivo))
            {
                Fallar("El tronco visible de Mateo no se detectó desde el lado " + sentido);
                yield break;
            }
        }

        bool fueraCapsula = false;
        foreach (float offset in new[] { .22f, -.22f, .31f, -.31f, .40f, -.40f })
        {
            camara.LookAt(mateo.cuerpo.TransformPoint(new Vector3(offset,1.10f,0)));
            var raya = new Ray(camara.position,camara.forward);
            bool detectadoAntes = Physics.Raycast(raya,out var impacto,2.7f,1,QueryTriggerInteraction.Ignore) &&
                impacto.collider.GetComponentInParent<InteraccionFicct>() == objetivo;
            if (detectadoAntes || !simulacro.interactor.TieneEnMira(objetivo)) continue;
            fueraCapsula = true;
            break;
        }

        if (!fueraCapsula) { Fallar("No se reprodujo una mira sobre Mateo fuera de su cápsula."); yield break; }
        var obstaculo = new GameObject("Pared temporal de prueba");
        obstaculo.transform.position = Vector3.Lerp(camara.position,torso,.50f);
        obstaculo.AddComponent<BoxCollider>().size = new Vector3(1.15f,1.5f,.15f);
        Physics.SyncTransforms();
        if (simulacro.interactor.TieneEnMira(objetivo))
        {
            Fallar("Se detectó a Mateo a través de la pared de prueba.");
            yield break;
        }
        obstaculo.SetActive(false);
        Destroy(obstaculo);
        Physics.SyncTransforms();

        var teclado = InputSystem.AddDevice<Keyboard>();
        InputSystem.QueueStateEvent(teclado,new KeyboardState(Key.E));
        float hasta = Time.time + 4f;
        while (!mateo.Guiada && Time.time < hasta) yield return null;
        if (!mateo.Guiada || !mateo.Auxilio.Atendida)
        {
            Fallar("E no entregó el botiquín a Mateo desde atrás.");
            yield break;
        }

        Debug.Log("[FICCT][SEGURIDAD] Mateo visible desde ambos lados y atendido con E desde atrás, fuera de la cápsula original. La pared bloquea la interacción.");
        Application.Quit(0);
    }

    bool Barrera(CharacterController capsula, Vector3 origen, Vector3 direccion, float limite, string zona)
    {
        simulacro.controlador.Teletransportar(origen);
        Physics.SyncTransforms();
        bool contacto = false;
        for (int i=0;i<18;i++)
        {
            CollisionFlags impacto = capsula.Move(direccion * .24f);
            contacto |= (impacto & CollisionFlags.Sides) != 0;
        }

        float posicion = Vector3.Dot(capsula.transform.position,direccion);
        if (!contacto || posicion > limite - .10f)
        {
            Fallar($"{zona}: posición después del choque {capsula.transform.position}.");
            return false;
        }

        Debug.Log($"[FICCT][SEGURIDAD] Bloqueo correcto en {zona}");
        return true;
    }

    bool LucesNormalesActivas() =>
        simulacro.sol.isActiveAndEnabled &&
        Array.TrueForAll(simulacro.lucesNormales, luz => luz.isActiveAndEnabled) &&
        Array.TrueForAll(simulacro.lucesEmergencia, luz => !luz.isActiveAndEnabled);

    void SiguientePartida()
    {
        if (simulacro.Emergencia || simulacro.Terminado || simulacro.Tiempo != 0 ||
            simulacro.Atendidas != 0 || simulacro.Rescatadas != 0 || simulacro.Vida != 100 ||
            simulacro.panelResultados.gameObject.activeSelf || !simulacro.controlador.enabled ||
            !LucesNormalesActivas())
        {
            Fallar("R abrió la escena, pero alguna variable de partida quedó activa.");
            return;
        }
        Debug.Log("[FICCT][SEGURIDAD] R recargó la escena completa y restauró la partida inicial.");
        Application.Quit(0);
    }

    static void Fallar(string mensaje)
    {
        Debug.LogError("[FICCT][SEGURIDAD] " + mensaje);
        Application.Quit(2);
    }
}
