using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DetectorCapturaBoss : MonoBehaviour
{
    [SerializeField] private GatoPerseguidor gato;

    private void Reset()
    {
        gato = GetComponentInParent<GatoPerseguidor>();

        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gato != null)
        {
            gato.IntentarCapturar(other);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (gato != null)
        {
            gato.IntentarCapturar(other);
        }
    }
}