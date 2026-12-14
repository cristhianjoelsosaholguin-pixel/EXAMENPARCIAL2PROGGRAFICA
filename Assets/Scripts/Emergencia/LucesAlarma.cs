using System;
using UnityEngine;

public class LucesAlarma : MonoBehaviour
{
    [SerializeField] Light[] luces;
    [SerializeField] Light sol;
    [SerializeField] float intensidadMaxima = 4f;
    [SerializeField] float velocidad = 2f;

    bool activas;

    void Awake()
    {
        luces = GetComponentsInChildren<Light>(true);
        if (sol == null) sol = RenderSettings.sun;
        foreach (Light luz in luces)
            if (luz != null) luz.enabled = false;
    }

    public void Activar()
    {
        activas = true;
        if (sol != null) sol.intensity = .35f;
        RenderSettings.ambientIntensity = .3f;
        foreach (Light luz in luces)
        {
            if (luz != null) luz.enabled = true;
        }
    }

    void Update()
    {
        if (!activas) return;
        float latido = PingPong(Time.time * velocidad, 1f);
        foreach (Light luz in luces)
            if (luz != null) luz.intensity = latido * intensidadMaxima;
    }

    float PingPong(float value, float length) => Mathf.PingPong(value, length);
}
