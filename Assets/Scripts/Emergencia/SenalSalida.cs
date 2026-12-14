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
        if (señal != null)
        {
            Shader shader = Shader.Find("FICCT/SenalSalida");
            if (shader != null) señal.material = new Material(shader);
            else señal.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        }
        estado = EstadoSeñal.Normal;
    }

    public void ConfigurarEstado(EstadoSeñal nuevoEstado) => estado = nuevoEstado;

    void Update()
    {
        if (señal == null) return;
        Color color = estado == EstadoSeñal.Bloqueada ? Color.red : (estado == EstadoSeñal.Emergencia ? Color.green : Color.cyan);
        if (estado == EstadoSeñal.Emergencia) color *= .7f + Mathf.PingPong(Time.time * velocidadParpadeo, .3f);
        señal.material.color = color;
        if (señal.material.HasProperty("_Color")) señal.material.SetColor("_Color", color);
        if (señal.material.HasProperty("_Blink")) señal.material.SetFloat("_Blink", estado == EstadoSeñal.Emergencia ? 1f : 0f);
    }
}
