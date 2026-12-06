using UnityEngine;
using System.Collections;

public class GestorMusica : MonoBehaviour
{
    [Header("Fuentes de musica")]
    [SerializeField] private AudioSource musicaExploracion;
    [SerializeField] private AudioSource musicaSuspenso;
    [SerializeField] private AudioSource musicaPersecucion;

    [Header("Volumenes")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenExploracion = 0.35f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenSuspenso = 0.55f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenPersecucion = 0.65f;

    [Header("Transiciones")]
    [SerializeField] private float duracionTransicion = 2f;
    [SerializeField] private float duracionTransicionPersecucion = 0.5f;
    [SerializeField] private float esperaExploracion = 5f;

    private Coroutine rutinaTransicion;
    private Coroutine rutinaEspera;

    private void Start()
    {
        if (musicaExploracion != null)
        {
            musicaExploracion.volume = volumenExploracion;

            if (!musicaExploracion.isPlaying)
                musicaExploracion.Play();
        }

        InicializarFuente(musicaSuspenso);
        InicializarFuente(musicaPersecucion);
    }

    private void InicializarFuente(AudioSource fuente)
    {
        if (fuente == null)
            return;

        fuente.volume = 0f;
        fuente.Stop();
    }

    public void ReproducirExploracion()
    {
        CambiarMusica(
            volumenExploracion,
            0f,
            0f,
            duracionTransicion
        );
    }

    public void ReproducirSuspenso()
    {
        CambiarMusica(
            0f,
            volumenSuspenso,
            0f,
            duracionTransicion
        );
    }

    public void ReproducirPersecucion()
    {
        CambiarMusica(
            0f,
            0f,
            volumenPersecucion,
            duracionTransicionPersecucion
        );
    }

    public void SilenciarMusica()
    {
        CambiarMusica(
            0f,
            0f,
            0f,
            duracionTransicion
        );
    }

    public void ReanudarExploracionConEspera()
    {
        CancelarEspera();

        rutinaEspera = StartCoroutine(
            EsperarParaReanudar()
        );
    }

    private IEnumerator EsperarParaReanudar()
    {
        yield return new WaitForSeconds(esperaExploracion);

        rutinaEspera = null;

        ReproducirExploracion();
    }

    private void CancelarEspera()
    {
        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }
    }

    private void CambiarMusica(
        float objetivoExploracion,
        float objetivoSuspenso,
        float objetivoPersecucion,
        float duracion)
    {
        CancelarEspera();

        if (rutinaTransicion != null)
            StopCoroutine(rutinaTransicion);

        rutinaTransicion = StartCoroutine(
            TransicionMusical(
                objetivoExploracion,
                objetivoSuspenso,
                objetivoPersecucion,
                duracion
            )
        );
    }

    private IEnumerator TransicionMusical(
        float objetivoExploracion,
        float objetivoSuspenso,
        float objetivoPersecucion,
        float duracion)
    {
        float inicioExploracion =
            ObtenerVolumen(musicaExploracion);

        float inicioSuspenso =
            ObtenerVolumen(musicaSuspenso);

        float inicioPersecucion =
            ObtenerVolumen(musicaPersecucion);

        PrepararFuente(
            musicaExploracion,
            objetivoExploracion
        );

        PrepararFuente(
            musicaSuspenso,
            objetivoSuspenso
        );

        PrepararFuente(
            musicaPersecucion,
            objetivoPersecucion
        );

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float t = Mathf.Clamp01(tiempo / duracion);

            AsignarVolumen(
                musicaExploracion,
                Mathf.Lerp(
                    inicioExploracion,
                    objetivoExploracion,
                    t
                )
            );

            AsignarVolumen(
                musicaSuspenso,
                Mathf.Lerp(
                    inicioSuspenso,
                    objetivoSuspenso,
                    t
                )
            );

            AsignarVolumen(
                musicaPersecucion,
                Mathf.Lerp(
                    inicioPersecucion,
                    objetivoPersecucion,
                    t
                )
            );

            yield return null;
        }

        FinalizarFuente(
            musicaExploracion,
            objetivoExploracion
        );

        FinalizarFuente(
            musicaSuspenso,
            objetivoSuspenso
        );

        FinalizarFuente(
            musicaPersecucion,
            objetivoPersecucion
        );

        rutinaTransicion = null;
    }

    private float ObtenerVolumen(AudioSource fuente)
    {
        return fuente != null ? fuente.volume : 0f;
    }

    private void AsignarVolumen(
        AudioSource fuente,
        float volumen)
    {
        if (fuente != null)
            fuente.volume = volumen;
    }

    private void PrepararFuente(
        AudioSource fuente,
        float objetivo)
    {
        if (fuente == null)
            return;

        if (objetivo > 0f && !fuente.isPlaying)
        {
            fuente.volume = 0f;
            fuente.Play();
        }
    }

    private void FinalizarFuente(
        AudioSource fuente,
        float objetivo)
    {
        if (fuente == null)
            return;

        fuente.volume = objetivo;

        if (objetivo <= 0f)
            fuente.Stop();
    }
}