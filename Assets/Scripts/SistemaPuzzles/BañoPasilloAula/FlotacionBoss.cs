using UnityEngine;

public class FlotacionBoss : MonoBehaviour
{
    [Header("Flotacion vertical")]
    [SerializeField] private float amplitudVertical = 0.2f;
    [SerializeField] private float frecuenciaVertical = 0.8f;

    [Header("Movimiento lateral")]
    [SerializeField] private float amplitudLateral = 0.1f;
    [SerializeField] private float frecuenciaLateral = 0.5f;

    [Header("Inclinacion")]
    [SerializeField] private float anguloBalanceo = 3f;
    [SerializeField] private float frecuenciaBalanceo = 0.6f;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;
    private float tiempo;

    private void Awake()
    {
        posicionOriginal = transform.localPosition;
        rotacionOriginal = transform.localRotation;

    }

    private void OnEnable()
    {
        tiempo = 0f;
    }

    private void Update()
    {
        tiempo += Time.deltaTime;

        float vertical = Mathf.Sin(
            tiempo * frecuenciaVertical * Mathf.PI * 2f
        ) * amplitudVertical;

        float lateral = Mathf.Sin(
            tiempo * frecuenciaLateral * Mathf.PI * 2f
        ) * amplitudLateral;

        float balanceo = Mathf.Sin(
            tiempo * frecuenciaBalanceo * Mathf.PI * 2f
        ) * anguloBalanceo;

        transform.localPosition =
            posicionOriginal +
            new Vector3(lateral, vertical, 0f);

        transform.localRotation =
            rotacionOriginal *
            Quaternion.Euler(0f, 0f, balanceo);
    }

    private void OnDisable()
    {
        transform.localPosition = posicionOriginal;
        transform.localRotation = rotacionOriginal;
    }
}