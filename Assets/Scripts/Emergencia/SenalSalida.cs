using UnityEngine;

public class SenalSalida : MonoBehaviour
{
    [SerializeField] Renderer señal;
    [SerializeField] float velocidadParpadeo = 2f;

    public enum EstadoSeñal { Normal, Emergencia, Bloqueada }
    EstadoSeñal estado;

    void Awake()
    {
        if (señal == null) señal = GetComponent<Renderer>();
        if (señal != null) señal.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        estado = EstadoSeñal.Normal;
    }

    public void ConfigurarEstado(EstadoSeñal nuevoEstado) => estado = nuevoEstado;

    void Update()
    {
        if (señal == null) return;
        Color color = estado == EstadoSeñal.Bloqueada ? Color.red : (estado == EstadoSeñal.Emergencia ? Color.green : Color.cyan);
        if (estado == EstadoSeñal.Emergencia) color *= .7f + Mathf.PingPong(Time.time * velocidadParpadeo, .3f);
        señal.material.color = color;
        if (señal.material.HasProperty("_EmissionColor"))
        {
            señal.material.EnableKeyword("_EMISSION");
            señal.material.SetColor("_EmissionColor", color * 2f);
        }
    }
}
