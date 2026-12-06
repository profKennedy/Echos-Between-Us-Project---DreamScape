using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class VisualizadorInicioPersecucion : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform puntoInicioBoss;
    [SerializeField] private Transform direccionPasillo;

    [Header("Distancia recomendada")]
    [SerializeField] private float distanciaMinima = 8f;

    private void OnDrawGizmos()
    {
        BoxCollider caja = GetComponent<BoxCollider>();

        // Dibujar el volumen del trigger.
        Matrix4x4 matrizOriginal = Gizmos.matrix;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
        Gizmos.DrawCube(caja.center, caja.size);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(caja.center, caja.size);

        Gizmos.matrix = matrizOriginal;

        if (puntoInicioBoss == null ||
            direccionPasillo == null)
            return;

        Vector3 centroTrigger =
            transform.TransformPoint(caja.center);

        Vector3 direccion = Vector3.ProjectOnPlane(
            direccionPasillo.forward,
            Vector3.up
        ).normalized;

        float distancia = Vector3.Dot(
            centroTrigger - puntoInicioBoss.position,
            direccion
        );

        Gizmos.color = distancia >= distanciaMinima
            ? Color.green
            : Color.red;

        Gizmos.DrawLine(
            puntoInicioBoss.position,
            centroTrigger
        );

#if UNITY_EDITOR
        Vector3 centroLinea = Vector3.Lerp(
            puntoInicioBoss.position,
            centroTrigger,
            0.5f
        );

        UnityEditor.Handles.Label(
            centroLinea + Vector3.up,
            "Separacion: " +
            distancia.ToString("F2") + " m"
        );
#endif
    }
}