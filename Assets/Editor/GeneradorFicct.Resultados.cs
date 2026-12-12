using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    void CrearResultados()
    {
        var canvas = simulacro.overlayHumo.GetComponentInParent<Canvas>();
        var anterior = canvas.transform.Find("Resultados");
        if (anterior != null) UnityEngine.Object.DestroyImmediate(anterior.gameObject);

        var centro = new Vector2(.5f,.5f);
        var velo = Imagen(canvas.transform,"Balance de evacuación",centro,Vector2.zero,Vector2.zero,
            new Color(.018f,.037f,.056f,.83f));
        velo.rectTransform.anchorMin = Vector2.zero;
        velo.rectTransform.anchorMax = Vector2.one;
        velo.rectTransform.sizeDelta = Vector2.zero;
        var panel = Bloque(velo.transform,"Panel",0,0,912,548,"#112331");
        Bloque(panel,"Banda de título",0,177,912,194,"#183342");
        Bloque(panel,"Línea de separación",0,79,912,1,"#355366");
        var resultado = velo.gameObject.AddComponent<ResultadosFicct>();
        resultado.acento = Bloque(panel,"Estado de la evacuación",-453,177,6,194,"#70E2BD").GetComponent<Image>();
        resultado.estado = Rotulo(panel,"ÉXITO",-303,225,218,24,16,"#70E2BD");
        Rotulo(panel,"FICCT   /   SIMULACRO",290,225,240,24,15,"#ABCBDA",TextAlignmentOptions.Right);
        resultado.titulo = Rotulo(panel,"Evacuación completada",0,168,826,62,46,"#F0F8FF");
        resultado.motivo = Rotulo(panel,"Llegaste al punto de encuentro",0,113,824,44,20,"#ACCBDA");
        resultado.tiempo = Indicador(panel,-307,"Tiempo de evacuación");
        resultado.evacuadas = Indicador(panel,-102,"Personas en el patio");
        resultado.rescates = Indicador(panel,103,"Personas rescatadas");
        resultado.salud = Indicador(panel,308,"Salud al finalizar");

        Bloque(panel,"Misiones",0,-118,824,115,"#1B3545");
        Rotulo(panel,"MISIONES",-291,-87,200,27,16,"#7EDACE");
        resultado.pulsador = Rotulo(panel,"Alarma activada",-219,-120,355,30,21,"#EFF7FF");
        resultado.atencion = Rotulo(panel,"3/3 personas recibieron un botiquín",191,-120,410,30,21,"#EFF7FF");
        resultado.detalle = Rotulo(panel,"Focos apagados   ·   Kevin",0,-153,770,25,17,"#ACCBDA");

        Bloque(panel,"Tecla R",254,-223,58,51,"#78DCC4");
        Rotulo(panel,"R",254,-222,57,49,28,"#112331",TextAlignmentOptions.Center);
        Rotulo(panel,"Reiniciar simulacro",382,-223,170,44,18,"#EFF7FF");
        simulacro.panelResultados = resultado;
        velo.gameObject.SetActive(false);
    }

    TMP_Text Indicador(Transform padre,float x,string etiqueta)
    {
        var tarjeta = Bloque(padre,etiqueta,x,12,188,100,"#1D3849");
        var valor = Rotulo(tarjeta,"—",0,13,158,48,35,"#F0F8FF");
        Rotulo(tarjeta,etiqueta,0,-27,160,23,16,"#ACCBDA");
        return valor;
    }

    Transform Bloque(Transform padre,string nombre,float x,float y,float ancho,float alto,string color) =>
        Imagen(padre,nombre,new Vector2(.5f,.5f),new Vector2(x,y),new Vector2(ancho,alto),Hex(color)).transform;

    TMP_Text Rotulo(Transform padre,string contenido,float x,float y,float ancho,float alto,float tamano,string color,
        TextAlignmentOptions alinear = TextAlignmentOptions.Left)
    {
        var texto = TextoHUD(padre,contenido,new Vector2(.5f,.5f),new Vector2(x,y),new Vector2(ancho,alto),
            tamano,Hex(color),alinear);
        texto.text = contenido;
        return texto;
    }
}
