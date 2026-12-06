using UnityEngine;
using System.Collections;
using Cinemachine;

public class PresentacionBossPasillo : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private MovimientoPersonaje movimientoDani;
    [SerializeField] private GestorEntradas gestorEntradas;

    [Header("Boss")]
    [SerializeField] private GatoPerseguidor gato;
    [SerializeField] private Transform puntoInicio;
    [SerializeField] private Transform puntoFin;
    [SerializeField] private Transform direccionPasillo;

    [Header("Camara")]
    [SerializeField]
    private CinemachineVirtualCameraBase camaraPresentacion;

    [Header("Dialogo")]
    [SerializeField] private DialogoInicial sistemaDialogo;

    [SerializeField]
    private string frase =
        "¡Es esa cosa del gimnasio!";

    [SerializeField] private AudioClip vozDani;
    [SerializeField] private float duracionDialogo = 3f;

    [Header("Musica")]
    [SerializeField] private GestorMusica gestorMusica;

    [Header("Caida de objetos")]
    [SerializeField] private GameObject objetosCaida;
    [SerializeField] private ObjetoCaidaCinematica primeraCaja;
    [SerializeField] private ObjetoCaidaCinematica segundaCaja;

    [Header("Tiempos")]
    [SerializeField] private float esperaInicial = 1f;
    [SerializeField] private float esperaCamara = 1.5f;
    [SerializeField] private float duracionAcercamiento = 2.5f;

    public IEnumerator ReproducirPresentacion()
    {
        // 1. Bloquear controles.
        gestorEntradas.enabled = false;
        movimientoDani.Bloquear(true);

        // 2. Silenciar la musica de exploracion.
        gestorMusica.SilenciarMusica();

        yield return new WaitForSeconds(esperaInicial);

        // 3. Activar camara de presentacion.
        camaraPresentacion.Priority = 60;

        yield return new WaitForSeconds(esperaCamara);

        // 4. Mostrar al boss y activar las cajas.
        if (objetosCaida != null)
            objetosCaida.SetActive(true);

        gato.Preparar(puntoInicio, direccionPasillo);
        gato.gameObject.SetActive(true);

        if (primeraCaja != null)
            primeraCaja.Caer();

        yield return new WaitForSeconds(0.8f);

        // 5. Reproducir dialogo de Dani.
        sistemaDialogo.MostrarDialogo(
            frase,
            duracionDialogo,
            vozDani
        );

        yield return new WaitForSeconds(
            sistemaDialogo.ObtenerDuracion(
                duracionDialogo,
                vozDani
            )
        );

        // 6. Comenzar musica de suspenso.
        gestorMusica.ReproducirSuspenso();

        if (segundaCaja != null)
            segundaCaja.Caer();

        // 7. Acercamiento del boss.
        Vector3 origen = gato.transform.position;
        Vector3 destino = puntoFin.position;

        float tiempo = 0f;

        while (tiempo < duracionAcercamiento)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracionAcercamiento
            );

            progreso = Mathf.SmoothStep(
                0f, 1f, progreso
            );

            gato.transform.position = Vector3.Lerp(
                origen,
                destino,
                progreso
            );

            yield return null;
        }

        gato.transform.position = destino;
    }

    public void FinalizarPresentacion()
    {
        camaraPresentacion.Priority = 0;
        gestorEntradas.enabled = true;
    }
}