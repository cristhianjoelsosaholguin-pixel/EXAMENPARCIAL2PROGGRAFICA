using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimulacroManager : MonoBehaviour
{
    public static SimulacroManager Instancia { get; private set; }

    [SerializeField] float segundosAlarma = 6f;
    [SerializeField] float segundosBloqueo = 25f;
    [SerializeField] float tiempoLimite = 180f;

    public Transform PuntoEncuentro { get; set; }
    public bool EmergenciaActiva { get; private set; }
    public bool PulsadorActivado { get; private set; }
    public bool PuertaCerrada { get; private set; }
    public int PersonasRescatadas { get; private set; }
    public int PersonasTotalesRescatables { get; private set; } = 3;

    float tiempo;
    bool terminado;
    bool bloqueado;
    Canvas canvas;
    Text textoEstado, textoCronometro, textoFinal;
    GameObject panelFinal;
    Button botonReiniciar;
    Slider barraVida;
    SaludJugador saludJugador;

    void Awake()
    {
        Instancia = this;
        CrearUI();
    }

    void Start()
    {
        saludJugador = FindObjectOfType<SaludJugador>();
        Invoke(nameof(ActivarEmergencia), segundosAlarma);
        Invoke(nameof(BloquearRuta), segundosBloqueo);
    }

    void Update()
    {
        if (!terminado)
        {
            if (EmergenciaActiva) tiempo += Time.deltaTime;
            textoCronometro.text = string.Format("Tiempo: {0:00}:{1:00}", Mathf.FloorToInt(tiempo / 60f), Mathf.FloorToInt(tiempo % 60f));

            if (EmergenciaActiva && tiempo > tiempoLimite) Perder("Se agotó el tiempo de evacuación.");
            if (EmergenciaActiva && saludJugador != null && saludJugador.Salud <= 0f) Perder("El jugador perdió la conciencia.");
        }
    }

    public void ActivarEmergencia()
    {
        if (EmergenciaActiva) return;
        EmergenciaActiva = true;
        textoEstado.text = "¡ALERTA DE INCENDIO! Evacúa por las rutas verdes.";

        foreach (var persona in FindObjectsOfType<PersonaEvacuando>()) persona.Evacuar();
        foreach (var fuego in FindObjectsOfType<FuegoPropagable>()) fuego.Encender();
        foreach (var humo in FindObjectsOfType<HumoAmbiente>()) humo.Activar();
        foreach (var luces in FindObjectsOfType<LucesAlarma>()) luces.Activar();
        foreach (var señal in FindObjectsOfType<SenalSalida>()) señal.ConfigurarEstado(SenalSalida.EstadoSeñal.Emergencia);
        foreach (var alarma in FindObjectsOfType<AlarmaAudio>()) alarma.Activar();

        Invoke(nameof(ActivarPropagacion), 12f);
    }

    void ActivarPropagacion()
    {
        foreach (var fuego in FindObjectsOfType<FuegoPropagable>()) fuego.PropagarAhora();
    }

    public void BloquearRuta()
    {
        if (bloqueado || terminado) return;
        bloqueado = true;
        foreach (var bloqueo in FindObjectsOfType<BloqueoRuta>()) bloqueo.ActivarBloqueo();
        textoEstado.text = "RUTA BLOQUEADA: usa otra salida de emergencia.";
    }

    public void ActivarPulsador() => PulsadorActivado = true;

    public void CerrarPuerta() => PuertaCerrada = true;

    public void RegistrarRescatado()
    {
        PersonasRescatadas++;
        textoEstado.text = "Persona rescatada: " + PersonasRescatadas + "/" + PersonasTotalesRescatables;
    }

    public void JugadorLlegóSalida()
    {
        if (!EmergenciaActiva || terminado) return;
        bool misiones = PulsadorActivado && PuertaCerrada;
        bool todas = PersonasRescatadas >= PersonasTotalesRescatables;
        if (todas && misiones) Ganar();
        else Perder("Quedaron misiones incompletas o personas sin rescatar.");
    }

    void Ganar()
    {
        terminado = true;
        MostrarFinal(true, "SIMULACRO EXITOSO");
    }

    public void Perder(string motivo)
    {
        if (terminado) return;
        terminado = true;
        MostrarFinal(false, "SIMULACRO FRACASADO\n" + motivo);
    }

    void MostrarFinal(bool exito, string titulo)
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panelFinal.SetActive(true);
        textoFinal.text = titulo + "\nTiempo: " + tiempo.ToString("F1") + " s\nPersonas salvadas: " + PersonasRescatadas + " / " + PersonasTotalesRescatables + "\nMisiones cumplidas: " + (PulsadorActivado && PuertaCerrada ? "2 / 2" : "1 / 2") + "\nResultado: " + (exito ? "ÉXITO" : "FRACASO");
    }

    void CrearUI()
    {
        GameObject lienzoObj = new GameObject("Canvas_Simulacro");
        canvas = lienzoObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        lienzoObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        lienzoObj.AddComponent<GraphicRaycaster>();

        textoEstado = CrearTexto("Estado", 20, TextAnchor.UpperLeft, new Vector2(10, -10), new Vector2(700, 70), Color.white);
        textoCronometro = CrearTexto("Tiempo", 20, TextAnchor.UpperRight, new Vector2(-10, -10), new Vector2(300, 70), Color.yellow);

        barraVida = CrearBarraVida();

        panelFinal = new GameObject("PanelFinal");
        panelFinal.transform.SetParent(canvas.transform, false);
        RectTransform pr = panelFinal.AddComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;
        Image fondo = panelFinal.AddComponent<Image>();
        fondo.color = new Color(0f, 0f, 0f, 0.92f);

        textoFinal = CrearTexto("Resultado", 28, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(700, 280), Color.white, panelFinal.transform);
        botonReiniciar = CrearBoton(panelFinal.transform);
        panelFinal.SetActive(false);
    }

    Slider CrearBarraVida()
    {
        GameObject obj = new GameObject("Vida");
        obj.transform.SetParent(canvas.transform, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 1f); rt.anchoredPosition = new Vector2(20, -65); rt.sizeDelta = new Vector2(250, 20);
        Slider slider = obj.AddComponent<Slider>();
        slider.minValue = 0f; slider.maxValue = 100f;
        GameObject fondo = new GameObject("Fondo"); fondo.transform.SetParent(obj.transform, false); fondo.AddComponent<Image>().color = new Color(0.2f,0.2f,0.2f); RectTransform fr=(RectTransform)fondo.transform; fr.anchorMin=Vector2.zero; fr.anchorMax=Vector2.one; fr.sizeDelta=Vector2.zero;
        GameObject fill = new GameObject("Fill"); fill.transform.SetParent(obj.transform,false); fill.AddComponent<Image>().color=Color.green; RectTransform fi=(RectTransform)fill.transform; fi.anchorMin=new Vector2(0,0.25f);fi.anchorMax=new Vector2(1,0.75f);fi.offsetMin=new Vector2(2,-10);fi.offsetMax=new Vector2(-2,10); slider.fillRect=fi;
        return slider;
    }

    Text CrearTexto(string nombre, int tamano, TextAnchor alineacion, Vector2 posicion, Vector2 tam, Color color, Transform padre = null)
    {
        if (padre == null) padre = canvas.transform;
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(padre, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = alineacion == TextAnchor.UpperRight ? new Vector2(1f,1f) : (alineacion == TextAnchor.UpperLeft ? new Vector2(0f,1f) : new Vector2(0.5f,0.5f));
        rt.pivot = alineacion == TextAnchor.UpperRight ? new Vector2(1f,1f) : (alineacion == TextAnchor.UpperLeft ? new Vector2(0f,1f) : new Vector2(0.5f,0.5f));
        rt.anchoredPosition = posicion; rt.sizeDelta = tam;
        Text texto = obj.AddComponent<Text>(); texto.font = Font.CreateDynamicFontFromOSFont("Arial", tamano); texto.fontSize = tamano; texto.alignment = alineacion; texto.color = color; texto.text = "";
        return texto;
    }

    Button CrearBoton(Transform padre)
    {
        GameObject obj = new GameObject("Reiniciar"); obj.transform.SetParent(padre,false);
        RectTransform rt=obj.AddComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);rt.anchoredPosition=new Vector2(0,-160);rt.sizeDelta=new Vector2(220,55);
        Image img=obj.AddComponent<Image>();img.color=new Color(.15f,.35f,.75f);
        Text txt=CrearTexto("Texto",24,TextAnchor.MiddleCenter,Vector2.zero,new Vector2(220,55),Color.white,obj.transform);
        txt.text="REINICIAR";
        Button boton=obj.AddComponent<Button>();boton.onClick.AddListener(Reiniciar);
        return boton;
    }

    public Slider BarraVida => barraVida;

    void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
