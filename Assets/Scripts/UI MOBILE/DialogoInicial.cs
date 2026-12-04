using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogoInicial : MonoBehaviour
{
    [Header("Interfaz del dialogo")]
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TMP_Text textoDialogo;

    [Header("Fade In")]
    [SerializeField] private Image imagenFadeInicio;
    [SerializeField] private float duracionFade = 2f;

    [Header("Configuracion del dialogo inicial")]
    [SerializeField, TextArea]
    private string mensaje =
        "Donde estoy... ¿Mi escuela?";

    [SerializeField] private MovimientoPersonaje movimientoDany;
    [SerializeField] private float duracion = 4f;

    [Header("Voz de Dani")]
    [SerializeField] private AudioSource audioVoz;
    [SerializeField] private AudioClip vozDialogoInicial;

    [Header("Tutorial de controles")]
    [SerializeField] private TutorialControles tutorialControles;

    [Header("Espera antes del tutorial")]
    [SerializeField] private float esperaTutorial = 3f;

    private Coroutine rutinaDialogo;
    private bool secuenciaInicialActiva;

    private void Start()
    {
        StartCoroutine(SecuenciaInicial());
    }

    private IEnumerator SecuenciaInicial()
    {
        secuenciaInicialActiva = true;

        movimientoDany.Bloquear(true);
        panelDialogo.SetActive(false);

        // Comenzar con pantalla negra.
        Color color = imagenFadeInicio.color;
        color.a = 1f;
        imagenFadeInicio.color = color;

        imagenFadeInicio.gameObject.SetActive(true);

        // Fade In inicial.
        float tiempo = 0f;

        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;

            color.a = Mathf.Lerp(
                1f,
                0f,
                Mathf.Clamp01(tiempo / duracionFade)
            );

            imagenFadeInicio.color = color;

            yield return null;
        }

        color.a = 0f;
        imagenFadeInicio.color = color;
        imagenFadeInicio.gameObject.SetActive(false);

        // Mostrar dialogo inicial.
        textoDialogo.text = mensaje;
        panelDialogo.SetActive(true);

        // Reproducir la voz de Dani.
        ReproducirVoz(vozDialogoInicial);

        float tiempoDialogo = ObtenerDuracion(
            duracion,
            vozDialogoInicial
        );

        yield return new WaitForSeconds(tiempoDialogo);

        panelDialogo.SetActive(false);

        // Devolver el control a Dani.
        movimientoDany.Bloquear(false);
        secuenciaInicialActiva = false;

        yield return new WaitForSeconds(esperaTutorial);

        if (tutorialControles != null)
        {
            tutorialControles.MostrarTutorial();
        }
    }

    // Compatible con los dialogos anteriores.
    public void MostrarDialogo(
        string nuevoMensaje,
        float tiempo)
    {
        MostrarDialogo(nuevoMensaje, tiempo, null);
    }

    // Nuevo metodo que permite agregar una voz.
    public void MostrarDialogo(
        string nuevoMensaje,
        float tiempo,
        AudioClip voz)
    {
        if (secuenciaInicialActiva)
            return;

        if (rutinaDialogo != null)
            StopCoroutine(rutinaDialogo);

        rutinaDialogo = StartCoroutine(
            RutinaMostrarDialogo(
                nuevoMensaje,
                tiempo,
                voz
            )
        );
    }

    private IEnumerator RutinaMostrarDialogo(
        string nuevoMensaje,
        float tiempo,
        AudioClip voz)
    {
        textoDialogo.text = nuevoMensaje;
        panelDialogo.SetActive(true);

        ReproducirVoz(voz);

        yield return new WaitForSeconds(
            ObtenerDuracion(tiempo, voz)
        );

        panelDialogo.SetActive(false);
        rutinaDialogo = null;
    }

    private void ReproducirVoz(AudioClip voz)
    {
        if (audioVoz == null)
            return;

        audioVoz.Stop();

        if (voz != null)
        {
            audioVoz.clip = voz;
            audioVoz.Play();
        }
    }

    public float ObtenerDuracion(
        float tiempo,
        AudioClip voz)
    {
        if (voz != null)
            return Mathf.Max(tiempo, voz.length);

        return tiempo;
    }
}