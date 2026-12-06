using UnityEngine;
using System;

public class MovimientoPersonaje : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidadBase = 5f;
    public float velocidadActual = 5f;
    public float velocidadRotacion = 10f;
    public float fuerzaSaltoBase = 6f;
    public float fuerzaSaltoActual = 6f;
    public bool enSigilo;
    public LayerMask layerSuelo;
    public event Action OnSaltoRealizado;

    public IModoMovimiento modoActual;

    private const float MultiplicadorSigilo = 0.5f;

    private Vector2 _inputMovimiento;
    private bool _bloqueado = false;
    private float _factorEncogimiento = 1f;
    private CapsuleCollider _capsule;

    [Header("Movimiento al encogerse")]
    [SerializeField] private EfectoEncogimiento efectoEncogimiento;

    [SerializeField, Range(0.1f, 1f)]
    private float multiplicadorVelocidadMinima = 0.35f;

    [SerializeField, Range(0.1f, 1f)]
    private float multiplicadorSaltoMinimo = 0.45f;

    [Header("Suavizado de movimiento al encogerse")]
    [SerializeField] private float aceleracionEncogida = 8f;
    [SerializeField] private float desaceleracionEncogida = 12f;

    [Range(0f, 1f)]
    [SerializeField] private float controlEnAire = 0.6f;

    [Header("Gravedad al encogerse")]
    [SerializeField, Range(0.2f, 1f)]
    private float multiplicadorGravedadMinima = 0.55f;

    [Header("Control de pendientes")]
    [SerializeField] private float anguloMaximoPendiente = 45f;

    [SerializeField] private float distanciaDeteccionPendiente = 0.2f;

    private float gravedadOriginal;

    [Header("Seguridad del salto")]
    [SerializeField] private float intervaloEntreSaltos = 0.2f;

    private float ultimoSalto = -999f;

    private void Awake()
    {

        _capsule = GetComponent<CapsuleCollider>();

        if (efectoEncogimiento == null)
            efectoEncogimiento = GetComponent<EfectoEncogimiento>();

        velocidadActual = velocidadBase;
        fuerzaSaltoActual = fuerzaSaltoBase;
        gravedadOriginal = Physics.gravity.y;
    }

    private void Update()
    {
        if (efectoEncogimiento == null)
            return;

        float factorActual = efectoEncogimiento.ObtenerFactorActual();

        float progreso = Mathf.InverseLerp(
            efectoEncogimiento.factorMinimo,
            1f,
            factorActual
        );

        float factorVelocidad = Mathf.Lerp(
            multiplicadorVelocidadMinima,
            1f,
            progreso
        );

        float factorSalto = Mathf.Lerp(
            multiplicadorSaltoMinimo,
            1f,
            progreso
        );

        AplicarModificadoresEncogimiento(factorVelocidad);

        fuerzaSaltoActual = fuerzaSaltoBase * factorSalto;

    }

    public void Mover(Vector2 dir)
    {
        _inputMovimiento = dir;
    }

    private void FixedUpdate()
    {
        if (efectoEncogimiento != null && rb.useGravity)
        {
            float factorActual = efectoEncogimiento.ObtenerFactorActual();

            float progreso = Mathf.InverseLerp(
                efectoEncogimiento.factorMinimo,
                1f,
                factorActual
            );

            float factorGravedad = Mathf.Lerp(
                multiplicadorGravedadMinima,
                1f,
                progreso
            );

            // Compensamos parte de la gravedad normal.
            float compensacion = gravedadOriginal * (factorGravedad - 1f);

            rb.AddForce(
                Vector3.up * compensacion,
                ForceMode.Acceleration
            );
        }

        if (_bloqueado)
        {
            MantenerQuieta();
            return;
        }

        // El MODO decide la dirección (3D relativa a cámara, 2D lateral, etc.).
        // MovimientoPersonaje no necesita saber cuál es: eso es el patrón Strategy.
        Vector3 direccion = Vector3.zero;

        bool avanceAutomatico =
            modoActual is ModoPersecucionBoss;

        if (modoActual != null &&
            (avanceAutomatico ||
            _inputMovimiento.sqrMagnitude > 0.01f))
        {
            direccion = modoActual.CalcularDireccion(
                _inputMovimiento
            );

            direccion.y = 0f;
        }


        bool hayMovimiento = direccion.sqrMagnitude > 0.0001f;

        if (hayMovimiento)
            direccion.Normalize();

        // Velocidad horizontal actual.
        Vector3 velocidadHorizontal = new Vector3(
            rb.velocity.x,
            0f,
            rb.velocity.z
        );

        // Velocidad horizontal deseada.
        Vector3 velocidadObjetivo = hayMovimiento
            ? direccion * velocidadActual
            : Vector3.zero;

        // Comprobamos si Dani está encogida.
        bool estaEncogida = efectoEncogimiento != null &&
                            efectoEncogimiento.EstaEncogida();

        if (estaEncogida)
        {
            // Aceleramos o frenamos progresivamente.
            float aceleracion = hayMovimiento
                ? aceleracionEncogida
                : desaceleracionEncogida;

            // En el aire puede corregir su trayectoria,
            // pero con menor aceleración.
            if (!EstaEnSuelo())
            {
                aceleracion *= controlEnAire;
            }

            velocidadHorizontal = Vector3.MoveTowards(
                velocidadHorizontal,
                velocidadObjetivo,
                aceleracion * Time.fixedDeltaTime
            );
        }
        else
        {
            // Dani normal conserva el movimiento original.
            velocidadHorizontal = velocidadObjetivo;
        }

        // Aplicamos el movimiento sin alterar la velocidad vertical.
        rb.velocity = new Vector3(
            velocidadHorizontal.x,
            rb.velocity.y,
            velocidadHorizontal.z
        );

        // Giramos solamente cuando hay dirección.
        if (hayMovimiento)
        {
            Quaternion rotacionDeseada =
                Quaternion.LookRotation(direccion);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    rotacionDeseada,
                    Time.fixedDeltaTime * velocidadRotacion
                )
            );
        }

        if (!hayMovimiento && DetectarPendiente(out RaycastHit pendiente))
            CompensarPendiente(pendiente);
    }

    // Evita que la gravedad la deslice por la pendiente.
    private void CompensarPendiente(RaycastHit pendiente)
    {
        float factorGravedad = 1f;

        if (efectoEncogimiento != null)
        {
            float progreso = Mathf.InverseLerp(
                efectoEncogimiento.factorMinimo,
                1f,
                efectoEncogimiento.ObtenerFactorActual()
            );

            factorGravedad = Mathf.Lerp(
                multiplicadorGravedadMinima,
                1f,
                progreso
            );
        }

        Vector3 gravedad = Physics.gravity * factorGravedad;

        Vector3 gravedadParalela = Vector3.ProjectOnPlane(
            gravedad,
            pendiente.normal
        );

        rb.AddForce(
            -gravedadParalela,
            ForceMode.Acceleration
        );
    }

    // Mientras Dani está bloqueada (cinemáticas, mensajes, planos de cámara) tiene que quedar PLANTADA.
    // Antes el FixedUpdate salía sin hacer nada y en un piso inclinado se deslizaba (con la animación de caminar).
    private void MantenerQuieta()
    {
        if (rb.isKinematic) return; // durante el respawn el Rigidbody es kinemático

        rb.velocity = new Vector3(0f, rb.velocity.y, 0f);

        if (DetectarPendiente(out RaycastHit pendiente))
            CompensarPendiente(pendiente);
    }

    public void Bloquear(bool valor)
    {
        _bloqueado = valor;

        if (valor)
        {
            // Sin esto, la última dirección recibida quedaría guardada y Dani caminaría sola al desbloquearse
            _inputMovimiento = Vector2.zero;

            // Si bloqueamos, frenamos: si no, el Rigidbody sigue deslizando con la última velocidad
            if (!rb.isKinematic) rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
        }
    }


    public void Saltar()
    {
        if (_bloqueado)
            return;

        // Evitar pulsaciones demasiado seguidas.
        if (Time.time - ultimoSalto < intervaloEntreSaltos)
            return;

        // No permitir otro salto mientras asciende.
        if (rb.velocity.y > 0.1f)
            return;

        if (!EstaEnSuelo())
            return;

        ultimoSalto = Time.time;

        rb.AddForce(
            Vector3.up * fuerzaSaltoActual,
            ForceMode.Impulse
        );

        OnSaltoRealizado?.Invoke();
    }


    public void ActivarSigilo(bool activo)
    {
        enSigilo = activo;
        ActualizarVelocidad();
    }

    public void AplicarModificadoresEncogimiento(float factor)
    {
        _factorEncogimiento = factor;
        ActualizarVelocidad();
    }

    // UN solo lugar calcula la velocidad.
    // Regla: el sigilo es el TOPE. Si el encogimiento ya la dejó más lenta que el sigilo, se queda esa.
    private void ActualizarVelocidad()
    {
        float factor = enSigilo
            ? Mathf.Min(_factorEncogimiento, MultiplicadorSigilo)
            : _factorEncogimiento;

        velocidadActual = velocidadBase * factor;
    }


    public bool EstaEnSuelo()
    {
        if (_capsule == null || !_capsule.enabled)
            return false;

        Bounds bounds = _capsule.bounds;

        // Radio adaptado al tamaño actual del collider.
        float radio = Mathf.Min(
            bounds.extents.x,
            bounds.extents.z
        ) * 0.85f;

        if (radio <= 0f)
            return false;

        Vector3 origen = bounds.center;

        // El SphereCast llega ligeramente debajo de los pies.
        float distancia = bounds.extents.y - radio + 0.12f;

        if (Physics.SphereCast(
            origen,
            radio,
            Vector3.down,
            out RaycastHit hit,
            distancia,
            layerSuelo,
            QueryTriggerInteraction.Ignore))
        {
            // No considerar paredes como suelo.
            float angulo = Vector3.Angle(
                hit.normal,
                Vector3.up
            );

            return angulo <= anguloMaximoPendiente;
        }

        return false;
    }



    private bool DetectarPendiente(out RaycastHit hit)
    {
        Vector3 origen = _capsule.bounds.center;

        float distancia = _capsule.bounds.extents.y
                          + distanciaDeteccionPendiente;

        if (Physics.Raycast(
            origen,
            Vector3.down,
            out hit,
            distancia,
            layerSuelo,
            QueryTriggerInteraction.Ignore))
        {
            float angulo = Vector3.Angle(
                hit.normal,
                Vector3.up
            );

            return angulo > 1f &&
                   angulo <= anguloMaximoPendiente;
        }

        return false;
    }

}