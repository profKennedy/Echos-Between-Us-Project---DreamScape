using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjetoCaidaCinematica : MonoBehaviour
{
    [Header("Impulso")]
    [SerializeField]
    private Vector3 impulso =
        new Vector3(1f, 0f, 0f);

    [SerializeField]
    private Vector3 giro =
        new Vector3(0f, 0f, 2f);

    [Header("Sonido opcional")]
    [SerializeField] private AudioSource audioEfecto;
    [SerializeField] private AudioClip sonidoCaida;

    private Rigidbody rb;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;

    private bool activado;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;

        rb.isKinematic = true;
    }

    public void Caer()
    {
        if (activado)
            return;

        activado = true;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.AddForce(
            transform.TransformDirection(impulso),
            ForceMode.Impulse
        );

        rb.AddTorque(
            transform.TransformDirection(giro),
            ForceMode.Impulse
        );

        if (audioEfecto != null && sonidoCaida != null)
        {
            audioEfecto.PlayOneShot(sonidoCaida);
        }
    }


    public void Reiniciar()
    {
        rb.isKinematic = false;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;

        rb.position = posicionOriginal;
        rb.rotation = rotacionOriginal;

        activado = false;
    }
}