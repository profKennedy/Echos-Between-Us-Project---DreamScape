using UnityEngine;

public class ActivarBarreraPorEntrada : MonoBehaviour
{
    [Header("Barrera de niebla")]
    [SerializeField] private GameObject barreraNiebla;

    [Header("Progreso necesario para desbloquear")]
    [SerializeField] private string idPuzzleDesbloqueo;

    private bool activado = false;

    private void OnTriggerEnter(Collider other)
    {
        // Verificar que sea Dani.
        if (other.GetComponentInParent<MovimientoPersonaje>() == null)
            return;

        // Evitar que se active varias veces.
        if (activado)
            return;

        // No cerrar el camino si ya se completó el desafío.
        if (GameProgressManager.Instancia != null &&
            GameProgressManager.Instancia.EstaCompletado(
                idPuzzleDesbloqueo))
        {
            return;
        }

        if (barreraNiebla == null)
            return;

        // Activar la barrera.
        barreraNiebla.SetActive(true);

        activado = true;

        Debug.Log("Barrera activada: " + barreraNiebla.name);
    }
}