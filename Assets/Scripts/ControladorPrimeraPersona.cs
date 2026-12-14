using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float velocidadAgachado = 1.7f;
    [SerializeField] float gravedad = -20f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;
    bool agachado;

    public bool EstaAgachado => agachado;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }

    void OnEnable()
    {
        if (accionMover != null) accionMover.action.Enable();
        if (accionMirar != null) accionMirar.action.Enable();
        if (accionCorrer != null) accionCorrer.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        Mirar();
        Mover();
    }

    void Mirar()
    {
        Vector2 raton = Mouse.current != null ? Mouse.current.delta.ReadValue() * sensibilidad : Vector2.zero;
        if (accionMirar != null) raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        if (camara != null) camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        Vector2 entrada = Vector2.zero;
        if (accionMover != null) entrada = accionMover.action.ReadValue<Vector2>();
        else if (Keyboard.current != null)
        {
            entrada.x = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
            entrada.y = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
        }

        agachado = Keyboard.current != null && (Keyboard.current.cKey.isPressed || Keyboard.current.leftCtrlKey.isPressed);
        bool corriendo = accionCorrer != null ? accionCorrer.action.IsPressed() : (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed);
        float velocidad = agachado ? velocidadAgachado : (corriendo ? velocidadCorrer : velocidadCaminar);

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion.normalized * velocidad;
        if (controlador.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);

        controlador.height = Mathf.MoveTowards(controlador.height, agachado ? 1.1f : 2f, 4f * Time.deltaTime);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}