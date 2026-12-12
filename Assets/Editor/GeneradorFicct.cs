using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public sealed partial class GeneradorFicct
{
    const string Escena = "Assets/Scenes/FICCT.unity";
    const string AssetsGenerados = "Assets/FICCT";
    const float Altura = 3.6f;
    static readonly float[] LimitesAulas = { -6.3f, -0.15f, 5.95f, 12f };
    static readonly float[] Accesos = { -3.15f, 3.05f, 9.05f };

    readonly Dictionary<string, Material> materiales = new();
    readonly List<Light> normales = new();
    readonly List<Light> emergencia = new();
    readonly List<SenalEstado> alternas = new();
    Transform edificio;
    Transform detalles;
    TMP_FontAsset fuente;
    Material muro, zocalo, piso, acento, vidrio, metal, madera, hormigon, verde, claro, negro, rojo;
    SimulacroFicct simulacro;
    Transform camara;
    InteraccionFicct boton;
    InteraccionFicct extintor;

    [MenuItem("FICCT/Generar escena")]
    public static void Generar()
    {
        new GeneradorFicct().Crear();
    }

    [MenuItem("FICCT/Compilar Windows x64")]
    public static void Compilar()
    {
        if (!File.Exists(Escena)) Generar();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
        PlayerSettings.productName = "Simulacro FICCT";
        PlayerSettings.companyName = "Programación Gráfica";
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        string salida = Path.GetFullPath("Entregables/Windows/Simulacro FICCT.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(salida));
        var reporte = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Escena },
            locationPathName = salida,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (reporte.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Falló la compilación de FICCT: " + reporte.summary.result);
        Debug.Log($"[FICCT] Build Windows x64: {salida} ({reporte.summary.totalSize:N0} bytes)");
    }

    public static void GenerarYCompilar()
    {
        Generar();
        Compilar();
    }

    void Crear()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!Directory.Exists(AssetsGenerados)) AssetDatabase.CreateFolder("Assets", "FICCT");
        fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (fuente == null) throw new InvalidOperationException("No se encontró la fuente TextMesh Pro del proyecto.");
        edificio = Grupo("FICCT · Arquitectura", null, Vector3.zero);
        detalles = Grupo("FICCT · Mobiliario y señalización", null, Vector3.zero);
        simulacro = new GameObject("Simulacro · Estado y misiones").AddComponent<SimulacroFicct>();

        muro = ColorMaterial("Yeso", "#DBD9CA");
        zocalo = ColorMaterial("Petróleo", "#196267");
        piso = ColorMaterial("Terrazo", "#A8ACA4");
        acento = ColorMaterial("Azulejo", "#1F888A");
        vidrio = ColorMaterial("Ventana", "#6CAAB6");
        vidrio.SetFloat("_Smoothness", 0.88f);
        metal = ColorMaterial("Aluminio", "#465D62");
        madera = ColorMaterial("Madera", "#BB8757");
        hormigon = ColorMaterial("Hormigón", "#B9B7A9");
        verde = ColorMaterial("Jardín", "#526C41");
        claro = ColorMaterial("Marfil", "#F1EBDA");
        negro = ColorMaterial("Carbón", "#24373C");
        rojo = ColorMaterial("Seguridad", "#BF382C");
        PrepararEntorno();
        Patio();
        for (int nivel = 0; nivel < 4; nivel++) Planta(nivel);
        CubrirEdificio();
        CrearJardin();
        Salidas();
        ProtegerEscaleras(edificio);
        HornearNavegacion();
        CrearJugador();
        PrepararEmergencia();
        CrearPersonas();
        CrearHUD();
        AplicarMejoras();
        simulacro.lucesNormales = normales.ToArray();
        simulacro.lucesEmergencia = emergencia.ToArray();
        simulacro.senalesAlternas = alternas.ToArray();
        AmbientarAtardecer();

        var demo = simulacro.gameObject.AddComponent<DemoFicct>();
        demo.simulacro = simulacro;
        demo.alarma = boton;
        demo.extintor = extintor;
        demo.apoyoExtintor = new Vector3(-1.25f, 0.08f, -0.48f);
        demo.puntoSalida = new Vector3(9.0f, 0.08f, -7.4f);
        demo.guias = Array.FindAll(simulacro.personas, p => p.necesitaAyuda);
        demo.focoPequeno = simulacro.focos[0];
        demo.focoGrande = simulacro.focos[1];

        EditorSceneManager.SaveScene(escena, Escena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
        Selection.activeObject = simulacro.gameObject;
        AssetDatabase.SaveAssets();
        Debug.Log($"[FICCT] Escena generada: 4 plantas, {simulacro.personas.Length} personas, NavMesh y 2 salidas.");
    }

    void PrepararEntorno()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex("#83969C");
        RenderSettings.fog = true;
        RenderSettings.fogColor = Hex("#ABC7CD");
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.005f;
        var sol = Grupo("Luz de día", null, Vector3.zero).gameObject.AddComponent<Light>();
        sol.type = LightType.Directional;
        sol.color = Hex("#FFF3DC");
        sol.intensity = 1.05f;
        sol.shadows = LightShadows.Soft;
        sol.transform.rotation = Quaternion.Euler(47f, 33f, 0f);
        simulacro.sol = sol;
    }

    void Patio()
    {
        Cubo(edificio, "Patio sur", new Vector3(3, -0.18f, -16.5f), new Vector3(34, .36f, 15), hormigon);
        Cubo(edificio, "Paso exterior este", new Vector3(15, -.18f, 1), new Vector3(6, .36f, 20), hormigon);
        Cubo(edificio, "Paso exterior oeste", new Vector3(-13, -.18f, 1), new Vector3(2, .36f, 20), hormigon);
        Cubo(edificio, "Paso exterior norte", new Vector3(0, -.18f, 10), new Vector3(24, .36f, 2), hormigon);
        Cubo(edificio, "Cerca sur", new Vector3(3, 1.1f, -24), new Vector3(34, 2.2f, .25f), zocalo);
        Cubo(edificio, "Cerca norte", new Vector3(2, 1.1f, 11), new Vector3(32, 2.2f, .25f), zocalo);
        Cubo(edificio, "Cerca oeste", new Vector3(-14, 1.1f, -6.5f), new Vector3(.23f, 2.2f, 35), zocalo);
        Cubo(edificio, "Cerca este", new Vector3(18, 1.1f, -6.5f), new Vector3(.23f, 2.2f, 35), zocalo);
        Cubo(edificio, "Cierre lateral del patio", new Vector3(19, 1.1f, -16.5f), new Vector3(.23f, 2.2f, 15), zocalo);

        simulacro.patio = Grupo("Zona segura", detalles, new Vector3(9.2f, 0f, -17f));
        Cubo(simulacro.patio, "Pavimento verde", new Vector3(9.2f, .021f, -17), new Vector3(9, .04f, 6),
            ColorMaterial("Zona segura", "#478A59"), false);
        for (int i = 0; i < 5; i++)
        {
            Cubo(detalles, "Marca de reunión", new Vector3(5 + i * 2.05f, .049f, -14.1f), new Vector3(.95f, .015f, .16f), claro, false);
            Cubo(detalles, "Marca de reunión", new Vector3(5 + i * 2.05f, .049f, -19.9f), new Vector3(.95f, .015f, .16f), claro, false);
        }

        Cubo(detalles, "Poste punto de encuentro", new Vector3(9.2f, 1.3f, -20.25f), new Vector3(.12f, 2.6f, .12f), metal);
        Placa(detalles, "PUNTO DE ENCUENTRO", new Vector3(9.2f, 2.21f, -20.2f), 3.8f, .57f, 180, zocalo);
        Placa(detalles, "FICCT   /   PATIO SUR", new Vector3(2f, 3.02f, -9.13f), 5.7f, .51f, 0, zocalo);
    }

    void Planta(int nivel)
    {
        float y = nivel * Altura;
        Transform planta = Grupo($"Piso {nivel + 1}", edificio, Vector3.up * y);
        if (nivel == 0)
            Loseta(planta, -12, 12, -9, 9, y, piso);
        else
        {
            Loseta(planta, -6.3f, 12, -9, 9, y, piso);
            Loseta(planta, -12, -6.3f, -9, -4.5f, y, piso);
            Loseta(planta, -12, -6.3f, 2.8f, 9, y, piso);
        }

        ExteriorHorizontal(planta, -9, y, nivel == 0);
        ExteriorHorizontal(planta, 9, y, false);
        ExteriorVertical(planta, -12, y, false);
        ExteriorVertical(planta, 12, y, nivel == 0);

        for (int lado = -1; lado <= 1; lado += 2)
        {
            float z = 2.25f * lado;
            for (int aula = 0; aula < 3; aula++)
            {
                float centro = Accesos[aula];
                ParedX(planta, LimitesAulas[aula], centro - 1.02f, z, y, muro);
                ParedX(planta, centro + 1.02f, LimitesAulas[aula + 1], z, y, muro);
                Cubo(planta, "Dintel", new Vector3(centro, y + 2.72f, z), new Vector3(2.04f, .86f, .19f), muro);
                Marco(planta, new Vector3(centro, y, z), 2.04f, 2.31f, 0);
                bool salida = nivel == 0 && lado < 0 && aula == 2;
                bool laboratorio = nivel == 2 && lado > 0 && aula == 1;
                string nombre = salida ? "PASO SUR" : laboratorio ? "LABORATORIO" : $"AULA {nivel + 1}{(lado < 0 ? 0 : 3) + aula + 1:00}";
                if (!salida) Placa(detalles, nombre, new Vector3(centro, y + 2.58f, z - lado * .124f), 1.75f, .28f, lado > 0 ? 0 : 180, zocalo);

                if (!salida) AmueblarAula(y, lado, aula, laboratorio);
                if (aula > 0)
                {
                    float x = LimitesAulas[aula];
                    Cubo(planta, "Tabique de aula", new Vector3(x, y + 1.58f, lado * 5.62f), new Vector3(.17f, 3.16f, 6.75f), muro);
                }
            }
        }

        Cubo(planta, "Muro lateral del área docente", new Vector3(-6.3f, y + 1.58f, 5.62f), new Vector3(.17f, 3.16f, 6.75f), muro);
        Cubo(planta, "Separación de escalera", new Vector3(-6.3f, y + 1.58f, -.85f), new Vector3(.17f, 3.16f, 6.3f), muro);
        Cubo(planta, "Muro lateral sur", new Vector3(-6.3f, y + 1.58f, -8.04f), new Vector3(.17f, 3.16f, 1.92f), muro);
        if (nivel < 3) Escalera(planta, y);
        Cubo(planta, "Borde de descanso norte", new Vector3(-9.15f, y + .62f, 2.87f), new Vector3(5.35f, 1.24f, .12f), vidrio);
        if (nivel == 3)
            Cubo(planta, "Baranda piso superior", new Vector3(-10.55f, y + .58f, -4.45f), new Vector3(2.5f, 1.16f, .10f), vidrio);

        Placa(detalles, $"PISO  {nivel + 1}", new Vector3(-6.16f, y + 2.28f, .15f), 2.4f, .55f, 270, zocalo);
        Placa(detalles, "ESCALERAS", new Vector3(-6.17f, y + 2.47f, -5.06f), 1.67f, .36f, 270, zocalo);
        for (int i = 0; i < 5; i++)
            Cubo(detalles, "Banda de circulación", new Vector3(-4.3f + i * 3.4f, y + .012f, -1.4f), new Vector3(2.5f, .016f, .078f), acento, false);

        foreach (float x in new[] { -4.3f, 1.9f, 8.1f })
        {
            Luminaria(planta, new Vector3(x, y + 2.91f, 0), false, true);
            Luminaria(planta, new Vector3(x, y + 2.89f, 1.54f), true, false);
        }
        Luminaria(planta, new Vector3(-8.55f, y + 2.95f, -5.40f), false, true);
        Luminaria(planta, new Vector3(-8.55f, y + 2.88f, -4.96f), true, false);
        Luminaria(planta, new Vector3(-9.03f, y + 2.85f, 1.95f), true, false);
        if (nivel > 0)
            alternas.Add(Senal(detalles, "HACIA ESCALERAS", new Vector3(-5.92f, y+2.68f, -3.87f), 1.65f, 270));
    }

    void ExteriorHorizontal(Transform t, float z, float y, bool salida)
    {
        float cursor = -12;
        foreach (float x in new[] { -9f, -3.15f, 3.05f, 9.05f })
        {
            bool puerta = salida && x > 8;
            float ancho = puerta ? 1.46f : 1.88f;
            ParedX(t, cursor, x - ancho, z, y, muro);
            if (!puerta)
            {
                Cubo(t, "Antepecho", new Vector3(x, y + .51f, z), new Vector3(ancho * 2, 1.02f, .23f), muro);
                Cubo(t, "Vidrio exterior", new Vector3(x, y + 1.78f, z), new Vector3(ancho * 2, 1.52f, .14f), vidrio);
                for (int i = -1; i <= 1; i++)
                    Cubo(t, "Montante", new Vector3(x + i * (ancho - .04f), y + 1.78f, z), new Vector3(.075f, 1.59f, .23f), metal, false);
                Cubo(t, "Alféizar", new Vector3(x, y + 1.03f, z), new Vector3(ancho * 2, .09f, .33f), metal, false);
            }
            Cubo(t, "Viga exterior", new Vector3(x, y + 2.91f, z), new Vector3(ancho * 2, .68f, .23f), muro);
            cursor = x + ancho;
        }
        ParedX(t, cursor, 12, z, y, muro);
    }

    void ExteriorVertical(Transform t, float x, float y, bool salida)
    {
        foreach (var tramo in salida ? new[] { (-9f, -1.53f), (1.53f, 9f) } : new[] { (-9f, 9f) })
            Cubo(t, "Muro exterior", new Vector3(x, y + 1.61f, (tramo.Item1 + tramo.Item2) * .5f),
                new Vector3(.24f, 3.22f, tramo.Item2 - tramo.Item1), muro);
        if (salida)
            Cubo(t, "Viga salida principal", new Vector3(x, y + 2.88f, 0), new Vector3(.25f, .67f, 3.06f), muro);
    }

    void ParedX(Transform t, float a, float b, float z, float y, Material mat)
    {
        Cubo(t, "Muro", new Vector3((a + b) * .5f, y + 1.61f, z), new Vector3(b - a, 3.22f, .20f), mat);
        Cubo(t, "Zócalo", new Vector3((a + b) * .5f, y + .16f, z), new Vector3(b - a, .32f, .224f), zocalo, false);
    }

    void Marco(Transform t, Vector3 p, float ancho, float alto, float giro)
    {
        Transform marco = Grupo("Marco", t, p);
        marco.rotation = Quaternion.Euler(0, giro, 0);
        for (int lado = -1; lado <= 1; lado += 2)
        {
            var jamba = Cubo(marco, "Jamba", p, new Vector3(.12f, alto, .28f), metal, false);
            jamba.transform.localPosition = new Vector3(lado * ancho * .5f, alto * .5f, 0);
            jamba.transform.localRotation = Quaternion.identity;
        }
        var dintel = Cubo(marco, "Travesaño", p, new Vector3(ancho + .12f, .12f, .28f), metal, false);
        dintel.transform.localPosition = Vector3.up * alto;
        dintel.transform.localRotation = Quaternion.identity;
    }

    void Loseta(Transform t, float x1, float x2, float z1, float z2, float y, Material mat)
    {
        Cubo(t, "Losa", new Vector3((x1+x2)/2, y-.18f, (z1+z2)/2), new Vector3(x2-x1,.36f,z2-z1), mat);
    }

    void CubrirEdificio()
    {
        Loseta(edificio, -12.27f, 12.27f, -9.27f, 9.27f, 4*Altura, zocalo);
        for (int i = 0; i < 4; i++)
        {
            float y = (i + 1) * Altura - .18f;
            Cubo(edificio, "Franja de fachada", new Vector3(0, y, -9.12f), new Vector3(24.4f, .30f, .29f), acento, false);
        }
    }

    void Escalera(Transform t, float y)
    {
        Tramo(t, new Vector3(-10.55f, y, -4.57f), new Vector3(-10.55f, y + 1.8f, 1.68f));
        Tramo(t, new Vector3(-7.75f, y + 1.8f, 1.68f), new Vector3(-7.75f, y + 3.6f, -4.57f));
        Loseta(t, -11.85f, -6.46f, 1.54f, 2.8f, y + 1.8f, hormigon);
        Cubo(t, "Baranda del descanso", new Vector3(-9.15f, y+2.43f, 2.79f), new Vector3(5.4f, 1.15f, .10f), vidrio);
        Balaustre(t, new Vector3(-9.14f, y + 1.0f, -4.50f), new Vector3(-9.14f, y + 2.8f, 1.65f));
        Balaustre(t, new Vector3(-9.14f, y + 2.76f, 1.65f), new Vector3(-9.14f, y + 4.55f, -4.5f));
    }

    void Tramo(Transform t, Vector3 a, Vector3 b)
    {
        Vector3 avance = b - a;
        Quaternion rotacion = Quaternion.LookRotation(avance);
        var rampa = Cubo(t, "Colisión de escalera", (a + b) * .5f - rotacion * Vector3.up * .065f,
            new Vector3(2.50f, .13f, avance.magnitude + .16f), hormigon);
        rampa.transform.rotation = rotacion;
        rampa.GetComponent<MeshRenderer>().enabled = false;
        float largo = Mathf.Abs(avance.z) / 12;
        for (int i = 0; i < 12; i++)
        {
            Vector3 centro = Vector3.Lerp(a, b, (i + .5f) / 12f);
            Cubo(t, "Peldaño", centro - Vector3.up * .04f, new Vector3(2.50f, .13f, largo + .025f), hormigon, false);
            Cubo(t, "Contraste de peldaño", centro + new Vector3(0, .029f, -Mathf.Sign(avance.z) * largo * .43f),
                new Vector3(2.38f, .016f, .05f), metal, false);
        }
    }

    void Balaustre(Transform p, Vector3 a, Vector3 b)
    {
        var barra = Cubo(p, "Pasamanos", (a+b)*.5f, new Vector3(.075f, .076f, Vector3.Distance(a,b)), metal, false);
        barra.transform.rotation = Quaternion.LookRotation(b-a);
        for (int i=0; i<6; i++)
            Cubo(p, "Soporte pasamanos", Vector3.Lerp(a,b,i/5f) - Vector3.up*.47f, new Vector3(.065f,.94f,.065f), metal);
    }

    void AmueblarAula(float y, int lado, int aula, bool laboratorio)
    {
        float x = Accesos[aula];
        float z = 7.15f * lado;
        Transform sala = Grupo("Mobiliario", detalles, Vector3.zero);
        Cubo(sala, "Pizarra", new Vector3(x, y+1.73f, lado*8.77f), new Vector3(3.0f, 1.23f, .09f), negro, false);
        Cubo(sala, "Bandeja", new Vector3(x,y+1.1f,lado*8.69f), new Vector3(3.04f,.07f,.22f), metal,false);
        Cubo(sala, "Trazo en pizarra", new Vector3(x-.50f,y+1.83f,lado*8.716f), new Vector3(1.02f,.03f,.01f), claro,false);
        for (int fila=0; fila<2; fila++)
        {
            Mesa(sala, new Vector3(x-1.54f,y,(4.25f+fila*1.58f)*lado), lado, laboratorio);
            Mesa(sala, new Vector3(x+1.54f,y,(4.25f+fila*1.58f)*lado), lado, laboratorio);
        }
        Cubo(sala, "Mesa docente", new Vector3(x-1.62f,y+.43f,z), new Vector3(1.48f,.86f,.56f), madera);
        Cubo(sala, "Archivador", new Vector3(x+2.23f,y+.71f,7.63f*lado), new Vector3(.68f,1.42f,.62f), metal);
        for(int i=0; i<3; i++)
            Cubo(sala, "Tirador",new Vector3(x+2.23f,y+.35f+i*.39f,(7.63f-.32f)*lado),new Vector3(.20f,.04f,.045f),claro,false);
        Luminaria(sala, new Vector3(x,y+2.96f,lado*5.53f), false, true);
        Luminaria(sala, new Vector3(x+.93f,y+2.89f,lado*3.02f), true, false);
    }

    void Mesa(Transform sala, Vector3 p, int lado, bool laboratorio)
    {
        var mesa = Cubo(sala, "Tablero", p+Vector3.up*.74f, new Vector3(1.39f,.10f,.67f), laboratorio?claro:madera);
        foreach (int s in new[] { -1, 1 })
        foreach (int d in new[] { -1, 1 })
            Cubo(sala, "Pata", p+new Vector3(s*.62f,.35f,d*.26f), new Vector3(.085f,.70f,.085f), metal,false);
        Cubo(sala, "Asiento", p+new Vector3(0,.43f,-lado*.59f), new Vector3(.46f,.10f,.47f), acento,false);
        Cubo(sala, "Respaldo", p+new Vector3(0,.69f,-lado*.80f), new Vector3(.46f,.45f,.071f), acento,false);
        Cubo(sala, "Base de silla", p+new Vector3(0,.23f,-lado*.59f), new Vector3(.13f,.38f,.13f), metal,false);
        if (laboratorio)
        {
            Cubo(sala, "Monitor", p+new Vector3(.12f,1.03f,lado*.14f), new Vector3(.64f,.38f,.08f), negro,false);
            Cubo(sala, "Pantalla", p+new Vector3(.12f,1.04f,lado*.094f), new Vector3(.53f,.27f,.009f), vidrio,false);
            Cubo(sala, "Base de monitor", p+new Vector3(.12f,.84f,lado*.13f), new Vector3(.21f,.12f,.24f), metal,false);
        }
        else
            Cubo(sala, "Cuaderno", p+new Vector3(-.25f,.80f,.04f), new Vector3(.22f,.018f,.29f), claro,false);
    }

    void CrearJardin()
    {
        foreach (var p in new[] { new Vector3(-9,0,-14), new Vector3(-9,0,-21), new Vector3(-2,0,-20), new Vector3(15.5f,0,-21.7f) })
        {
            Cubo(detalles, "Jardinera", p+Vector3.up*.19f, new Vector3(2.63f,.38f,2.55f), zocalo);
            Cubo(detalles, "Césped", p+Vector3.up*.39f, new Vector3(2.37f,.06f,2.29f), verde,false);
            Cilindro(detalles,"Tronco",p+Vector3.up*1.3f,new Vector3(.26f,.99f,.26f),madera,false);
            Esfera(detalles,"Copa",p+Vector3.up*2.67f,new Vector3(1.82f,1.64f,1.62f),verde);
            Esfera(detalles,"Copa",p+new Vector3(.65f,2.38f,.2f),new Vector3(1.25f,1.09f,1.20f),ColorMaterial("Hojas claras","#708552"));
        }

        for(int i=0;i<7;i++)
            Cubo(detalles, "Guía hacia el patio",new Vector3(9.05f,.027f,-9.7f-i*.66f),new Vector3(.23f,.02f,.39f),verde,false);
        for (int i=0;i<3;i++)
        {
            Vector3 p = new Vector3(-5.5f+i*3.8f,0,-22.5f);
            Cubo(detalles,"Banco",p+Vector3.up*.51f,new Vector3(2.65f,.12f,.52f),madera);
            Cubo(detalles,"Respaldo",p+new Vector3(0,.75f,-.23f),new Vector3(2.65f,.36f,.09f),madera,false);
            Cubo(detalles,"Soporte",p+new Vector3(-1f,.25f,0),new Vector3(.18f,.50f,.43f),metal,false);
            Cubo(detalles,"Soporte",p+new Vector3(1f,.25f,0),new Vector3(.18f,.50f,.43f),metal,false);
        }
    }

    void Salidas()
    {
        Marco(edificio,new Vector3(12,0,0),3.02f,2.4f,90);
        Marco(edificio,new Vector3(9.05f,0,-9),2.91f,2.4f,0);
        simulacro.senalPrincipal=Senal(detalles,"SALIDA PRINCIPAL",new Vector3(11.84f,2.67f,0),2.55f,90);
        alternas.Add(Senal(detalles,"SALIDA DE EMERGENCIA",new Vector3(9.05f,2.60f,-8.84f),2.65f,180));
        alternas.Add(Senal(detalles,"PATIO SUR",new Vector3(9.05f,2.67f,-1.96f),2.05f,180));
        var puerta = Grupo("Puerta auxiliar", detalles, new Vector3(-5.67f, 0f, -8.91f)).gameObject.AddComponent<Puerta>();
        puerta.Desbloquear();
        Cubo(puerta.transform, "Hoja metálica", new Vector3(-5.11f,1.02f,-8.84f), new Vector3(1.12f,2.04f,.12f), metal);
        Cubo(puerta.transform, "Manija", new Vector3(-4.67f,1.0f,-8.72f), new Vector3(.16f,.055f,.12f), claro,false);
    }

    void HornearNavegacion(NavMeshSurface datos = null)
    {
        if (datos == null) datos = new GameObject("NavMesh · Cuatro niveles").AddComponent<NavMeshSurface>();
        datos.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        datos.layerMask = 1;
        datos.overrideVoxelSize = true;
        datos.voxelSize = .10f;
        datos.BuildNavMesh();
        if (datos.navMeshData == null) throw new InvalidOperationException("Unity no generó el NavMesh.");
        string ruta = AssetsGenerados + "/Navegacion.asset";
        var anterior = AssetDatabase.LoadAssetAtPath<NavMeshData>(ruta);
        if (anterior != null)
        {
            EditorUtility.CopySerialized(datos.navMeshData, anterior);
            datos.RemoveData();
            datos.navMeshData = anterior;
            datos.AddData();
        }
        else AssetDatabase.CreateAsset(datos.navMeshData,ruta);
        Vector3 muestra = new Vector3(-5.4f,.05f,-6f);
        for (int nivel = 0; nivel < 4; nivel++)
        {
            Vector3 inicio = muestra + Vector3.up * nivel * Altura;
            var rutaNav = new NavMeshPath();
            if (!NavMesh.SamplePosition(inicio,out var desde,.85f,NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(simulacro.patio.position,out var hasta,.95f,NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(desde.position,hasta.position,NavMesh.AllAreas,rutaNav) ||
                rutaNav.status != NavMeshPathStatus.PathComplete)
                throw new InvalidOperationException($"Sin ruta completa al patio desde el piso {nivel+1}: {inicio}");
            Debug.Log($"[FICCT] NavMesh: piso {nivel+1} conectado al patio, {rutaNav.corners.Length} esquinas.");
        }
    }

    void Luminaria(Transform p, Vector3 posicion, bool alarma, bool visible)
    {
        if (visible) Cubo(p, "Difusor", posicion+Vector3.up*.115f, new Vector3(1.23f,.075f,.29f), claro,false);
        var luz = Grupo(alarma?"Luz de emergencia":"Luz normal",p,posicion).gameObject.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = Hex(alarma?"#FF7767":"#FFF0CB");
        luz.range = alarma ? 10.8f : 8.9f;
        luz.intensity = alarma ? 3.5f : 3.75f;
        luz.enabled = !alarma;
        (alarma ? emergencia : normales).Add(luz);
        if (alarma) MontarBaliza(luz);
    }

    SenalEstado Senal(Transform p, string mensaje, Vector3 centro, float ancho, float giro)
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Mat_SenalSG.mat");
        var cartel = Placa(p,mensaje,centro,ancho,.35f,giro,mat);
        var senal=cartel.gameObject.AddComponent<SenalEstado>();
        Asignar(senal,"panel",cartel.GetChild(0).GetComponent<Renderer>());
        Asignar(senal,"texto",cartel.GetChild(1).GetComponent<TMP_Text>());
        return senal;
    }

    Transform Placa(Transform p,string mensaje,Vector3 centro,float ancho,float alto,float giro,Material material)
    {
        var cartel = Grupo(mensaje,p,centro);
        Cubo(cartel,"Panel",centro,new Vector3(ancho,alto,.045f),material,false);
        var texto=Grupo("Texto",cartel,centro + Vector3.back*.032f).gameObject.AddComponent<TextMeshPro>();
        texto.font=fuente;
        texto.text=mensaje;
        texto.fontSize=alto*8.4f;
        texto.alignment=TextAlignmentOptions.Center;
        texto.color=Color.white;
        texto.textWrappingMode=TextWrappingModes.NoWrap;
        texto.rectTransform.sizeDelta=new Vector2(ancho,alto);
        AjustarTextoDePlaca(texto);
        cartel.rotation=Quaternion.Euler(0,giro,0);
        return cartel;
    }

    Material ColorMaterial(string nombre,string color)
    {
        if (materiales.TryGetValue(nombre,out var existente)) return existente;
        string ruta=$"{AssetsGenerados}/{nombre}.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat == null)
        {
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat,ruta);
        }
        mat.SetColor("_BaseColor",Hex(color));
        mat.SetFloat("_Smoothness",.25f);
        EditorUtility.SetDirty(mat);
        materiales.Add(nombre,mat);
        return mat;
    }

    static Color Hex(string color)
    {
        if (!ColorUtility.TryParseHtmlString(color, out var valor)) throw new ArgumentException(color);
        return valor;
    }

    static Transform Grupo(string nombre,Transform padre,Vector3 posicion)
    {
        var grupo = new GameObject(nombre).transform;
        grupo.SetParent(padre,false);
        grupo.position=posicion;
        return grupo;
    }

    static GameObject Pieza(PrimitiveType forma,Transform p,string nombre,Vector3 posicion,Vector3 escala,Material mat,bool colision)
    {
        var pieza=GameObject.CreatePrimitive(forma);
        pieza.name=nombre;
        pieza.transform.SetParent(p,false);
        pieza.transform.position=posicion;
        pieza.transform.localScale=escala;
        pieza.GetComponent<Renderer>().sharedMaterial=mat;
        if (!colision) UnityEngine.Object.DestroyImmediate(pieza.GetComponent<Collider>());
        return pieza;
    }

    static GameObject Cubo(Transform p,string nombre,Vector3 posicion,Vector3 escala,Material mat,bool colision=true) =>
        Pieza(PrimitiveType.Cube,p,nombre,posicion,escala,mat,colision);
    static GameObject Esfera(Transform p,string nombre,Vector3 posicion,Vector3 escala,Material mat) =>
        Pieza(PrimitiveType.Sphere,p,nombre,posicion,escala,mat,false);
    static GameObject Cilindro(Transform p,string nombre,Vector3 posicion,Vector3 escala,Material mat,bool colision) =>
        Pieza(PrimitiveType.Cylinder,p,nombre,posicion,escala,mat,colision);

    static void Asignar(UnityEngine.Object objetivo,string campo,UnityEngine.Object valor)
    {
        var s=new SerializedObject(objetivo);
        s.FindProperty(campo).objectReferenceValue=valor;
        s.ApplyModifiedPropertiesWithoutUndo();
    }
}

