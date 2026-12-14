using UnityEngine;

public class FuegoPropagable : MonoBehaviour
{
    [SerializeField] bool grande;
    [SerializeField] float radioExtincion = 2f;
    [SerializeField] int vida = 3;

    ParticleSystem llamas;
    Light luz;
    bool activo;
    SaludJugador jugadorDentro;

    void Awake()
    {
        llamas = GetComponentInChildren<ParticleSystem>();
        luz = GetComponentInChildren<Light>();
        if (luz != null) luz.enabled = false;
        if (llamas != null) llamas.Stop();
    }

    public void Encender()
    {
        if (activo) return;
        activo = true;
        if (llamas != null) llamas.Play();
        if (luz != null) luz.enabled = true;
    }

    public void PropagarAhora()
    {
        if (!activo) Encender();
    }

    void Update()
    {
        if (!activo) return;
        if (luz != null) luz.intensity = Mathf.PingPong(Time.time * 4f, 2f) + 1f;
        if (jugadorDentro != null) jugadorDentro.Prender();
    }

    public bool Extinguir(Vector3 origen)
    {
        if (grande || !activo) return false;
        if (Vector3.Distance(transform.position, origen) > radioExtincion) return false;
        vida--;
        if (vida <= 0)
        {
            activo = false;
            if (llamas != null) llamas.Stop();
            if (luz != null) luz.enabled = false;
            gameObject.SetActive(false);
        }
        return true;
    }

    public bool EsGrande => grande;

    void OnTriggerEnter(Collider otro)
    {
        jugadorDentro = otro.GetComponent<SaludJugador>() ?? jugadorDentro;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) jugadorDentro = null;
    }
}
