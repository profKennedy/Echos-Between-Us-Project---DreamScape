using UnityEngine;

public class EsferaParpadeante : MonoBehaviour
{
    [SerializeField] private Light luzEsfera;

    [SerializeField] private float intensidadMinima = 0.5f;
    [SerializeField] private float intensidadMaxima = 4f;
    [SerializeField] private float frecuencia = 2f;

    [Header("Flotacion")]
    [SerializeField] private float amplitud = 0.15f;
    [SerializeField] private float velocidadFlotacion = 2f;

    private Vector3 posicionInicial;


    private void OnEnable()
    {
        posicionInicial = transform.position;
    }

    private void Update()
    {
        float pulso =
            (Mathf.Sin(Time.time * frecuencia *
            Mathf.PI * 2f) + 1f) / 2f;

        if (luzEsfera != null)
        {
            luzEsfera.intensity = Mathf.Lerp(
                intensidadMinima,
                intensidadMaxima,
                pulso
            );
        }

        transform.position = posicionInicial +
            Vector3.up *
            Mathf.Sin(Time.time * velocidadFlotacion) *
            amplitud;
    }
}