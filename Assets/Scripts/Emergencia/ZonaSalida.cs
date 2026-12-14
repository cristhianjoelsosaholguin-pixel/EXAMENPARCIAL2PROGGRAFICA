using UnityEngine;

public class ZonaSalida : MonoBehaviour
{
    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player") && SimulacroManager.Instancia != null)
            SimulacroManager.Instancia.JugadorLlegóSalida();
    }
}
