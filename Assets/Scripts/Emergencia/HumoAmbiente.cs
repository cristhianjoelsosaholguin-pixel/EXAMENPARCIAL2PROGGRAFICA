using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.06f;
    [SerializeField] float segundosHastaMaximo = 30;

    public static bool HayHumoActivo { get; private set; }
    bool activo;

    void Awake()
    {
        HayHumoActivo = false;
        RenderSettings.fog = false;
    }

    public void Activar()
    {
        activo = true;
        HayHumoActivo = true;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    public void FrenarHumo()
    {
        if (!activo) return;
        densidadMaxima = Mathf.Min(densidadMaxima, 0.025f);
        RenderSettings.fogDensity = Mathf.Min(RenderSettings.fogDensity, densidadMaxima);
    }

    void Update()
    {
        if (!activo) return;
        float paso = densidadMaxima / segundosHastaMaximo * Time.deltaTime;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, densidadMaxima, paso);
    }
}
