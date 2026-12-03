using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZonaNiebla : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private Transform jugador;

    [Header("Configuracion de niebla")]
    [SerializeField] private float densidadInterior = 0.08f;
    [SerializeField] private float duracionTransicion = 2f;

    private BoxCollider zona;
    private float densidadOriginal;
    private float progreso;
    private bool configurado;

    private void Start()
    {
        zona = GetComponent<BoxCollider>();

        // Guardamos la niebla original del escenario.
        densidadOriginal = RenderSettings.fogDensity;

        configurado = true;
    }

    private void Update()
    {
        if (jugador == null)
            return;

        // Convertimos la posicion de Dani
        // al espacio local del Box Collider.
        Vector3 posicionLocal =
            transform.InverseTransformPoint(jugador.position);

        Bounds limites = new Bounds(
            zona.center,
            zona.size
        );

        bool dentroDelAula =
            limites.Contains(posicionLocal);

        float objetivo = dentroDelAula ? 1f : 0f;

        progreso = Mathf.MoveTowards(
            progreso,
            objetivo,
            Time.deltaTime /
            Mathf.Max(0.01f, duracionTransicion)
        );

        float suavizado = Mathf.SmoothStep(
            0f, 1f, progreso
        );

        RenderSettings.fogDensity = Mathf.Lerp(
            densidadOriginal,
            densidadInterior,
            suavizado
        );
    }

    private void OnDisable()
    {
        if (configurado)
        {
            RenderSettings.fogDensity =
                densidadOriginal;
        }
    }
}