using UnityEngine;
using UnityEngine.InputSystem;

public class ExtintorRecogible : MonoBehaviour
{
    [SerializeField] float alcance = 3f;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, alcance)
            && (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform)))
        {
            Transform jugador = cam.transform.root;
            ExtintorJugador ext = jugador.GetComponentInChildren<ExtintorJugador>();
            if (ext == null) jugador.gameObject.AddComponent<ExtintorJugador>();
            else ext.Recoger();
            gameObject.SetActive(false);
            Debug.Log("Extintor recogido. Mantén clic izquierdo para usarlo.");
        }
    }
}
