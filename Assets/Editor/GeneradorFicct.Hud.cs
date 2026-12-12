using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    void CrearHUD()
    {
        var canvas = new GameObject("HUD · Simulacro", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var escala = canvas.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1280,720);
        escala.matchWidthOrHeight = .5f;
        var centro = new Vector2(.5f,.5f);
        var superior = new Vector2(0,1);
        var hud = canvas.transform;

        simulacro.overlayHumo = Imagen(hud,"Velo del humo",centro,Vector2.zero,Vector2.zero,Color.clear);
        simulacro.overlayHumo.rectTransform.anchorMin = Vector2.zero;
        simulacro.overlayHumo.rectTransform.anchorMax = Vector2.one;
        simulacro.overlayHumo.rectTransform.sizeDelta = Vector2.zero;

        var cabecera = TarjetaHUD(hud,"Estado de la evacuación",superior,150,-74,256,108);
        simulacro.indicadorEstado = Bloque(cabecera,"Piloto de estado",-107,34,8,8,"#75DEC2").GetComponent<Image>();
        simulacro.estado = Rotulo(cabecera,"EVACUACIÓN",-30,34,130,23,16,"#EDF8F4");
        simulacro.relojHud = Rotulo(cabecera,"—",78,34,67,25,21,"#EDF8F4",TextAlignmentOptions.Right);
        Bloque(cabecera,"Separador",0,16,225,1,"#59466F");
        simulacro.rescatesHud = Rotulo(cabecera,"0/3",-91,-2,49,26,19,"#FCA2D4");
        Rotulo(cabecera,"Rescates",-36,-3,61,21,12,"#CABFE5");
        simulacro.patioHud = Rotulo(cabecera,"0/27",36,-2,62,26,19,"#EDF8F4");
        Rotulo(cabecera,"Patio",87,-3,51,21,12,"#CABFE5");
        simulacro.objetivos = Rotulo(cabecera,"Pulsador",-1,-32,224,24,15,"#D5E9E9");

        var vida = TarjetaHUD(hud,"Salud",Vector2.zero,103,47,162,56);
        Rotulo(vida,"SALUD",-31,10,67,18,13,"#ACCAD1");
        simulacro.salud = Rotulo(vida,"100%",42,10,58,24,20,"#EFF8F7",TextAlignmentOptions.Right);
        Bloque(vida,"Capacidad",0,-12,134,4,"#59466F");
        simulacro.barra = BarraHUD(vida,0,-12,134,"#75DEC2");

        var equipo = TarjetaHUD(hud,"Equipo",new Vector2(1,0),-114,47,184,56);
        simulacro.herramienta = Rotulo(equipo,"E   Interactuar",0,3,157,39,13,"#E4F4F1");
        simulacro.barraExtintor = BarraHUD(equipo,0,-19,154,"#FFC299");

        simulacro.reticula = Imagen(hud,"Retícula",centro,Vector2.zero,new Vector2(4,4),new Color(.94f,1,1,.82f)).gameObject;
        var aviso = TarjetaHUD(hud,"Aviso",new Vector2(.5f,0),0,39,442,36);
        simulacro.tarjetaAviso = aviso.gameObject;
        Bloque(aviso,"Acento",-219,0,3,24,"#77DEC3");
        simulacro.aviso = Rotulo(aviso,"",0,0,415,29,15,"#E4F4F1",TextAlignmentOptions.Center);
        aviso.gameObject.SetActive(false);

        var marco = TarjetaHUD(hud,"Acción disponible",new Vector2(.5f,0),0,81,315,36);
        var texto = Rotulo(marco,"",0,0,298,28,15,"#E4F4F1",TextAlignmentOptions.Center);
        var indicacion = texto.gameObject.AddComponent<IndicacionHUD>();
        Asignar(indicacion,"texto",texto);
        Asignar(indicacion,"marco",marco.gameObject);
        Asignar(simulacro.interactor,"indicacion",indicacion);
        marco.gameObject.SetActive(false);

        if (simulacro.kevin == null) CrearKevin(canvas);
        else CrearIndicadorKevin(canvas);
    }

    void CrearIndicadorKevin(Canvas canvas)
    {
        var tarjeta = TarjetaHUD(canvas.transform,"Kevin",Vector2.one,-117,-47,190,54);
        Bloque(tarjeta,"Acento Kevin",-93,0,3,34,"#DDB782");
        simulacro.estadoKevin = Rotulo(tarjeta,"Ingeniero Kevin",0,0,163,42,14,"#EFE5CD");
    }

    Transform TarjetaHUD(Transform padre,string nombre,Vector2 ancla,float x,float y,float w,float h)
    {
        var panel = Imagen(padre,nombre,ancla,new Vector2(x,y),new Vector2(w,h),new Color(.13f,.105f,.22f,.94f));
        Franja(panel.transform,"Borde de atardecer",0,h/2-.7f,w,1.4f,AcentoVioleta,AcentoRosa);
        return panel.transform;
    }

    Image BarraHUD(Transform padre,float x,float y,float ancho,string color)
    {
        var barra = Bloque(padre,"Nivel",x,y,ancho,4,color).GetComponent<Image>();
        barra.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        barra.type = Image.Type.Filled;
        barra.fillMethod = Image.FillMethod.Horizontal;
        return barra;
    }
}
