using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PersecucionNieblaGimnasio : MonoBehaviour
{
    [Header("Referencias de Dani")]
    [SerializeField] private Transform dani;
    [SerializeField] private Rigidbody rbDani;
    [SerializeField] private MovimientoPersonaje movimientoDani;
    [SerializeField] private GestorEntradas gestorEntradas;

    [Header("Niebla")]
    [SerializeField] private GameObject niebla;
    [SerializeField] private Transform puntoInicio;
    [SerializeField] private Transform puntoFinal;

    [Header("Configuracion")]
    [SerializeField] private float tiempoVentaja = 3f;
    [SerializeField] private float velocidadInicial = 2.5f;
    [SerializeField] private float velocidadMaxima = 4.5f;
    [SerializeField] private float aceleracion = 0.3f;

    [Header("Reinicio")]
    [SerializeField] private Transform checkpoint;
    [SerializeField] private float esperaReinicio = 1f;

    [Header("Salida")]
    [SerializeField] private GameObject esferaGuiaEscape;
    [SerializeField] private GestorMusica gestorMusica;

    [Header("Eventos")]
    [SerializeField] private UnityEvent alIniciar;
    [SerializeField] private UnityEvent alReiniciar;
    [SerializeField] private UnityEvent alEscapar;

    private bool persecucionActiva;
    private bool finalizada;
    private bool reiniciando;
    private float velocidadActual;

    private Coroutine rutinaPersecucion;

    private void Start()
    {
        niebla.SetActive(false);
    }

    public void IniciarPersecucion()
    {
        if (persecucionActiva || finalizada ||
            reiniciando || rutinaPersecucion != null)
            return;

        rutinaPersecucion = StartCoroutine(
            SecuenciaPersecucion()
        );
    }

    private IEnumerator SecuenciaPersecucion()
    {
        niebla.transform.position = puntoInicio.position;

        velocidadActual = velocidadInicial;

        if (esferaGuiaEscape != null)
            esferaGuiaEscape.SetActive(true);

        if (gestorMusica != null)
            gestorMusica.ReproducirSuspenso();

        alIniciar?.Invoke();

        yield return new WaitForSeconds(tiempoVentaja);

        niebla.SetActive(true);

        persecucionActiva = true;
        rutinaPersecucion = null;
    }

    private void Update()
    {
        if (!persecucionActiva || finalizada || reiniciando)
            return;

        velocidadActual = Mathf.MoveTowards(
            velocidadActual,
            velocidadMaxima,
            aceleracion * Time.deltaTime
        );

        niebla.transform.position = Vector3.MoveTowards(
            niebla.transform.position,
            puntoFinal.position,
            velocidadActual * Time.deltaTime
        );
    }

    public void DaniAlcanzada()
    {
        if (!persecucionActiva || reiniciando || finalizada)
            return;

        persecucionActiva = false;
        reiniciando = true;

        StartCoroutine(ReiniciarPersecucion());
    }

    private IEnumerator ReiniciarPersecucion()
    {
        if (gestorEntradas != null)
            gestorEntradas.enabled = false;

        if (movimientoDani != null)
            movimientoDani.Bloquear(true);

        niebla.SetActive(false);

        alReiniciar?.Invoke();

        yield return new WaitForSeconds(esperaReinicio);

        // Teletransportar a Dani al checkpoint.
        if (rbDani != null)
        {
            rbDani.velocity = Vector3.zero;
            rbDani.angularVelocity = Vector3.zero;

            rbDani.position = checkpoint.position;
            rbDani.rotation = checkpoint.rotation;
        }
        else
        {
            dani.SetPositionAndRotation(
                checkpoint.position,
                checkpoint.rotation
            );
        }

        Physics.SyncTransforms();

        niebla.transform.position = puntoInicio.position;

        if (movimientoDani != null)
            movimientoDani.Bloquear(false);

        if (gestorEntradas != null)
            gestorEntradas.enabled = true;

        reiniciando = false;

        IniciarPersecucion();
    }

    public void DaniEscapo()
    {
        if (finalizada || reiniciando)
            return;

        if (!persecucionActiva && rutinaPersecucion == null)
            return;

        finalizada = true;
        persecucionActiva = false;

        if (rutinaPersecucion != null)
        {
            StopCoroutine(rutinaPersecucion);
            rutinaPersecucion = null;
        }

        niebla.SetActive(false);

        if (esferaGuiaEscape != null)
            esferaGuiaEscape.SetActive(false);

        if (gestorMusica != null)
            gestorMusica.SilenciarMusica();

        alEscapar?.Invoke();

        Debug.Log("Dani logro escapar del gimnasio.");
    }
}