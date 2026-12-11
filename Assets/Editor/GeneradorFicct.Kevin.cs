using System;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    public static void AgregarKevinYCompilar()
    {
        var escena = EditorSceneManager.OpenScene(Escena);
        var generador = new GeneradorFicct
        {
            fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"),
            simulacro = UnityEngine.Object.FindFirstObjectByType<SimulacroFicct>()
        };
        foreach (var superficie in UnityEngine.Object.FindObjectsByType<NavMeshSurface>(FindObjectsSortMode.None))
        {
            superficie.RemoveData();
            superficie.AddData();
        }

        var canvas = generador.simulacro.overlayHumo.GetComponentInParent<Canvas>();
        if (generador.simulacro.kevin == null) generador.CrearKevin(canvas);
        else ConfigurarMaullido(generador.simulacro.kevin);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Compilar();
    }

    void CrearKevin(Canvas canvas)
    {
        var refugio = Muestra(new Vector3(6.12f, 0, -18.95f));
        var inicio = Muestra(new Vector3(-3.57f, 0, -1.17f));
        var ruta = new NavMeshPath();
        if (!NavMesh.CalculatePath(inicio, refugio, NavMesh.AllAreas, ruta) ||
            ruta.status != NavMeshPathStatus.PathComplete)
            throw new InvalidOperationException("El Ingeniero Kevin necesita un recorrido al patio.");

        Transform raiz = Grupo("Ingeniero Kevin", null, inicio);
        var agente = raiz.gameObject.AddComponent<NavMeshAgent>();
        agente.enabled = false;
        agente.radius = .21f;
        agente.height = .7f;
        agente.speed = 1.15f;
        agente.stoppingDistance = .13f;
        agente.angularSpeed = 480f;
        agente.avoidancePriority = 6;
        agente.autoRepath = true;
        var kevin = raiz.gameObject.AddComponent<IngenieroKevin>();
        Transform figura = Grupo("Modelo atigrado", raiz, inicio);
        var pelo = MaterialAtigrado();
        var arena = ColorMaterial("Kevin · Canela", "#AC7D51");
        var claroGato = ColorMaterial("Kevin · Beige", "#D6B98B");
        var oscuro = ColorMaterial("Kevin · Rayas", "#3B2921");
        var rosa = ColorMaterial("Kevin · Nariz y orejas", "#AE756B");
        var iris = ColorMaterial("Kevin · Iris verde", "#9CA359");

        Esfera(figura, "Lomo rayado", inicio + new Vector3(0, .39f, -.05f), new Vector3(.59f, .50f, .82f), pelo)
            .transform.localRotation = Quaternion.Euler(90, 0, 0);
        Esfera(figura, "Barriga", inicio + new Vector3(0, .285f, .03f), new Vector3(.53f, .32f, .65f), arena);
        Esfera(figura, "Pecho claro", inicio + new Vector3(0, .41f, .26f), new Vector3(.42f, .36f, .29f), claroGato);

        Transform cara = Grupo("Cabeza", figura, inicio + new Vector3(0, .59f, .32f));
        Vector3 c = cara.position;
        Esfera(cara, "Cabeza redonda", c, new Vector3(.425f, .387f, .385f), arena);
        Esfera(cara, "Barbilla", c + new Vector3(0, -.098f, .108f), new Vector3(.258f, .173f, .212f), claroGato);
        Esfera(cara, "Nariz", c + new Vector3(0, -.018f, .215f), new Vector3(.085f, .056f, .047f), rosa);
        Esfera(cara, "Boca", c + new Vector3(0, -.077f, .208f), new Vector3(.091f, .020f, .019f), oscuro);
        var patas = new Transform[4];
        for (int i = 0; i < patas.Length; i++)
        {
            int lado = i % 2 == 0 ? -1 : 1;
            float z = i < 2 ? .237f : -.26f;
            var pata = Grupo("Pata", figura, inicio + new Vector3(lado * .18f, .256f, z));
            patas[i] = pata;
            Esfera(pata, "Muslo", pata.position + new Vector3(0, -.05f, -.018f),
                new Vector3(.154f, .263f, .17f), pelo);
            Esfera(pata, "Pata", pata.position + new Vector3(0, -.17f, .032f),
                new Vector3(.109f, .165f, .12f), arena);
            Esfera(pata, "Zarpa", pata.position + new Vector3(0, -.207f, .06f),
                new Vector3(.122f, .087f, .154f), oscuro);
        }

        for (int lado = -1; lado <= 1; lado += 2)
        {
            Vector3 baseOreja = c + new Vector3(lado * .128f, .137f, .008f);
            Vector3 puntaOreja = baseOreja + new Vector3(lado * .069f, .175f, -.018f);
            Oreja(cara, baseOreja, puntaOreja, arena, rosa);
            Vector3 ojo = c + new Vector3(lado * .108f, .039f, .164f);
            Esfera(cara, "Contorno de ojo", ojo, new Vector3(.104f, .081f, .046f), oscuro);
            Esfera(cara, "Ojo verde", ojo + Vector3.forward * .022f, new Vector3(.076f, .057f, .027f), iris);
            Esfera(cara, "Pupila", ojo + Vector3.forward * .034f, new Vector3(.021f, .052f, .015f), oscuro);
            Esfera(cara, "Brillo", ojo + new Vector3(.012f, .012f, .042f), new Vector3(.014f, .014f, .011f), claroGato);
            Esfera(cara, "Mejilla", c + new Vector3(lado * .060f, -.061f, .174f),
                new Vector3(.131f, .095f, .095f), claroGato);

            for (int raya = 0; raya < 3; raya++)
            {
                float y = -.029f - raya * .037f;
                SegmentoKevin(cara, "Raya de mejilla", c + new Vector3(lado * .182f, y + .017f, .084f),
                    c + new Vector3(lado * .146f, y, .138f), .015f, oscuro);
                SegmentoKevin(cara, "Bigote", c + new Vector3(lado * .091f, y, .216f),
                    c + new Vector3(lado * .243f, y + (.8f - raya) * .027f, .218f), .005f, claroGato);
            }

            SegmentoKevin(cara, "Marca atigrada de frente", c + new Vector3(lado * .147f, .118f, .104f),
                c + new Vector3(lado * .067f, .079f, .175f), .021f, oscuro);
            SegmentoKevin(cara, "Marca atigrada de frente", c + new Vector3(lado * .067f, .079f, .175f),
                c + new Vector3(0, .143f, .134f), .022f, oscuro);
        }

        Transform cola = Grupo("Cola", figura, inicio + new Vector3(0, .41f, -.377f));
        Vector3[] curva =
        {
            cola.position, cola.position + new Vector3(0,.035f,-.19f),
            cola.position + new Vector3(.025f,.10f,-.33f), cola.position + new Vector3(.08f,.195f,-.43f),
            cola.position + new Vector3(.095f,.267f,-.445f)
        };
        for (int i = 1; i < curva.Length; i++)
        {
            Vector3 medio = Vector3.Lerp(curva[i - 1], curva[i], .65f);
            float ancho = .101f - i * .012f;
            SegmentoKevin(cola, "Cola atigrada", curva[i - 1], medio, ancho, arena);
            SegmentoKevin(cola, "Anillo de la cola", medio, curva[i], ancho, oscuro);
            Esfera(cola, "Articulación", curva[i], Vector3.one * ancho, oscuro);
        }

        var cartel = Placa(raiz, "INGENIERO KEVIN", inicio + Vector3.up * 1.01f, 1.20f, .22f, 0,
            ColorMaterial("Kevin · Placa", "#255B52"));
        Asignar(kevin, "simulacro", simulacro);
        Asignar(kevin, "figura", figura);
        Asignar(kevin, "cola", cola);
        Asignar(kevin, "cabeza", cara);
        Asignar(kevin, "cartel", cartel);

        var config = new SerializedObject(kevin);
        var puntos = config.FindProperty("recorrido");
        puntos.arraySize = 3;
        puntos.GetArrayElementAtIndex(0).vector3Value = Muestra(new Vector3(-3.12f, 0, -1.48f));
        puntos.GetArrayElementAtIndex(1).vector3Value = Muestra(new Vector3(-2.75f, 0, -.58f));
        puntos.GetArrayElementAtIndex(2).vector3Value = Muestra(new Vector3(-4.02f, 0, -1.28f));
        config.FindProperty("refugio").vector3Value = refugio;
        var articulaciones = config.FindProperty("patas");
        articulaciones.arraySize = patas.Length;
        for (int i = 0; i < patas.Length; i++)
            articulaciones.GetArrayElementAtIndex(i).objectReferenceValue = patas[i];
        config.ApplyModifiedPropertiesWithoutUndo();

        var indicador = Imagen(canvas.transform, "Mascota FICCT", Vector2.one, new Vector2(-145, -54),
            new Vector2(242, 62), new Color(.025f, .092f, .106f, .95f));
        Imagen(indicador.transform, "Acento", new Vector2(0, .5f), new Vector2(2, 0),
            new Vector2(4, 62), Hex("#D0A46B"));
        simulacro.estadoKevin = TextoHUD(indicador.transform, "Estado de Kevin", new Vector2(.5f, .5f),
            Vector2.zero, new Vector2(207, 52), 18f, Hex("#D2EEEA"), TextAlignmentOptions.Left);
        simulacro.kevin = kevin;
        ConfigurarMaullido(kevin);
        Debug.Log("[FICCT] Ingeniero Kevin agregado con ruta válida al patio");
    }

    static void ConfigurarMaullido(IngenieroKevin kevin)
    {
        var voz = kevin.GetComponent<AudioSource>();
        if (voz == null) voz = kevin.gameObject.AddComponent<AudioSource>();
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/KevinMaullido.wav");
        if (clip == null) throw new InvalidOperationException("No se importó el maullido de Kevin.");
        voz.clip = clip;
        voz.playOnAwake = false;
        voz.loop = false;
        voz.volume = .23f;
        voz.spatialBlend = 1f;
        voz.rolloffMode = AudioRolloffMode.Logarithmic;
        voz.minDistance = 1.25f;
        voz.maxDistance = 8f;
        voz.dopplerLevel = 0f;
        Asignar(kevin, "voz", voz);
    }

    Material MaterialAtigrado()
    {
        const string ruta = AssetsGenerados + "/Kevin - Pelaje.asset";
        var textura = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (textura == null)
        {
            const int ancho = 160, alto = 96;
            textura = new Texture2D(ancho, alto) { name = "Pelaje atigrado", wrapMode = TextureWrapMode.Repeat };
            var colores = new Color[ancho * alto];
            Color oscuro = Hex("#3B2D25");
            Color marronBase = Hex("#906643");
            Color marronClaro = Hex("#C29762");
            for (int y = 0; y < alto; y++)
            for (int x = 0; x < ancho; x++)
            {
                float u = x / (float)ancho * Mathf.PI * 2f;
                float v = y / (float)alto;
                float moteado = Mathf.PerlinNoise(x * .104f, y * .131f);
                float perfil = Mathf.Sin(v * 52f + Mathf.Sin(3f * u) * 1.08f +
                    Mathf.Sin(8f * u + v * 8f) * .19f + moteado * .45f);
                float tinta = Mathf.SmoothStep(.06f, .93f, Mathf.InverseLerp(.37f, .79f, perfil));
                Color marron = Color.Lerp(marronBase, marronClaro, Mathf.Clamp01(.2f + moteado * .65f));
                colores[y * ancho + x] = Color.Lerp(marron, oscuro, tinta * .93f);
            }
            textura.SetPixels(colores);
            textura.Apply(true);
            AssetDatabase.CreateAsset(textura, ruta);
        }

        var material = ColorMaterial("Kevin · Pelaje atigrado", "#FFFFFF");
        material.SetTexture("_BaseMap", textura);
        material.SetFloat("_Smoothness", .17f);
        return material;
    }

    void Oreja(Transform p, Vector3 baseOreja, Vector3 punta, Material pelo, Material interior)
    {
        var centro = Vector3.Lerp(baseOreja, punta, .28f);
        Esfera(p, "Nacimiento de la oreja", centro, new Vector3(.135f, .15f, .068f), pelo);
        SegmentoKevin(p, "Borde exterior", baseOreja - Vector3.right * .063f, punta, .040f, pelo);
        SegmentoKevin(p, "Borde interior", baseOreja + Vector3.right * .063f, punta, .041f, pelo);
        var relleno = Esfera(p, "Interior de la oreja", centro + Vector3.forward * .035f,
            new Vector3(.083f, .13f, .027f), interior);
        relleno.transform.localRotation = Quaternion.Euler(0, 0, (punta.x - baseOreja.x) * -270f);
    }

    void SegmentoKevin(Transform padre, string nombre, Vector3 a, Vector3 b, float ancho, Material material)
    {
        var pieza = Cilindro(padre, nombre, (a + b) / 2f, new Vector3(ancho, Vector3.Distance(a, b) / 2f, ancho), material, false);
        pieza.transform.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }
}
