using UnityEngine;
using UnityEngine.AI;

public class BloqueoRuta : MonoBehaviour
{
    [SerializeField] float retraso = 0.5f;
    NavMeshObstacle obstaculo;

    void Awake()
    {
        obstaculo = GetComponent<NavMeshObstacle>();
        if (obstaculo != null) obstaculo.enabled = false;
    }

    public void ActivarBloqueo()
    {
        if (obstaculo != null)
        {
            obstaculo.enabled = true;
            obstaculo.carving = true;
            obstaculo.carveOnlyStationary = true;
        }

        gameObject.SetActive(true);
        foreach (var persona in FindObjectsOfType<PersonaEvacuando>())
        {
            var agente = persona.GetComponent<NavMeshAgent>();
            if (agente != null && agente.isOnNavMesh)
                agente.SetDestination(SimulacroManager.Instancia.PuntoEncuentro.position);
        }

        foreach (var señal in FindObjectsOfType<SenalSalida>())
        {
            if (señal.name.Contains("Emergencia") || señal.name.Contains("Salida"))
                señal.ConfigurarEstado(SenalSalida.EstadoSeñal.Bloqueada);
        }
    }
}
