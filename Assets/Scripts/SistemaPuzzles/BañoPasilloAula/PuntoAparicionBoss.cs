using UnityEngine;

public class PuntoAparicionBoss : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform gato;
    [SerializeField] private Transform direccionPasillo;

    [Header("Visualizacion")]
    [SerializeField] private float radioVisual = 1f;
    [SerializeField] private float longitudFlecha = 3f;

    [ContextMenu("Posicionar gato aqui")]
    public void PosicionarGato()
    {
        if (gato == null || direccionPasillo == null)
        {
            Debug.LogWarning("Faltan referencias.");
            return;
        }

        Vector3 direccion = Vector3.ProjectOnPlane(
            direccionPasillo.forward,
            Vector3.up
        ).normalized;

        gato.SetPositionAndRotation(
            transform.position,
            Quaternion.LookRotation(direccion)
        );
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            transform.position,
            radioVisual
        );

        if (direccionPasillo != null)
        {
            Vector3 direccion =
                direccionPasillo.forward;

            Gizmos.DrawRay(
                transform.position,
                direccion * longitudFlecha
            );
        }
    }
}