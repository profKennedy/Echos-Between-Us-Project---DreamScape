using UnityEngine;

public class ObjetoFlotante : MonoBehaviour
{
    [Header("Rotacion")]
    [SerializeField]
    private Vector3 velocidadRotacion =
        new Vector3(0f, 15f, 0f);

    [Header("Flotacion")]
    [SerializeField] private bool movimientoVertical = false;
    [SerializeField] private float amplitud = 0.15f;
    [SerializeField] private float frecuencia = 0.5f;

    private Vector3 posicionInicial;
    private float desfase;

    private void Start()
    {
        posicionInicial = transform.localPosition;
        desfase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        transform.Rotate(
            velocidadRotacion * Time.deltaTime,
            Space.Self
        );

        if (movimientoVertical)
        {
            float desplazamiento = Mathf.Sin(
                Time.time * frecuencia * Mathf.PI * 2f
                + desfase
            ) * amplitud;

            transform.localPosition =
                posicionInicial + Vector3.up * desplazamiento;
        }
    }
}
