using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    void CrearResultados()
    {
        var canvas = simulacro.overlayHumo.GetComponentInParent<Canvas>();
        var centro = new Vector2(.5f,.5f);
        var velo = Imagen(canvas.transform,"Balance de evacuación",centro,Vector2.zero,Vector2.zero,
            new Color(.025f,.039f,.046f,.89f));
        velo.rectTransform.anchorMin = Vector2.zero;
        velo.rectTransform.anchorMax = Vector2.one;
        velo.rectTransform.sizeDelta = Vector2.zero;
        var tarjeta = Bloque(velo.transform,"Informe",0,0,940,532,"#251A3B");
        var lateral = Bloque(tarjeta,"Desenlace",-279,0,382,532,"#FFFFFF");
        var resultado = velo.gameObject.AddComponent<ResultadosFicct>();
        resultado.acento = lateral.gameObject.AddComponent<DegradadoFicct>();
        resultado.acento.izquierda = Hex(AcentoVioleta);
        resultado.acento.derecha = Hex(AcentoCoral);
        Rotulo(lateral,"FICCT    /    SIMULACRO",0,220,320,22,15,"#493454");
        Bloque(lateral,"Regla",0,200,320,1,"#AC7199");
        resultado.estado = Rotulo(lateral,"ÉXITO",0,162,320,23,16,"#3C274C");
        resultado.titulo = Rotulo(lateral,"Evacuación completada",0,109,320,88,40,"#281B3B");
        resultado.motivo = Rotulo(lateral,"",0,28,320,68,18,"#422A47");
        Rotulo(lateral,"TIEMPO DE EVACUACIÓN",0,-40,320,22,14,"#493454");
        resultado.tiempo = Rotulo(lateral,"00:00",0,-91,320,68,64,"#281B3B");
        Bloque(lateral,"Regla inferior",0,-156,320,1,"#AC7199");
        Bloque(lateral,"Tecla R",-132,-209,53,47,"#3C2658");
        Rotulo(lateral,"R",-132,-209,51,43,25,"#ECFAF5",TextAlignmentOptions.Center);
        Rotulo(lateral,"Reiniciar simulacro",40,-209,255,47,19,"#281B3B");

        var metricas = Bloque(tarjeta,"Detalle de la evacuación",190,0,550,532,"#231A3A");
        Rotulo(metricas,"BALANCE DE LA EVACUACIÓN",0,219,457,26,17,"#F9A0CE");
        Bloque(metricas,"Regla",0,198,457,1,"#655078");
        Franja(metricas,"Contraste superior",0,265,550,3,AcentoRosa,AcentoCoral);
        resultado.evacuadas = FilaResultado(metricas,151,"Personas en el patio",out resultado.barraEvacuadas);
        resultado.rescates = FilaResultado(metricas,75,"Personas rescatadas",out resultado.barraRescates);
        resultado.salud = FilaResultado(metricas,-1,"Salud al finalizar",out resultado.barraSalud);
        Bloque(metricas,"Regla de misiones",0,-55,457,1,"#655078");
        Rotulo(metricas,"MISIONES",-117,-84,222,23,15,"#F9A0CE");
        Bloque(metricas,"Alarma completada",-221,-115,10,10,"#80F0DD");
        resultado.pulsador = Rotulo(metricas,"",-5,-115,410,24,17,"#ECF6F4");
        Bloque(metricas,"Registro de primeros auxilios",-221,-150,10,10,"#FFC299");
        resultado.atencion = Rotulo(metricas,"",-5,-150,410,24,17,"#ECF6F4");
        Bloque(metricas,"Regla final",0,-181,457,1,"#655078");
        resultado.detalle = Rotulo(metricas,"",0,-216,457,47,17,"#D6CAE9");
        simulacro.panelResultados = resultado;
        velo.gameObject.SetActive(false);
    }

    TMP_Text FilaResultado(Transform padre,float y,string etiqueta,out Image nivel)
    {
        Rotulo(padre,etiqueta,-94,y+13,267,29,19,"#DFEDEB");
        var valor = Rotulo(padre,"—",169,y+13,117,33,27,"#F4FBF7",TextAlignmentOptions.Right);
        Bloque(padre,"Escala",0,y-14,457,4,"#544264");
        nivel = BarraHUD(padre,0,y-14,457,"#FFFFFF");
        var acentoDato = nivel.gameObject.AddComponent<DegradadoFicct>();
        acentoDato.izquierda = Hex(AcentoVioleta);
        acentoDato.derecha = Hex(y < 0 ? AcentoAgua : AcentoRosa);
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
