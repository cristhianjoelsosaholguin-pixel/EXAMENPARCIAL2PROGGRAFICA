using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class GeneradorEscenarioFICCT : MonoBehaviour
{
    readonly Material[] materiales = new Material[0];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Inicializar()
    {
        if (FindObjectOfType<GeneradorEscenarioFICCT>() == null)
            new GameObject("Generador_FICCT").AddComponent<GeneradorEscenarioFICCT>();
    }

    void Awake()
    {
        ConstruirFICCT();
        ConfigurarJugador();
        ConfigurarSistema();
        CrearPersonas();
        CrearMisiones();
        CrearFuegoYEscenas();
        CrearNavMesh();
    }

    Material Mat(Color color)
    {
        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        m.color = color;
        return m;
    }

    GameObject Cubo(string nombre, Vector3 pos, Vector3 escala, Color color, bool trigger = false)
    {
        GameObject g = new GameObject(nombre);
        g.transform.position = pos;
        g.transform.localScale = escala;
        MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = Mat(color);
        g.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        BoxCollider c = g.AddComponent<BoxCollider>(); c.isTrigger = trigger;
        g.isStatic = true;
        return g;
    }

    void ConstruirFICCT()
    {
        Cubo("SueloPatio", new Vector3(0,-.25f,28), new Vector3(30,.5f,22), new Color(.25f,.42f,.22f));
        Cubo("SueloEdificio", new Vector3(0,-.25f,0), new Vector3(24,.5f,20), new Color(.55f,.55f,.55f));

        for (int piso=0; piso<4; piso++)
        {
            float y = piso * 4f;
            Cubo("Piso_"+(piso+1), new Vector3(0,y,0), new Vector3(24,.35f,20), new Color(.65f,.65f,.65f));

            Cubo("MuroSur_"+piso, new Vector3(0,y+2f,10), new Vector3(24,4f,.35f), new Color(.75f,.75f,.75f));
            Cubo("MuroNorte_"+piso, new Vector3(0,y+2f,-10), new Vector3(24,4f,.35f), new Color(.75f,.75f,.75f));
            Cubo("MuroEste_"+piso, new Vector3(12,y+2f,0), new Vector3(.35f,4f,20), new Color(.75f,.75f,.75f));
            Cubo("MuroOeste_"+piso, new Vector3(-12,y+2f,0), new Vector3(.35f,4f,20), new Color(.75f,.75f,.75f));

            Cubo("Aula1_Pared_"+piso, new Vector3(-4,y+2f,0), new Vector3(.25f,4f,12), new Color(.7f,.7f,.7f));
            Cubo("Aula2_Pared_"+piso, new Vector3(4,y+2f,0), new Vector3(.25f,4f,12), new Color(.7f,.7f,.7f));

            // Puertas abiertas mediante huecos visuales en los extremos de las paredes.
            Cubo("Cartel_Piso_"+piso, new Vector3(-10,y+3f,9.75f), new Vector3(3,.8f,.1f), piso==0?Color.red:Color.blue);

            // Escaleras de acceso visual y rampas navegables.
            GameObject escalera=Cubo("Escalera_"+piso,new Vector3(-9,y+2f,5),new Vector3(5,.15f,3),new Color(.35f,.35f,.35f));
            escalera.transform.rotation=Quaternion.Euler(22f,0f,0f);
        }

        Cubo("Azotea", new Vector3(0,16.2f,0), new Vector3(24,.4f,20), new Color(.65f,.65f,.65f));

        // Señales verdes de salida normal y emergencia.
        GameObject salidaPrincipal=Cubo("SalidaPrincipal", new Vector3(0,2f,19.3f), new Vector3(4,3f,.3f), Color.green, true);
        salidaPrincipal.AddComponent<SenalSalida>().ConfigurarEstado(SenalSalida.EstadoSeñal.Normal);
        GameObject salidaEmergencia=Cubo("SalidaEmergencia", new Vector3(11.8f,2f,0), new Vector3(.3f,3f,4), Color.cyan, true);
        salidaEmergencia.AddComponent<SenalSalida>().ConfigurarEstado(SenalSalida.EstadoSeñal.Emergencia);
        Cubo("PuntoEncuentro", new Vector3(0,.1f,28), new Vector3(8,.2f,8), Color.green, true);

        // Bloqueo lateral tallado por NavMeshObstacle.
        GameObject bloqueo=Cubo("BloqueoRuta",new Vector3(11.7f,2f,5),new Vector3(.8f,4f,5),Color.black); bloqueo.SetActive(false);
        bloqueo.AddComponent<NavMeshObstacle>().enabled=false;
        bloqueo.AddComponent<BloqueoRuta>();

        // Zona de salida para finalizar.
        GameObject zona = GameObject.Find("PuntoEncuentro");
        zona.name="ZonaPatioPuntoEncuentro";
        zona.tag="Finish";
        zona.AddComponent<ZonaSalida>();
    }

    void ConfigurarJugador()
    {
        ControladorPrimeraPersona controlador = FindObjectOfType<ControladorPrimeraPersona>();
        if (controlador == null)
        {
            GameObject jugador = new GameObject("JugadorFPS");
            jugador.transform.position = new Vector3(0,1.2f,4);
            jugador.tag="Player";
            CharacterController cc=jugador.AddComponent<CharacterController>(); cc.height=2f;cc.radius=.35f;

            GameObject cam=new GameObject("CamaraJugador");cam.transform.SetParent(jugador.transform);cam.transform.localPosition=new Vector3(0,.75f,0);
            Camera c=cam.AddComponent<Camera>();c.nearClipPlane=.05f;cam.AddComponent<AudioListener>();
            controlador=jugador.AddComponent<ControladorPrimeraPersona>();
        }

        if (controlador.GetComponent<SaludJugador>() == null) controlador.gameObject.AddComponent<SaludJugador>();
        if (controlador.GetComponent<LimiteEscenario>() == null)
        {
            LimiteEscenario limite=controlador.gameObject.AddComponent<LimiteEscenario>();
            limite.enabled=true;
        }
    }

    void ConfigurarSistema()
    {
        if (FindObjectOfType<SimulacroManager>() == null) new GameObject("SimulacroManager").AddComponent<SimulacroManager>();
        Transform punto = GameObject.Find("ZonaPatioPuntoEncuentro")?.transform;
        SimulacroManager.Instancia.PuntoEncuentro = punto;
    }

    void CrearPersonas()
    {
        Transform encuentro = SimulacroManager.Instancia.PuntoEncuentro;
        for (int i=0;i<24;i++)
        {
            float piso=i%4*4f;
            Vector3 pos=new Vector3(Random.Range(-9f,9f),piso+.1f,Random.Range(-7f,7f));
            GameObject p=new GameObject("Persona_"+(i+1));p.transform.position=pos;

            GameObject cuerpo=new GameObject("Cuerpo");cuerpo.transform.SetParent(p.transform,false);cuerpo.transform.localPosition=Vector3.zero;
            MeshFilter mf=cuerpo.AddComponent<MeshFilter>();mf.sharedMesh=Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
            MeshRenderer mr=cuerpo.AddComponent<MeshRenderer>();mr.sharedMaterial=Mat(i%3==0?new Color(.2f,.5f,.9f):new Color(.8f,.65f,.45f));
            cuerpo.transform.localScale = new Vector3(.45f, 1f, .45f);
            CapsuleCollider col=p.AddComponent<CapsuleCollider>();col.height=1.8f;col.radius=.35f;col.center=Vector3.up;

            NavMeshAgent agente=p.AddComponent<NavMeshAgent>();agente.radius=.25f;agente.height=1.8f;agente.speed=1.8f;
            PersonaEvacuando ev=p.AddComponent<PersonaEvacuando>();

            Vector3[] actividad=new Vector3[]{pos,new Vector3(-6,piso+.1f,4),new Vector3(6,piso+.1f,-4),new Vector3(0,piso+.1f,7)};
            ev.Configurar(encuentro,actividad,i==7);
        }
    }

    void CrearMisiones()
    {
        Vector3[] lugares={new Vector3(-8,4.1f,-6),new Vector3(7,8.1f,-5),new Vector3(-7,12.1f,5)};
        for(int i=0;i<3;i++)
        {
            GameObject persona=Cubo("PersonaAtrapada_"+(i+1),lugares[i],new Vector3(.7f,1.7f,.7f),i==0?Color.red:Color.magenta,true);
            persona.isStatic=false;
            PersonaEvacuando ev=persona.AddComponent<PersonaEvacuando>();
            ev.Configurar(SimulacroManager.Instancia.PuntoEncuentro,new[]{lugares[i]},false);
            persona.AddComponent<PersonaAtrapada>();
        }

        GameObject pulsador=Cubo("PulsadorAlarma",new Vector3(-10,1.5f,9),new Vector3(.6f,.8f,.25f),Color.yellow);
        pulsador.isStatic=false; MisionInteractiva p=pulsador.AddComponent<MisionInteractiva>(); p.ConfigurarPulsador();

        GameObject puerta=Cubo("PuertaSeguridad",new Vector3(8,1.5f,9),new Vector3(2,.25f,.25f),Color.yellow);
        puerta.isStatic=false; MisionInteractiva m=puerta.AddComponent<MisionInteractiva>(); m.ConfigurarRevisionPuerta();

        GameObject revisionObj=Cubo("RevisionAulaLaboratorio",new Vector3(8,1.5f,-8),new Vector3(.8f,.8f,.8f),Color.yellow);
        MisionInteractiva revision=revisionObj.AddComponent<MisionInteractiva>(); revision.ConfigurarRevisionPuerta();
    }

    void CrearFuegoYEscenas()
    {
        Vector3[] fuegos={new Vector3(-8,1f,-7),new Vector3(7,5f,-6),new Vector3(-7,9f,6),new Vector3(8,13f,-5)};
        for(int i=0;i<fuegos.Length;i++)
        {
            GameObject f=Cubo("Fuego_"+(i+1),fuegos[i],new Vector3(1.2f,1f,1.2f),new Color(.3f,.05f,.01f),true);
            f.isStatic=false;
            ParticleSystem ps=f.AddComponent<ParticleSystem>();
            var main=ps.main;main.startColor=new ParticleSystem.MinMaxGradient(new Color(1f,.25f,.05f),Color.yellow);main.startSize=.35f;main.startSpeed=1.5f;
            ps.Stop();
            Light luz=f.AddComponent<Light>();luz.type=LightType.Point;luz.color=new Color(1f,.35f,.1f);luz.range=5f;luz.enabled=false;
            FuegoPropagable fp=f.AddComponent<FuegoPropagable>();
        }

        GameObject ext=Cubo("Extintor",new Vector3(-9,1f,7),new Vector3(.45f,.8f,.45f),Color.red);
        ext.isStatic=false;ext.AddComponent<ExtintorRecogible>();

        // Emergency lights and signs.
        for(int i=-1;i<=1;i++)
        {
            GameObject linterna=Cubo("LuzEmergencia_"+i,new Vector3(i*8f,3.2f,9.5f),new Vector3(.15f,.15f,.15f),Color.red);
            linterna.AddComponent<Light>().type=LightType.Point;
        }

        // Register the single HumoAmbiente with the alarm manager, not activated until emergency.
        HumoAmbiente[] humos=FindObjectsOfType<HumoAmbiente>(true);
        if(humos.Length==0)new GameObject("HumoEmergencia").AddComponent<HumoAmbiente>();

        CreateLucesAlarma();
        new GameObject("AlarmaProcedural").AddComponent<AlarmaAudio>();
    }

    void CreateLucesAlarma()
    {
        GameObject luzes=new GameObject("LucesAlarma");
        foreach (var linterna in FindObjectsOfType<Light>())
        {
            if (linterna.name.StartsWith("LuzEmergencia")) linterna.transform.SetParent(luzes.transform);
        }
        luzes.AddComponent<LucesAlarma>();
    }

    void CrearNavMesh()
    {
        NavMeshSurface surface=new GameObject("NavMesh_FICCT").AddComponent<NavMeshSurface>();
        surface.collectObjects=CollectObjects.All;
        surface.BuildNavMesh();
    }
}
