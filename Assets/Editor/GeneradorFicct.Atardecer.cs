using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    const string AcentoRosa = "#FD83BB";
    const string AcentoCoral = "#FFC299";
    const string AcentoVioleta = "#B8A0FF";
    const string AcentoAgua = "#80F0DD";
    const string TintaNoche = "#211B39";

    void AmbientarAtardecer()
    {
        ColorMaterial("Yeso", "#F1E2EC");
        ColorMaterial("Terrazo", "#C0AFCA");
        ColorMaterial("Ventana", "#7794AE").SetFloat("_Smoothness", .68f);
        ColorMaterial("Petróleo", "#31586D");
        ColorMaterial("Azulejo", "#C9669A");
        ColorMaterial("Aluminio", "#443858");
        ColorMaterial("Madera", "#CC997B");
        ColorMaterial("Escaleras - Panel de seguridad", "#665682");
        ColorMaterial("Hormigón", "#C8B4C4");
        ColorMaterial("Jardín", "#5B8E70");
        ColorMaterial("Hojas claras", "#93B77D");
        ColorMaterial("Baliza - Carcasa", "#392D46");

        string ruta = AssetsGenerados + "/Atardecer - Cielo.mat";
        var cielo = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (cielo == null)
        {
            var shader = Shader.Find("FICCT/Cielo de atardecer");
            if (shader == null) throw new System.InvalidOperationException("No se encontró el cielo de FICCT.");
            cielo = new Material(shader);
            AssetDatabase.CreateAsset(cielo,ruta);
        }
        RenderSettings.skybox = cielo;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex("#B4A4C8");
        RenderSettings.fogColor = Hex("#DEAFBD");
        simulacro.vista.clearFlags = CameraClearFlags.Skybox;
        simulacro.sol.color = Hex("#FFD1B2");
        simulacro.sol.intensity = 1.08f;
        simulacro.sol.transform.rotation = Quaternion.Euler(33f, 43f, 0);

        for (int i = 0; i < simulacro.lucesNormales.Length; i++)
            simulacro.lucesNormales[i].color = Hex(i % 3 == 1 ? "#CCB7FF" : "#FFE0C2");
        foreach (var luz in simulacro.lucesEmergencia) luz.color = Hex("#FF8499");

        var detalles = GameObject.Find("FICCT · Mobiliario y señalización").transform;
        if (detalles.Find("Acentos del edificio") != null) return;
        var acentos = Grupo("Acentos del edificio",detalles,Vector3.zero);
        var coral = ColorMaterial("Atardecer - Coral","#F397A3");
        var rosa = ColorMaterial("Atardecer - Rosa","#D568A6");
        var lila = ColorMaterial("Atardecer - Lila","#9D87C8");
        var turquesa = ColorMaterial("Atardecer - Turquesa","#63C3C3");
        var capas = new[] { coral, rosa, lila, turquesa };
        for (int nivel = 0; nivel < 4; nivel++)
        {
            float y = nivel * Altura;
            Cubo(acentos,"Perfil de fachada sur",new Vector3(-1.5f,y+3.23f,-9.19f),
                new Vector3(20.6f,.115f,.16f),capas[nivel],false);
            Cubo(acentos,"Perfil de fachada este",new Vector3(12.16f,y+3.22f,1.18f),
                new Vector3(.14f,.11f,14.72f),capas[nivel],false);
            Cubo(acentos,"Perfil del pasillo",new Vector3(2.35f,y+2.96f,2.124f),
                new Vector3(16.2f,.055f,.049f),capas[nivel],false);
        }
    }

    DegradadoFicct Franja(Transform padre,string nombre,float x,float y,float w,float h,string a,string b)
    {
        var bloque = Bloque(padre,nombre,x,y,w,h,"#FFFFFF");
        var degradado = bloque.gameObject.AddComponent<DegradadoFicct>();
        degradado.izquierda = Hex(a);
        degradado.derecha = Hex(b);
        return degradado;
    }
}
