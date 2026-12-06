using UnityEngine;

public class AnclajeCamaraPersecucion : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform dani;
    [SerializeField] private Transform direccionPasillo;

    private void LateUpdate()
    {
        if (dani == null || direccionPasillo == null)
            return;

        Vector3 direccion = Vector3.ProjectOnPlane(
            direccionPasillo.forward,
            Vector3.up
        ).normalized;

        transform.position = dani.position;

        if (direccion.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(
                direccion,
                Vector3.up
            );
        }
    }
}