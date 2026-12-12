using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed partial class GeneradorFicct
{
    [MenuItem("FICCT/Actualizar rescates y compilar Windows")]
    public static void ActualizarRescatesYCompilar()
    {
        var escena = EditorSceneManager.GetActiveScene();
        if (escena.path != Escena && Application.isBatchMode) escena = EditorSceneManager.OpenScene(Escena);
        if (escena.path != Escena)
            throw new System.InvalidOperationException("Abre la escena FICCT para actualizarla.");
        var editor = new GeneradorFicct
        {
            simulacro = UnityEngine.Object.FindFirstObjectByType<SimulacroFicct>(),
            fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset")
        };
        editor.AplicarMejoras();
        editor.RehornearNavegacion(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Compilar();
    }

    void RehornearNavegacion(Scene escena)
    {
        var superficie = UnityEngine.Object.FindFirstObjectByType<NavMeshSurface>();
        var pausados = new List<GameObject>();
        try
        {
            foreach (var raiz in escena.GetRootGameObjects())
            {
                if (!raiz.activeSelf || raiz == superficie.gameObject ||
                    raiz.name == "FICCT · Arquitectura" || raiz.name == "FICCT · Mobiliario y señalización") continue;
                pausados.Add(raiz);
                raiz.SetActive(false);
            }
            HornearNavegacion(superficie);
        }
        finally
        {
            foreach (var raiz in pausados) raiz.SetActive(true);
        }
    }

    void AplicarMejoras()
    {
        foreach (var persona in simulacro.personas)
            if (persona.necesitaAyuda && persona.GetComponent<AuxilioFicct>() == null)
                PrepararHerida(persona);

        VincularRescatables();
        if (simulacro.botiquin == null) PrepararBotiquin();
        if (simulacro.panelResultados == null) CrearResultados();
        if (simulacro.GetComponent<PruebasFicct>() == null)
            simulacro.gameObject.AddComponent<PruebasFicct>().simulacro = simulacro;

        var arquitectura = GameObject.Find("FICCT · Arquitectura").transform;
        if (arquitectura.Find("Protecciones de las escaleras") == null) ProtegerEscaleras(arquitectura);
    }

    void VincularRescatables()
    {
        var registro = new SerializedObject(simulacro.interactor);
        var propiedad = registro.FindProperty("heridas");
        var heridas = System.Array.FindAll(simulacro.personas, persona => persona.necesitaAyuda);
        propiedad.arraySize = heridas.Length;
        for (int i = 0; i < heridas.Length; i++)
            propiedad.GetArrayElementAtIndex(i).objectReferenceValue = heridas[i].GetComponent<AuxilioFicct>();
        registro.ApplyModifiedPropertiesWithoutUndo();
    }

    void PrepararHerida(PersonaFicct persona)
    {
        AgregarRostro(persona.cuerpo);
        Transform raiz = persona.transform;
        string nombre = persona.nombreVisible.ToUpperInvariant();
        bool norte = raiz.position.z > 0;
        var venda = ColorMaterial("Auxilio - Venda", "#F5E6B2");
        var sombra = ColorMaterial("Auxilio - Cinta", "#CCAB7B");
        var guinda = ColorMaterial("Auxilio - Raspones", "#592D32");
        raiz.rotation = Quaternion.Euler(0, norte ? 180 : 0, 0);
        var auxilio = raiz.gameObject.AddComponent<AuxilioFicct>();
        auxilio.persona = persona;
        bool cabeza = persona.desorientada;
        bool brazo = nombre == "MATEO";
        auxilio.descenso = cabeza ? .36f : brazo ? .43f : .52f;
        auxilio.inclinacion = cabeza ? new Vector3(14, 0, -13) :
            brazo ? new Vector3(17, 0, 18) : new Vector3(20, 0, -18);

        Transform cuerpo = persona.cuerpo;
        Transform pierna = persona.piernaIzquierda;
        var mallaCabeza = cuerpo.Find("Rostro");
        var cabezaCentro = mallaCabeza.localPosition;
        var cabezaEscala = mallaCabeza.localScale;
        Vector3 punto = cabeza ? cabezaCentro + Vector3.up * (cabezaEscala.y * .25f) :
            new Vector3(-.25f, 1.03f, .028f);
        if (!cabeza && !brazo)
        {
            cuerpo = pierna;
            punto = new Vector3(0, -.25f, .015f);
        }

        var wrap = Esfera(cuerpo, "Vendaje visible", cuerpo.TransformPoint(punto),
            cabeza ? new Vector3(cabezaEscala.x * .94f, .043f, cabezaEscala.z * .94f) :
                new Vector3(.167f,.109f,.171f), venda);
        wrap.transform.localRotation = Quaternion.Euler(0, 0, cabeza ? 0 : 9);
        var frente = punto + Vector3.forward * (cabeza ? cabezaEscala.z * .45f : .092f);
        Cubo(cuerpo, "Cinta del vendaje", cuerpo.TransformPoint(frente),
            new Vector3(.038f,cabeza?.032f:.069f,.012f), sombra, false).transform.localRotation = Quaternion.Euler(0,0,-15);
        Cubo(cuerpo, "Raspón", cuerpo.TransformPoint(frente + new Vector3(.044f,-.041f,0)),
            new Vector3(cabeza?.027f:.044f,.024f,.013f), guinda,false).transform.localRotation=Quaternion.Euler(0,0,-15);
    }

    void PrepararBotiquin()
    {
        var grupo = Grupo("Botiquín de primeros auxilios", null, Vector3.zero);
        var cuerpo = ColorMaterial("Auxilio - Estuche", "#DA4254");
        var blanco = ColorMaterial("Auxilio - Marfil", "#F5F1E6");
        var mango = ColorMaterial("Auxilio - Mango", "#5F2331");
        Cubo(grupo, "Estuche", Vector3.zero, new Vector3(.31f,.22f,.125f), cuerpo,false);
        Cubo(grupo, "Mango", new Vector3(0,.142f,0),new Vector3(.142f,.027f,.05f),mango,false);
        foreach (float x in new[] { -.061f, .061f })
            Cubo(grupo,"Soporte",new Vector3(x,.119f,0),new Vector3(.022f,.05f,.038f),mango,false);
        foreach (float z in new[] { -.065f, .065f })
        {
            Cubo(grupo,"Cruz horizontal",new Vector3(0,0,z),new Vector3(.106f,.029f,.008f),blanco,false);
            Cubo(grupo,"Cruz vertical",new Vector3(0,0,z),new Vector3(.029f,.106f,.008f),blanco,false);
        }
        simulacro.botiquin = grupo;
        grupo.gameObject.SetActive(false);
    }

    void ProtegerEscaleras(Transform arquitectura)
    {
        var protecciones = Grupo("Protecciones de las escaleras", arquitectura, Vector3.zero);
        var panel = ColorMaterial("Escaleras - Panel de seguridad", "#346575");
        for (int nivel = 0; nivel < 3; nivel++)
        {
            float y = nivel * Altura;
            PanelEscalera(protecciones, new Vector3(-9.15f,y+.12f,-4.40f), new Vector3(-9.15f,y+1.70f,1.27f), panel);
            PanelEscalera(protecciones, new Vector3(-9.15f,y+3.58f,-4.40f), new Vector3(-9.15f,y+1.91f,1.27f), panel);
        }

        for (int nivel = 1; nivel < 4; nivel++)
        {
            float y = nivel * Altura;
            Cubo(protecciones, "Cierre lateral junto al aula", new Vector3(-6.30f,y+.51f,-4.24f),
                new Vector3(.13f,1.03f,.64f),panel);
            Cubo(protecciones, "Cierre lateral del descanso", new Vector3(-6.30f,y+.51f,2.52f),
                new Vector3(.13f,1.03f,.63f),panel);
        }
    }

    void PanelEscalera(Transform raiz, Vector3 a, Vector3 b, Material material)
    {
        var giro = Quaternion.LookRotation(b - a);
        var tablero = Cubo(raiz, "Panel continuo bajo el pasamanos", (a + b) / 2f + giro * Vector3.up * .48f,
            new Vector3(.12f,.96f,Vector3.Distance(a,b)),material);
        tablero.transform.rotation = giro;
    }
}
