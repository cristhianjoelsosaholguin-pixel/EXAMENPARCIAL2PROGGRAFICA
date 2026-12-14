using UnityEngine;
using UnityEngine.InputSystem;

public class ExtintorJugador : MonoBehaviour
{
    [SerializeField] float alcance = 5f;
    [SerializeField] float cantidad = 100f;

    bool recogido;
    ParticleSystem particulas;
    Camera camara;

    public void Recoger()
    {
        recogido = true;
        if (particulas == null) CrearParticulas();
    }

    void Start()
    {
        camara = GetComponentInChildren<Camera>();
        if (camara == null) camara = Camera.main;
    }

    void CrearParticulas()
    {
        GameObject efecto = new GameObject("ParticulasExtintor");
        efecto.transform.SetParent(camara != null ? camara.transform : transform);
        efecto.transform.localPosition = Vector3.forward * .8f;
        particulas = efecto.AddComponent<ParticleSystem>();
        var main = particulas.main;
        main.startSize = .12f; main.startSpeed = 8f; main.startLifetime = .35f;
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
        particulas.Stop();
    }

    void Update()
    {
        if (!recogido || camara == null) return;
        bool disparando = Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (disparando && cantidad > 0f)
        {
            cantidad -= 15f * Time.deltaTime;
            if (particulas != null && !particulas.isPlaying) particulas.Play();
            Ray ray = new Ray(camara.transform.position, camara.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit golpe, alcance))
            {
                FuegoPropagable fuego = golpe.collider.GetComponentInParent<FuegoPropagable>();
                if (fuego != null) fuego.Extinguir(golpe.point);
            }
        }
        else if (particulas != null && particulas.isPlaying) particulas.Stop();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) TryInteractuar();
    }

    void TryInteractuar() { }
    public bool Recogido => recogido;
}
