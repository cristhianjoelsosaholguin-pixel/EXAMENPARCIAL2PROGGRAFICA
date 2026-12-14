using UnityEngine;
using UnityEngine.InputSystem;

public class PersonaAtrapada : MonoBehaviour
{
    [SerializeField] string nombrePersona = "Estudiante";
    [SerializeField] float alcance = 3f;
    bool rescatada;

    public bool Rescatada => rescatada;

    void Update()
    {
        if (rescatada || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        Camera camara = Camera.main;
        if (camara == null) return;
        if (Physics.Raycast(camara.transform.position, camara.transform.forward, out RaycastHit golpe, alcance)
            && golpe.collider.transform.IsChildOf(transform))
        {
            Interactuar(camara.transform);
        }
    }

    public void Interactuar(Transform jugador)
    {
        if (rescatada) return;
        rescatada = true;
        PersonaEvacuando persona = GetComponent<PersonaEvacuando>();
        if (persona != null) persona.SeguirJugador(jugador);
        GetComponent<Renderer>().material.color = Color.cyan;
        Debug.Log(nombrePersona + " fue rescatada. Guíala hasta el patio.");
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!rescatada) return;
        if (otro.CompareTag("Finish") || otro.name.Contains("Patio") || (SimulacroManager.Instancia != null && SimulacroManager.Instancia.PuntoEncuentro != null && Vector3.Distance(transform.position, SimulacroManager.Instancia.PuntoEncuentro.position) < 3f))
        {
            SimulacroManager.Instancia.RegistrarRescatado();
            GetComponent<PersonaEvacuando>()?.DejarDeSeguir();
            enabled = false;
        }
    }
}
