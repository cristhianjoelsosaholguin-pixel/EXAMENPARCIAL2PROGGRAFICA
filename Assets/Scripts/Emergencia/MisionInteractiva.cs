using UnityEngine;
using UnityEngine.InputSystem;

public class MisionInteractiva : MonoBehaviour
{
    [SerializeField] bool pulsador;
    [SerializeField] bool revisarPuerta;
    [SerializeField] float alcance = 3f;

    bool cumplida;

    public void ConfigurarPulsador() { pulsador = true; revisarPuerta = false; }
    public void ConfigurarRevisionPuerta() { pulsador = false; revisarPuerta = true; }

    void Update()
    {
        if (cumplida || SimulacroManager.Instancia == null) return;
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        Camera cam = Camera.main;
        if (cam == null || Vector3.Distance(cam.transform.position, transform.position) > alcance) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, alcance) && (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform)))
        {
            cumplida = true;
            if (pulsador) SimulacroManager.Instancia.ActivarPulsador();
            if (revisarPuerta)
            {
                SimulacroManager.Instancia.CerrarPuerta();
                foreach (var humo in FindObjectsOfType<HumoAmbiente>()) humo.FrenarHumo();
            }
            Renderer r = GetComponent<Renderer>();
            if (r != null) r.material.color = Color.green;
            Debug.Log(pulsador ? "Pulsador activado." : "Puerta cerrada y humo reducido.");
        }
    }
}
