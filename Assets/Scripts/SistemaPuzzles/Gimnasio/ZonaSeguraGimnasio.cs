using UnityEngine;

public class ZonaSeguraGimnasio : MonoBehaviour
{
    [SerializeField]
    private PersecucionNieblaGimnasio persecucion;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<MovimientoPersonaje>() == null)
            return;

        if (persecucion != null)
            persecucion.DaniEscapo();
    }
}