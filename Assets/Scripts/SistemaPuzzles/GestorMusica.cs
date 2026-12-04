using System.Collections;
using UnityEngine;

public class GestorMusica : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicaExploracion;
    [SerializeField] private AudioSource musicaSuspenso;

    [Header("Volumenes")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenExploracion = 0.35f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenSuspenso = 0.55f;

    [Header("Transiciones")]
    [SerializeField] private float duracionTransicion = 2f;

    private Coroutine rutinaTransicion;

    private void Start()
    {
        musicaExploracion.volume = volumenExploracion;
        musicaSuspenso.volume = 0f;

        if (!musicaExploracion.isPlaying)
            musicaExploracion.Play();

        musicaSuspenso.Stop();
    }

    public void ReproducirSuspenso()
    {
        CambiarMusica(0f, volumenSuspenso);
    }

    public void ReproducirExploracion()
    {
        CambiarMusica(volumenExploracion, 0f);
    }

    public void SilenciarMusica()
    {
        CambiarMusica(0f, 0f);
    }

    public void ReanudarExploracionConEspera() {
        StartCoroutine(EsperarParaReanudar());
    }

    private IEnumerator EsperarParaReanudar()
    {
        yield return new WaitForSeconds(5f);
        ReproducirExploracion();
    }    

    private void CambiarMusica(
        float objetivoExploracion,
        float objetivoSuspenso)
    {
        if (rutinaTransicion != null)
            StopCoroutine(rutinaTransicion);

        rutinaTransicion = StartCoroutine(
            Transicion(
                objetivoExploracion,
                objetivoSuspenso
            )
        );
    }

    private IEnumerator Transicion(
        float objetivoExploracion,
        float objetivoSuspenso)
    {
        if (objetivoExploracion > 0f &&
            !musicaExploracion.isPlaying)
        {
            musicaExploracion.Play();
        }

        if (objetivoSuspenso > 0f &&
            !musicaSuspenso.isPlaying)
        {
            musicaSuspenso.Play();
        }

        float inicioExploracion =
            musicaExploracion.volume;

        float inicioSuspenso =
            musicaSuspenso.volume;

        float tiempo = 0f;

        while (tiempo < duracionTransicion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracionTransicion
            );

            musicaExploracion.volume = Mathf.Lerp(
                inicioExploracion,
                objetivoExploracion,
                progreso
            );

            musicaSuspenso.volume = Mathf.Lerp(
                inicioSuspenso,
                objetivoSuspenso,
                progreso
            );

            yield return null;
        }

        musicaExploracion.volume = objetivoExploracion;
        musicaSuspenso.volume = objetivoSuspenso;

        if (objetivoExploracion == 0f)
            musicaExploracion.Stop();

        if (objetivoSuspenso == 0f)
            musicaSuspenso.Stop();

        rutinaTransicion = null;
    }
}