using System.Collections;
using UnityEngine;

public class DialogoEsferaGuia : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private EsferaGuia esferaGuia;
    [SerializeField] private DialogoInicial sistemaDialogo;

    [Header("Primer dialogo de Dani")]
    [SerializeField, TextArea]
    private string mensaje = "¿Hay alguien ahí?";

    [SerializeField] private float duracion = 2.5f;
    [SerializeField] private AudioClip vozPrimerDialogo;

    [Header("Segundo dialogo de Dani")]
    [SerializeField, TextArea]
    private string segundoMensaje =
        "¿Sabés cómo salir de acá?";

    [SerializeField] private float segundaDuracion = 3f;
    [SerializeField] private AudioClip vozSegundoDialogo;

    [Header("Configuracion")]
    [SerializeField] private float pausaEntreDialogos = 1f;

    private bool reproduciendo;

    private void OnEnable()
    {
        if (esferaGuia != null)
            esferaGuia.OnEsferaActivada += MostrarMensaje;
    }

    private void OnDisable()
    {
        if (esferaGuia != null)
            esferaGuia.OnEsferaActivada -= MostrarMensaje;
    }

    private void MostrarMensaje()
    {
        if (sistemaDialogo == null || reproduciendo)
            return;

        StartCoroutine(SecuenciaDialogos());
    }

    private IEnumerator SecuenciaDialogos()
    {
        reproduciendo = true;

        // Primer dialogo con voz.
        sistemaDialogo.MostrarDialogo(
            mensaje,
            duracion,
            vozPrimerDialogo
        );

        float tiempoPrimerDialogo =
            sistemaDialogo.ObtenerDuracion(
                duracion,
                vozPrimerDialogo
            );

        yield return new WaitForSeconds(
            tiempoPrimerDialogo + pausaEntreDialogos
        );

        // Segundo dialogo con voz.
        sistemaDialogo.MostrarDialogo(
            segundoMensaje,
            segundaDuracion,
            vozSegundoDialogo
        );

        float tiempoSegundoDialogo =
            sistemaDialogo.ObtenerDuracion(
                segundaDuracion,
                vozSegundoDialogo
            );

        yield return new WaitForSeconds(
            tiempoSegundoDialogo
        );

        reproduciendo = false;
    }
}