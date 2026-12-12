using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    [MenuItem("FICCT/Actualizar presentación y compilar Windows")]
    public static void ActualizarPresentacionYCompilar()
    {
        var escena = EditorSceneManager.GetActiveScene();
        if (escena.path != Escena && Application.isBatchMode) escena = EditorSceneManager.OpenScene(Escena);
        if (escena.path != Escena) throw new System.InvalidOperationException("Abre la escena FICCT.");
        var editor = new GeneradorFicct
        {
            simulacro = Object.FindFirstObjectByType<SimulacroFicct>(),
            fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"),
            rojo = AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT/Seguridad.mat")
        };
        editor.ActualizarPresentacion();
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Compilar();
    }

    void ActualizarPresentacion()
    {
        foreach (var persona in simulacro.personas)
        {
            if (!persona.necesitaAyuda) continue;
            var rostroAnterior = persona.cuerpo.Find("Detalle facial");
            if (rostroAnterior != null) Object.DestroyImmediate(rostroAnterior.gameObject);
            var nombre = persona.nombreVisible.ToUpperInvariant();
            for (int i = persona.transform.childCount - 1; i >= 0; i--)
            {
                var objeto = persona.transform.GetChild(i);
                if (objeto.name.StartsWith(nombre)) Object.DestroyImmediate(objeto.gameObject);
            }

            foreach (var parte in persona.cuerpo.GetComponentsInChildren<Transform>(true))
                if (parte != null && (parte.name == "Vendaje visible" || parte.name == "Raspón" || parte.name == "Cinta del vendaje"))
                    Object.DestroyImmediate(parte.gameObject);
            var auxilio = persona.GetComponent<AuxilioFicct>();
            if (auxilio != null) Object.DestroyImmediate(auxilio);
            PrepararHerida(persona);
        }

        VincularRescatables();
        var duplicado = GameObject.Find("PASO SUR");
        if (duplicado != null) Object.DestroyImmediate(duplicado);
        AmbientarAtardecer();

        foreach (var luz in simulacro.lucesEmergencia)
        {
            if (luz.transform.Find("Baliza instalada") != null) continue;
            var padre = luz.transform.parent;
            foreach (Transform pieza in padre)
            {
                if (pieza.name != "Piloto rojo" ||
                    Vector3.Distance(pieza.position, luz.transform.position + Vector3.up * .11f) > .04f) continue;
                Object.DestroyImmediate(pieza.gameObject);
                break;
            }

            MontarBaliza(luz);
        }

        foreach (var texto in Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            AjustarTextoDePlaca(texto);

        var anterior = simulacro.overlayHumo.GetComponentInParent<Canvas>();
        Object.DestroyImmediate(anterior.gameObject);
        CrearHUD();
        CrearResultados();
        Debug.Log("[FICCT] Presentación actualizada: HUD compacto, rescatables sin carteles, balizas ancladas y señalética ajustada.");
    }

    void AgregarRostro(Transform cuerpo)
    {
        var cabeza = cuerpo.Find("Rostro");
        var centro = cabeza.localPosition;
        var radio = cabeza.localScale * .5f;
        var rostro = Grupo("Detalle facial",cuerpo,cabeza.position);
        var pupila = ColorMaterial("Rostro - Sombra","#342724");
        foreach (int lado in new[] {-1,1})
        {
            var ojo = Esfera(rostro,"Ojo",cuerpo.TransformPoint(centro +
                new Vector3(lado*radio.x*.37f,radio.y*.10f,radio.z*.94f)),
                new Vector3(.033f,.026f,.018f),pupila);
            ojo.transform.localRotation = Quaternion.Euler(0,lado*16,0);
            var ceja = Cubo(rostro,"Ceja",cuerpo.TransformPoint(centro +
                new Vector3(lado*radio.x*.37f,radio.y*.32f,radio.z*.91f)),
                new Vector3(.045f,.011f,.012f),pupila,false);
            ceja.transform.localRotation = Quaternion.Euler(0,0,lado*-7);
        }
    }

    void MontarBaliza(Light luz)
    {
        Vector3 p = luz.transform.position;
        bool escalera = Mathf.Abs(p.x + 9.03f) < .1f && Mathf.Abs(p.z - 1.95f) < .1f;
        var baseMat = ColorMaterial("Baliza - Carcasa","#313F47");
        var lente = ColorMaterial("Baliza - Lente","#E98B75");
        lente.EnableKeyword("_EMISSION");
        lente.SetColor("_EmissionColor",Hex("#FF674F") * .7f);
        Transform montaje;
        if (escalera)
        {
            p = new Vector3(-11.72f,p.y-.20f,p.z);
            luz.transform.position = p;
            montaje = Grupo("Baliza instalada",luz.transform,p);
            Cubo(montaje,"Anclaje al muro",p+Vector3.left*.11f,new Vector3(.13f,.20f,.30f),baseMat,false);
            Cubo(montaje,"Difusor rojo",p+Vector3.left*.035f,new Vector3(.05f,.115f,.22f),lente,false);
            return;
        }

        float techo = (Mathf.Floor(p.y / Altura) + 1) * Altura - .36f;
        montaje = Grupo("Baliza instalada",luz.transform,new Vector3(p.x,techo,p.z));
        Cubo(montaje,"Base atornillada",montaje.position-Vector3.up*.036f,new Vector3(.31f,.08f,.20f),baseMat,false);
        Cubo(montaje,"Difusor rojo",montaje.position-Vector3.up*.085f,new Vector3(.25f,.035f,.14f),lente,false);
    }

    static void AjustarTextoDePlaca(TextMeshPro texto)
    {
        var panel = texto.transform.parent?.Find("Panel");
        if (panel == null) return;
        float alto = panel.localScale.y;
        float ancho = panel.localScale.x;
        texto.rectTransform.sizeDelta = new Vector2(ancho*.86f,alto*.76f);
        texto.textWrappingMode = TextWrappingModes.NoWrap;
        texto.overflowMode = TextOverflowModes.Truncate;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = .10f;
        texto.fontSizeMax = alto * 6.55f;
    }
}
