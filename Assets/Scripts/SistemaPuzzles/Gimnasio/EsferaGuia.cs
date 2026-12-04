using UnityEngine;
using UnityEngine.Events;
using System;

public class EsferaGuia : MonoBehaviour
{
    [Header("Movimiento de flotacion")]
    [SerializeField] private float amplitud = 0.2f;
    [SerializeField] private float velocidadFlotacion = 2f;

    [Header("Deteccion de Dani")]
    [SerializeField] private Transform jugador;
    [SerializeField] private float distanciaActivacion = 2.5f;

    [Header("Movimiento hacia el gimnasio")]
    [SerializeField] private Transform puntoDestino;
    [SerializeField] private float velocidadMovimiento = 2f;

    [Header("Desaparicion")]
    [SerializeField] private float distanciaDesaparicion = 0.15f;

    [Header("Evento al llegar al destino")]
    [SerializeField] private UnityEvent alLlegarDestino;

    public event Action OnEsferaActivada;

    private Vector3 posicionBase;
    private bool guiando = false;
    private bool terminado = false;

    private void Start()
    {
        posicionBase = transform.position;
    }

    private void Update()
    {
        if (terminado)
            return;

        // Detectar si Dani se acerca.
        if (!guiando && jugador != null && puntoDestino != null)
        {
            float distanciaJugador = Vector3.Distance(
                jugador.position,
                transform.position
            );

            if (distanciaJugador <= distanciaActivacion)
            {
                guiando = true;

                OnEsferaActivada?.Invoke();

                Debug.Log("La esfera comienza a guiar a Dani.");
            }
        }

        // Moverse hacia el gimnasio.
        if (guiando && puntoDestino != null)
        {
            posicionBase = Vector3.MoveTowards(
                posicionBase,
                puntoDestino.position,
                velocidadMovimiento * Time.deltaTime
            );

            // Llegada al destino.
            if (Vector3.Distance(
                posicionBase,
                puntoDestino.position) <= distanciaDesaparicion)
            {
                terminado = true;

                // Activar la Polaroid u otros eventos.
                alLlegarDestino?.Invoke();

                gameObject.SetActive(false);
                return;
            }
        }

        // Mantener la flotacion.
        float desplazamientoVertical =
            Mathf.Sin(Time.time * velocidadFlotacion) * amplitud;

        transform.position = posicionBase +
            Vector3.up * desplazamientoVertical;
    }
}