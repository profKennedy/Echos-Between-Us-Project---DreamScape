using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using Cinemachine;

public class PersecucionBossPasillo : MonoBehaviour
{
    private enum Estado
    {
        Inactiva,
        Presentacion,
        EnCurso,
        Fallida,
        EsperandoReintento,
        Completada
    }

    [Header("Presentacion cinematografica")]
    [SerializeField]
    private PresentacionBossPasillo presentacionBoss;

    private bool presentacionRealizada = false;

    [Header("Jugador")]
    [SerializeField] private ControladorPersonaje jugador;
    [SerializeField] private InterfazMochila interfazMochila;

    [Header("Recorrido")]
    [SerializeField] private Transform direccionPasillo;
    [SerializeField] private Transform checkpointBano;

    [Header("Aparicion del gato")]
    [SerializeField] private Transform puntoInicioBoss;

    [Header("Persecucion")]
    [SerializeField] private GatoPerseguidor gato;
    [SerializeField] private EntornoPersecucion entorno;
    [SerializeField] private CinemachineVirtualCameraBase camaraBoss;

    [Header("Perspectiva de persecucion")]

    [SerializeField]
    private CinemachineVirtualCameraBase camaraFrontal;

    public enum PerspectivaPersecucion
    {
        DesdeBoss,
        FrontalDani
    }

    [SerializeField]
    private PerspectivaPersecucion perspectiva =
        PerspectivaPersecucion.DesdeBoss;

    [Header("Audio")]
    [SerializeField] private GestorMusica gestorMusica;

    [Header("Progreso")]
    [SerializeField] private string idRecuerdoBano = "RecuerdoBano";

    [Header("Eventos")]
    [SerializeField] private UnityEvent alIniciar;
    [SerializeField] private UnityEvent alReiniciar;
    [SerializeField] private UnityEvent alEscapar;

    private NivelDeAutoestima autoestima;
    private Estado estado = Estado.Inactiva;

    private void Awake()

    {
        if (jugador != null)
        {
            autoestima =
                jugador.GetComponent<NivelDeAutoestima>();
        }

        if (jugador == null ||
            autoestima == null ||
            gato == null ||
            entorno == null ||
            camaraBoss == null ||
            direccionPasillo == null ||
            checkpointBano == null ||
            puntoInicioBoss == null)
        {
            Debug.LogError(
                "PersecucionBossPasillo: faltan referencias.",
                this
            );

            enabled = false;
            return;
        }

        gato.gameObject.SetActive(false);
        DesactivarCamarasPersecucion();
    }

    private void OnEnable()
    {
        if (autoestima == null || gato == null)
            return;

        gato.AlCapturarDani += AlSerCapturada;

        autoestima.OnConsumidaPorNiebla += AlSerDerrotada;
        autoestima.OnReaparecida += AlReaparecer;
    }

    private void OnDisable()
    {
        if (autoestima == null || gato == null)
            return;

        gato.AlCapturarDani -= AlSerCapturada;

        autoestima.OnConsumidaPorNiebla -= AlSerDerrotada;
        autoestima.OnReaparecida -= AlReaparecer;
    }

    public void IntentarIniciar()
    {
        if (!isActiveAndEnabled)
            return;

        if (estado != Estado.Inactiva &&
            estado != Estado.EsperandoReintento)
            return;

        if (GameProgressManager.Instancia == null ||
            !GameProgressManager.Instancia.EstaCompletado(
                idRecuerdoBano))
            return;

        if (!presentacionRealizada &&
            presentacionBoss != null)
        {
            estado = Estado.Presentacion;

            StartCoroutine(SecuenciaPresentacion());
        }
        else
        {
            IniciarPersecucion();
        }
    }

    private void IniciarPersecucion()
    {
        estado = Estado.EnCurso;

        autoestima.SetCheckpoint(checkpointBano);

        BloquearObjetos(true);

        jugador.movimiento.Bloquear(true);

        entorno.ActivarEntorno();

        // Posicionar al gato antes de hacerlo visible.
        gato.Preparar(
            puntoInicioBoss,
            direccionPasillo
        );

        gato.gameObject.SetActive(true);

        // Dani conserva su posicion actual.
        bool invertirLateral =
        perspectiva == PerspectivaPersecucion.FrontalDani
        && camaraFrontal != null;

            jugador.UsarModoPersecucionBoss(
                direccionPasillo,
                invertirLateral
            );

        ActivarCamaraPersecucion();

        if (gestorMusica != null)
            gestorMusica.ReproducirPersecucion();

        jugador.movimiento.Bloquear(false);

        // El gato comienza desde su punto independiente.
        gato.IniciarPersecucion(
            puntoInicioBoss,
            direccionPasillo
        );

        alIniciar?.Invoke();
    }

    private void AlSerCapturada()
    {
        if (estado != Estado.EnCurso)
            return;

        autoestima.Derrotar();
    }

    private void AlSerDerrotada()
    {
        if (estado != Estado.EnCurso)
            return;

        estado = Estado.Fallida;

        gato.DetenerPersecucion();

        autoestima.SetCheckpoint(checkpointBano);

        jugador.movimiento.Bloquear(true);
    }

    private void AlReaparecer(Transform checkpoint)
    {
        if (estado != Estado.Fallida)
            return;

        estado = Estado.EsperandoReintento;

        gato.DetenerPersecucion();

        DesactivarCamarasPersecucion();

        jugador.UsarCamaraFreeLook();

        gato.gameObject.SetActive(false);

        BloquearObjetos(true);

        jugador.movimiento.Bloquear(false);

        alReiniciar?.Invoke();
    }

    public void Terminar()
    {
        if (estado != Estado.EnCurso)
            return;

        estado = Estado.Completada;

        gato.DetenerPersecucion();

        jugador.movimiento.Bloquear(true);

        DesactivarCamarasPersecucion();

        jugador.UsarCamaraFreeLook();

        gato.gameObject.SetActive(false);

        entorno.DesactivarEntorno();

        BloquearObjetos(false);

        jugador.movimiento.Bloquear(false);

        if (gestorMusica != null)
        {
            gestorMusica.ReproducirExploracion();
        }

        alEscapar?.Invoke();

        Debug.Log("Dani escapo del gato.");
    }

    private void BloquearObjetos(bool bloquear)
    {
        if (interfazMochila != null)
        {
            interfazMochila.Bloquear(bloquear);
        }

        if (jugador.gestionLinterna != null)
        {
            jugador.gestionLinterna.UsoBloqueado =
                bloquear;

            if (bloquear &&
                jugador.gestionLinterna.linterna != null)
            {
                jugador.gestionLinterna.linterna.Apagar();
            }
        }
    }

    private void ActivarCamaraPersecucion()
    {
        DesactivarCamarasPersecucion();

        if (perspectiva == PerspectivaPersecucion.FrontalDani
            && camaraFrontal != null)
        {
            camaraFrontal.Priority = 50;
        }
        else
        {
            camaraBoss.Priority = 50;
        }
    }

    private void DesactivarCamarasPersecucion()
    {
        if (camaraBoss != null)
            camaraBoss.Priority = 0;

        if (camaraFrontal != null)
            camaraFrontal.Priority = 0;
    }

    private IEnumerator SecuenciaPresentacion()
    {
        BloquearObjetos(true);

        jugador.movimiento.Bloquear(true);

        yield return StartCoroutine(
            presentacionBoss.ReproducirPresentacion()
        );

        presentacionRealizada = true;

        IniciarPersecucion();

        presentacionBoss.FinalizarPresentacion();
    }
}