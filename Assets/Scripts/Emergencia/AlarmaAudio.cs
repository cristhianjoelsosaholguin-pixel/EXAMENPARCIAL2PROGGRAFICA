using UnityEngine;

public class AlarmaAudio : MonoBehaviour
{
    AudioSource fuente;

    void Awake()
    {
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = true;
        fuente.volume = 0.25f;
        fuente.clip = CrearAlarma();
    }

    AudioClip CrearAlarma()
    {
        const int frecuencia = 44100;
        const float duracion = 1f;
        float[] datos = new float[frecuencia];
        for (int i = 0; i < datos.Length; i++)
        {
            float t = i / (float)frecuencia;
            float tono = Mathf.Sin(2f * Mathf.PI * (t < .5f ? 880f : 660f) * t) * .35f;
            datos[i] = tono;
        }
        AudioClip clip = AudioClip.Create("AlarmaProcedural", datos.Length, 1, frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }

    public void Activar() => fuente.Play();

    public void Detener() => fuente.Stop();
}
