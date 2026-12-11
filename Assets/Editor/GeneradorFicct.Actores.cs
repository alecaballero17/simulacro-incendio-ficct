using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public sealed partial class GeneradorFicct
{
    void CrearJugador()
    {
        var jugador = Grupo("Jugador", null, new Vector3(-4.43f, .06f, .62f)).gameObject;
        jugador.tag = "Player";
        jugador.layer = 2;
        jugador.transform.rotation = Quaternion.Euler(0,180,0);
        var capsula = jugador.AddComponent<CharacterController>();
        capsula.height = 1.78f;
        capsula.center = new Vector3(0,.89f,0);
        capsula.radius = .26f;
        capsula.stepOffset = .32f;
        capsula.skinWidth = .04f;
        camara = Grupo("Cámara FPS", jugador.transform, jugador.transform.position+Vector3.up*1.61f);
        camara.gameObject.tag = "MainCamera";
        camara.gameObject.layer = 2;
        var vista=camara.gameObject.AddComponent<Camera>();
        vista.nearClipPlane=.044f;
        vista.farClipPlane=115;
        vista.fieldOfView=73;
        vista.backgroundColor=Hex("#ADBFC2");
        vista.clearFlags=CameraClearFlags.SolidColor;
        vista.GetUniversalAdditionalCameraData().antialiasing=AntialiasingMode.FastApproximateAntialiasing;
        camara.gameObject.AddComponent<AudioListener>();
        simulacro.vista=vista;
        simulacro.controlador=jugador.AddComponent<ControladorPrimeraPersona>();
        simulacro.interactor=jugador.AddComponent<InteractorJugador>();
        Asignar(simulacro.controlador,"camara",camara);
        Asignar(simulacro.controlador,"accionMover",AccionJugador("Move"));
        Asignar(simulacro.controlador,"accionMirar",AccionJugador("Look"));
        Asignar(simulacro.controlador,"accionCorrer",AccionJugador("Sprint"));
        Asignar(simulacro.controlador,"accionAgacharse",AccionJugador("Crouch"));
        var s=new SerializedObject(simulacro.controlador);
        s.FindProperty("capasTecho").intValue=1;
        s.ApplyModifiedPropertiesWithoutUndo();
        var limite=jugador.AddComponent<LimiteEscenario>();
        Asignar(limite,"controlador",simulacro.controlador);
        s=new SerializedObject(limite);
        s.FindProperty("limites").boundsValue=new Bounds(new Vector3(2,7,-6),new Vector3(34,18,37));
        s.ApplyModifiedPropertiesWithoutUndo();
        Asignar(simulacro.interactor,"camara",vista);
        Asignar(simulacro.interactor,"accionInteractuar",AccionJugador("Interact"));
        s=new SerializedObject(simulacro.interactor);
        s.FindProperty("capas").intValue=1;
        s.FindProperty("alcance").floatValue=2.7f;
        s.ApplyModifiedPropertiesWithoutUndo();
    }

    InputActionReference AccionJugador(string nombre)
    {
        string ruta=AssetsGenerados+"/Accion"+nombre+".asset";
        var referencia=AssetDatabase.LoadAssetAtPath<InputActionReference>(ruta);
        if (referencia != null) return referencia;
        var entradas=AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        var accion=entradas.FindActionMap("Player",true).FindAction(nombre,true);
        referencia=InputActionReference.Create(accion);
        AssetDatabase.CreateAsset(referencia,ruta);
        return referencia;
    }

    void PrepararEmergencia()
    {
        var equipo=Grupo("Equipo de emergencia",null,Vector3.zero);
        Vector3 p=new Vector3(-4.42f,1.45f,-2.085f);
        var pulsador=Cubo(equipo,"Pulsador de alarma",p,new Vector3(.29f,.30f,.15f),rojo);
        Cubo(pulsador.transform,"Indicador",p+new Vector3(0,.016f,.088f),new Vector3(.46f,.18f,.14f),claro,false);
        Placa(equipo,"ALARMA",p+Vector3.up*.35f,.67f,.205f,180,zocalo);
        boton=pulsador.AddComponent<InteraccionFicct>();
        boton.simulacro=simulacro;
        boton.accion=InteraccionFicct.Accion.Alarma;

        simulacro.alarma=simulacro.gameObject.AddComponent<AudioSource>();
        simulacro.alarma.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Alarma.wav");
        simulacro.alarma.playOnAwake=false;
        simulacro.alarma.loop=true;
        simulacro.alarma.volume=.19f;

        p=new Vector3(-1.13f,.89f,-1.91f);
        var objeto=ModeloExtintor(equipo,"Extintor recogible",p,true);
        extintor=objeto.gameObject.AddComponent<InteraccionFicct>();
        extintor.simulacro=simulacro;
        extintor.accion=InteraccionFicct.Accion.Extintor;
        Placa(equipo,"EXTINTOR",p+Vector3.up*.73f,.81f,.24f,180,zocalo);

        var mano=ModeloExtintor(camara,"Extintor en mano",camara.position,false);
        mano.localPosition=new Vector3(.33f,-.43f,.65f);
        mano.localRotation=Quaternion.Euler(-18,18,-18);
        mano.localScale=Vector3.one*.76f;
        simulacro.extintorMano=mano.gameObject;
        var particulas=Grupo("Chorro",mano,mano.position).gameObject.AddComponent<ParticleSystem>();
        particulas.transform.localPosition=new Vector3(-.14f,.25f,.08f);
        particulas.transform.localRotation=Quaternion.Euler(15,-18,18);
        var main=particulas.main;
        main.playOnAwake=false;
        main.loop=true;
        main.startColor=new Color(.84f,.95f,1f,.73f);
        main.startLifetime=new ParticleSystem.MinMaxCurve(.15f,.42f);
        main.startSpeed=new ParticleSystem.MinMaxCurve(8f,13f);
        main.startSize=new ParticleSystem.MinMaxCurve(.05f,.15f);
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        var emision=particulas.emission;
        emision.rateOverTime=150f;
        var forma=particulas.shape;
        forma.shapeType=ParticleSystemShapeType.Cone;
        forma.angle=11;
        forma.radius=.045f;
        var renderer=particulas.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Mat_HumoFuego.mat");
        simulacro.chorro=particulas;

        var obstaculos=Grupo("Cierre dinámico",equipo,Vector3.zero);
        var escombros=Cubo(obstaculos,"Escombros en salida este",new Vector3(11.85f,.95f,0),new Vector3(.82f,1.9f,3.09f),ColorMaterial("Escombro","#534B46"));
        var obstaculo=escombros.AddComponent<NavMeshObstacle>();
        obstaculo.shape=NavMeshObstacleShape.Box;
        obstaculo.size=new Vector3(1.23f,1.08f,1.13f);
        obstaculo.carving=true;
        obstaculo.carveOnlyStationary=false;
        for(int i=0;i<7;i++)
        {
            var pieza=Cubo(obstaculos,"Fragmento de mampostería",new Vector3(11.4f-(i%3)*.24f,.33f+(i%3)*.53f,-1.2f+i*.39f),
                new Vector3(.55f,.45f,.64f),i%2==0?hormigon:muro,false);
            pieza.transform.rotation=Quaternion.Euler(9+i*7, Cifra(i)*9,13-i*4);
        }
        Placa(obstaculos,"PASO BLOQUEADO",new Vector3(11.18f,1.48f,0),2f,.32f,90,rojo);
        simulacro.bloqueo=equipo.gameObject.AddComponent<BloqueoRuta>();
        var serializado=new SerializedObject(simulacro.bloqueo);
        var objetos=serializado.FindProperty("objetosBloqueo");
        objetos.arraySize=1;
        objetos.GetArrayElementAtIndex(0).objectReferenceValue=obstaculos.gameObject;
        serializado.ApplyModifiedPropertiesWithoutUndo();

        simulacro.focos=new[]
        {
            Foco("Foco pequeño · sala de planta baja",new Vector3(1.65f,0,-.56f),0,false,equipo),
            Foco("Incendio grande · salida este",new Vector3(11.15f,0,1.24f),13,true,equipo),
            Foco("Propagación · piso 2",new Vector3(10.78f,Altura,4.1f),28,true,equipo),
            Foco("Propagación · piso 3",new Vector3(10.8f,Altura*2,-3.55f),50,true,equipo),
            Foco("Propagación · piso 4",new Vector3(9.7f,Altura*3,5.16f),74,true,equipo)
        };
    }

    static int Cifra(int indice) => (7*indice + 11) % 13;

    Transform ModeloExtintor(Transform padre,string nombre,Vector3 p,bool interactivo)
    {
        Transform raiz=Grupo(nombre,padre,p);
        Cilindro(raiz,"Depósito",p,new Vector3(.26f,.25f,.26f),rojo,interactivo);
        Esfera(raiz,"Hombro",p+Vector3.up*.238f,new Vector3(.255f,.10f,.255f),rojo);
        Cilindro(raiz,"Válvula",p+Vector3.up*.30f,new Vector3(.095f,.035f,.095f),metal,false);
        Cubo(raiz,"Palanca",p+new Vector3(0,.36f,-.044f),new Vector3(.10f,.048f,.235f),negro,false);
        Cubo(raiz,"Etiqueta",p+new Vector3(0,.045f,.131f),new Vector3(.13f,.16f,.012f),claro,false);
        Cubo(raiz,"Manguera",p+new Vector3(-.138f,.11f,0),new Vector3(.05f,.34f,.05f),negro,false);
        return raiz;
    }

    Fuego Foco(string nombre,Vector3 p,float retraso,bool grande,Transform equipo)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fuego.prefab");
        var instancia=(GameObject)PrefabUtility.InstantiatePrefab(prefab,equipo);
        instancia.name=nombre;
        instancia.transform.position=p;
        var foco=instancia.GetComponent<Fuego>();
        if (foco == null) throw new InvalidOperationException("El prefab Fuego debe incluir su script Fuego.");
        foco.retraso=retraso;
        foco.grande=grande;
        return foco;
    }

    void CrearPersonas()
    {
        var gente=Grupo("Personas · NavMesh",null,Vector3.zero);
        var personas=new List<PersonaFicct>();
        for (int nivel=0;nivel<4;nivel++)
        for (int i=0;i<6;i++)
        {
            float y=nivel*Altura;
            int aula=i%3;
            int lado=i<3?1:-1;
            if (nivel==0 && i==5) { aula=1; lado=1; }
            float centro=Accesos[aula];
            float z=(nivel==0 && i==5?6.35f:4.9f)*lado;
            Vector3 inicio=new Vector3(centro,y+.025f,z);
            var persona=CrearPersona(gente,inicio,$"Estudiante {personas.Count+1:00}",personas.Count,false,false);
            persona.recorrido=new[]
            {
                Muestra(new Vector3(centro,y,.76f*lado)),
                Muestra(new Vector3(Accesos[(aula+1)%3],y,1.2f*lado)),
                Muestra(new Vector3(Accesos[(aula+1)%3],y,3.65f*lado)),
                Muestra(inicio)
            };
            personas.Add(persona);
        }

        personas.Add(CrearPersona(gente,new Vector3(-3.13f,Altura,-4.4f),"Lucía",24,true,true));
        personas.Add(CrearPersona(gente,new Vector3(3.05f,Altura*2,4.7f),"Mateo",25,true,false));
        personas.Add(CrearPersona(gente,new Vector3(-3.13f,Altura*3,-4.65f),"Camila",26,true,false));
        simulacro.personas=personas.ToArray();
    }

    PersonaFicct CrearPersona(Transform gente,Vector3 inicio,string nombre,int id,bool ayuda,bool desorientada)
    {
        inicio=Muestra(inicio);
        var persona=Grupo(nombre,gente,inicio);
        var agente=persona.gameObject.AddComponent<NavMeshAgent>();
        agente.enabled=false;
        agente.radius=.24f;
        agente.height=1.72f;
        agente.acceleration=10f;
        agente.angularSpeed=490f;
        agente.stoppingDistance=ayuda?.55f:.15f;
        agente.avoidancePriority=ayuda?12+id%3:25+id*2;
        agente.autoRepath=true;
        agente.obstacleAvoidanceType=ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        if (ayuda)
        {
            var area=persona.gameObject.AddComponent<CapsuleCollider>();
            area.center=Vector3.up*.91f;
            area.height=1.72f;
            area.radius=.26f;
        }

        var comportamiento=persona.gameObject.AddComponent<PersonaFicct>();
        comportamiento.simulacro=simulacro;
        comportamiento.nombreVisible=nombre;
        comportamiento.necesitaAyuda=ayuda;
        comportamiento.desorientada=desorientada;
        comportamiento.velocidad=1.48f+(id%7)*.23f;
        comportamiento.plazaPatio=Muestra(new Vector3(5.56f+(id%9)*.90f,0,-15.3f-(id/9)*1.42f));
        comportamiento.recorrido=Array.Empty<Vector3>();
        if (ayuda)
        {
            var interactuar=persona.gameObject.AddComponent<InteraccionFicct>();
            interactuar.simulacro=simulacro;
            interactuar.accion=InteraccionFicct.Accion.Rescate;
            interactuar.persona=comportamiento;
            Placa(persona,desorientada?"LUCÍA  /  DESORIENTADA":$"{nombre.ToUpperInvariant()}  /  AYUDA",
                inicio+new Vector3(0,1.93f,.09f),1.68f,.24f,inicio.z<0?180:0,rojo);
        }

        string[] ropaColores={"#2D5069","#BC6941","#704E72","#507751","#205F67","#A1743F"};
        string[] pielColores={"#C98E66","#E3AF82","#95664F","#AF7959","#CE9972"};
        var ropa=ColorMaterial("Uniforme "+id%ropaColores.Length,ropaColores[id%ropaColores.Length]);
        var piel=ColorMaterial("Piel "+id%pielColores.Length,pielColores[id%pielColores.Length]);
        var cuerpo=Grupo("Figura",persona,inicio);
        comportamiento.cuerpo=cuerpo;
        float altura= .93f + (id%5)*.034f;
        cuerpo.localScale=Vector3.one*altura;
        Cubo(cuerpo,"Torso",inicio+new Vector3(0,1.113f,0),new Vector3(.38f,.53f,.245f),ropa,false);
        Esfera(cuerpo,"Cuello",inicio+Vector3.up*1.40f,new Vector3(.114f,.14f,.115f),piel);
        Esfera(cuerpo,"Rostro",inicio+Vector3.up*1.57f,new Vector3(.269f,.316f,.273f),piel);
        Esfera(cuerpo,"Cabello",inicio+new Vector3(0,1.666f,-.024f),new Vector3(.286f,.19f,.273f),negro);
        Cubo(cuerpo,"Mochila",inicio+new Vector3(0,1.12f,-.191f),new Vector3(.30f,.37f,.18f),metal,false);
        for(int lado=-1;lado<=1;lado+=2)
        {
            var brazo=Cubo(cuerpo,"Brazo",inicio+new Vector3(lado*.241f,1.08f,.015f),new Vector3(.117f,.40f,.139f),ropa,false);
            brazo.transform.localRotation=Quaternion.Euler(0,0,lado*11);
            Esfera(cuerpo,"Mano",inicio+new Vector3(lado*.28f,.856f,.026f),new Vector3(.112f,.149f,.111f),piel);
            var articulacion=Grupo("Cadera",cuerpo,inicio+new Vector3(lado*.105f,.85f,0));
            Cubo(articulacion,"Pierna",inicio+new Vector3(lado*.105f,.49f,0),new Vector3(.155f,.67f,.169f),negro,false);
            Cubo(articulacion,"Calzado",inicio+new Vector3(lado*.105f,.13f,.048f),new Vector3(.172f,.12f,.257f),metal,false);
            if(lado<0) comportamiento.piernaIzquierda=articulacion;
            else comportamiento.piernaDerecha=articulacion;
        }
        return comportamiento;
    }

    static Vector3 Muestra(Vector3 posicion)
    {
        if (NavMesh.SamplePosition(posicion,out var muestra,.85f,NavMesh.AllAreas)) return muestra.position;
        throw new InvalidOperationException("Posición sin NavMesh: " + posicion);
    }

    void CrearHUD()
    {
        var canvas=new GameObject("HUD · Simulacro",typeof(Canvas),typeof(CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var escala=canvas.GetComponent<CanvasScaler>();
        escala.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution=new Vector2(1280,720);
        escala.matchWidthOrHeight=.5f;
        var borde=Hex("#D2EEEA");
        var fondo=new Color(.025f,.092f,.106f,.95f);
        var superior=new Vector2(0,1);
        var inferior=new Vector2(0,0);
        var centro=new Vector2(.5f,.5f);
        var der=new Vector2(1,0);
        simulacro.overlayHumo=Imagen(canvas.transform,"Velo del humo",centro,Vector2.zero,new Vector2(1280,720),Color.clear);
        simulacro.overlayHumo.rectTransform.anchorMin=Vector2.zero;
        simulacro.overlayHumo.rectTransform.anchorMax=Vector2.one;
        simulacro.overlayHumo.rectTransform.sizeDelta=Vector2.zero;

        var panel=Imagen(canvas.transform,"Estado",superior,new Vector2(212,-79),new Vector2(376,112),fondo);
        Imagen(panel.transform,"Identidad",new Vector2(0,.5f),new Vector2(2,0),new Vector2(4,112),Hex("#53BAA5"));
        simulacro.estado=TextoHUD(panel.transform,"Estado",centro,new Vector2(0,27),new Vector2(333,36),25,borde,TextAlignmentOptions.Left);
        simulacro.objetivos=TextoHUD(panel.transform,"Objetivos",centro,new Vector2(0,-20),new Vector2(333,54),17,Color.white,TextAlignmentOptions.Left);
        var panelVida=Imagen(canvas.transform,"Salud",inferior,new Vector2(139,66),new Vector2(230,77),fondo);
        simulacro.salud=TextoHUD(panelVida.transform,"Salud",centro,new Vector2(0,14),new Vector2(194,26),18,borde,TextAlignmentOptions.Left);
        Imagen(panelVida.transform,"Fondo de barra",centro,new Vector2(0,-16),new Vector2(194,9),Hex("#30444A"));
        simulacro.barra=Imagen(panelVida.transform,"Barra de salud",centro,new Vector2(0,-16),new Vector2(194,9),Hex("#59C0A6"));
        simulacro.barra.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        simulacro.barra.type=Image.Type.Filled;
        simulacro.barra.fillMethod=Image.FillMethod.Horizontal;
        var equipo=Imagen(canvas.transform,"Controles",der,new Vector2(-132,66),new Vector2(216,77),fondo);
        simulacro.herramienta=TextoHUD(equipo.transform,"Equipo",centro,Vector2.zero,new Vector2(181,57),17,borde,TextAlignmentOptions.Left);
        var reticula=Imagen(canvas.transform,"Retícula",centro,Vector2.zero,new Vector2(5,5),Color.white);
        simulacro.reticula=reticula.gameObject;
        simulacro.aviso=TextoHUD(canvas.transform,"Aviso",new Vector2(.5f,0),new Vector2(0,110),new Vector2(740,64),20,Color.white,TextAlignmentOptions.Center);
        var mensaje=TextoHUD(canvas.transform,"Interacción",centro,new Vector2(0,-47),new Vector2(440,36),23,borde,TextAlignmentOptions.Center);
        var ayuda=mensaje.gameObject.AddComponent<IndicacionHUD>();
        Asignar(ayuda,"texto",mensaje);
        Asignar(simulacro.interactor,"indicacion",ayuda);
        var informe=Imagen(canvas.transform,"Resultados",centro,Vector2.zero,new Vector2(730,420),fondo);
        Imagen(informe.transform,"Encabezado",new Vector2(.5f,1),new Vector2(0,-3),new Vector2(730,6),Hex("#53BAA5"));
        simulacro.informe=TextoHUD(informe.transform,"Balance de la partida",centro,Vector2.zero,new Vector2(668,368),22,Color.white,TextAlignmentOptions.Center);
        simulacro.panelResultados=informe.gameObject;
        informe.gameObject.SetActive(false);
        CrearKevin(canvas);
    }

    static RectTransform Rectangulo(Transform p,string nombre,Vector2 ancla,Vector2 posicion,Vector2 tamano)
    {
        var rect=new GameObject(nombre,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(p,false);
        rect.anchorMin=rect.anchorMax=ancla;
        rect.anchoredPosition=posicion;
        rect.sizeDelta=tamano;
        return rect;
    }

    static Image Imagen(Transform p,string nombre,Vector2 ancla,Vector2 posicion,Vector2 tamano,Color color)
    {
        var imagen=Rectangulo(p,nombre,ancla,posicion,tamano).gameObject.AddComponent<Image>();
        imagen.color=color;
        imagen.raycastTarget=false;
        return imagen;
    }

    TMP_Text TextoHUD(Transform p,string nombre,Vector2 ancla,Vector2 posicion,Vector2 tamano,float puntos,Color color,TextAlignmentOptions alineacion)
    {
        var texto=Rectangulo(p,nombre,ancla,posicion,tamano).gameObject.AddComponent<TextMeshProUGUI>();
        texto.font=fuente;
        texto.fontSize=puntos;
        texto.fontWeight=FontWeight.SemiBold;
        texto.color=color;
        texto.alignment=alineacion;
        texto.raycastTarget=false;
        texto.textWrappingMode=TextWrappingModes.Normal;
        return texto;
    }
}

