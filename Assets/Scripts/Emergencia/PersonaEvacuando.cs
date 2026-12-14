using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;
    [SerializeField] float velocidadMinima = 1.1f;
    [SerializeField] float velocidadMaxima = 2.2f;
    [SerializeField] bool desorientada;
    [SerializeField] bool sigueAlJugador;

    NavMeshAgent agente;
    Vector3 positionCuerpo;
    Vector3[] puntosActividad;
    int indiceActividad;
    bool evacuando;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.speed = Random.Range(velocidadMinima, velocidadMaxima);
        agente.acceleration = agente.speed * 2f;
        positionCuerpo = cuerpo.localPosition;
    }

    public void Configurar(Transform encuentro, Vector3[] actividades, bool confundida)
    {
        puntoEncuentro = encuentro;
        puntosActividad = actividades;
        desorientada = confundida;
    }

    void Start()
    {
        if (puntosActividad != null && puntosActividad.Length > 0)
            InvokeRepeating(nameof(CaminarEnActividad), Random.Range(.2f, 2f), Random.Range(4f, 8f));
    }

    void CaminarEnActividad()
    {
        if (evacuando || desorientada) return;
        indiceActividad = (indiceActividad + 1) % puntosActividad.Length;
        agente.SetDestination(puntosActividad[indiceActividad]);
    }

    public void Evacuar()
    {
        evacuando = true;
        if (desorientada)
        {
            Invoke(nameof(EsperarGuia), 8f);
            return;
        }
        agente.isStopped = false;
        agente.SetDestination(puntoEncuentro.position);
    }

    void EsperarGuia()
    {
        if (!sigueAlJugador) agente.isStopped = true;
    }

    public void SeguirJugador(Transform jugador)
    {
        sigueAlJugador = true;
        evacuando = true;
        agente.isStopped = false;
        CancelInvoke(nameof(EsperarGuia));
        StartCoroutine(Seguir(jugador));
    }

    System.Collections.IEnumerator Seguir(Transform jugador)
    {
        while (sigueAlJugador && jugador != null)
        {
            agente.SetDestination(jugador.position);
            yield return new WaitForSeconds(.25f);
        }
    }

    void Update()
    {
        float rapidez = agente.velocity.magnitude / agente.speed;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;      
        cuerpo.localPosition = positionCuerpo + Vector3.up * rebote;

        if (evacuando && puntoEncuentro != null && agente.isOnNavMesh && !desorientada && !sigueAlJugador)
        {
            if (Random.value < .02f) agente.SetDestination(puntoEncuentro.position);
        }
    }

    public void DejarDeSeguir()
    {
        sigueAlJugador = false;
        agente.isStopped = false;
        if (puntoEncuentro != null) agente.SetDestination(puntoEncuentro.position);
    }
}
