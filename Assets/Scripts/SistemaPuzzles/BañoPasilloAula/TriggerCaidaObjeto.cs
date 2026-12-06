using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TriggerCaidaObjeto : MonoBehaviour
{
    [SerializeField]
    private ObjetoCaidaCinematica objeto;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<MovimientoPersonaje>() == null)
            return;

        if (objeto != null)
            objeto.Caer();
    }
}