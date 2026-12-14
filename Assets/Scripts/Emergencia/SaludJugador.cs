using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
// La vida del jugador. Si toca el fuego se prende: pierde vida poco a poco,
// la pantalla se pone roja y ve llamas. Si la vida llega a 0, pierde.
public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float vidaMaxima = 100f;
    [SerializeField] float danoFuegoPorSegundo = 20f;
    [SerializeField] float danoHumoParado = 8f;
    [SerializeField] float danoHumoAgachado = 2f;
    [SerializeField] float segundosEnLlamas = 2f;   // sigue ardiendo un rato después de salir del fuego
    [SerializeField] float danoPorSegundoAgachado = 10f;
 
    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Slider barraVida;
    [SerializeField] Image pantallaRoja;
    [SerializeField] ParticleSystem llamasEnVista;
    [SerializeField] AudioSource sonidoQuemadura;
    [SerializeField] GameObject mensajeFinal;
 
    float vida;
    float tiempoEnLlamas;   // segundos que le quedan ardiendo
    bool derrotado;
 
    public float Salud => vida;
 
    void Start()
    {
        vida = vidaMaxima;
        barraVida.maxValue = vidaMaxima;
        barraVida.value = vida;
        mensajeFinal.SetActive(false);
    }
 
    // La llama el fuego en cada cuadro mientras el jugador lo toca.
    public void Prender()
    {
        tiempoEnLlamas = segundosEnLlamas;
    }
 
    void Update()
    {
        if (derrotado)
        {
            // Con R se vuelve a cargar la escena desde el principio.
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
 
        bool ardiendo = tiempoEnLlamas > 0f;
        if (ardiendo) tiempoEnLlamas -= Time.deltaTime;
 
        if (HumoAmbiente.HayHumoActivo)
        {
            bool agachado = controlador != null && controlador.EstaAgachado;
            vida -= (ardiendo ? danoFuegoPorSegundo : (agachado ? danoHumoAgachado : danoHumoParado)) * Time.deltaTime;
        }
        else if (ardiendo)
        {
            vida -= danoFuegoPorSegundo * Time.deltaTime;
        }
 
        barraVida.value = vida;
        if (vida <= 0f)
        {
            Perder();
            return;
        }
    }
 
    void Perder()
    {
        if (derrotado) return;
        derrotado = true;
        vida = 0f;
        barraVida.value = 0f;
        controlador.enabled = false;   // ya no se mueve, y su OnDisable libera el ratón
        llamasEnVista.Stop();
        sonidoQuemadura.Stop();
        mensajeFinal.SetActive(true);
        Debug.Log("El jugador se quemó.");
    }
}
