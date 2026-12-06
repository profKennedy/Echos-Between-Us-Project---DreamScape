using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZonaPersecucionBoss : MonoBehaviour
{
    private enum TipoZona
    {
        Inicio,
        Final
    }

    [SerializeField]
    private PersecucionBossPasillo persecucion;

    [SerializeField]
    private TipoZona tipoZona;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (persecucion == null)
            return;

        if (other.GetComponentInParent<ControladorPersonaje>() == null)
            return;

        if (tipoZona == TipoZona.Inicio)
        {
            persecucion.IntentarIniciar();
        }
        else
        {
            persecucion.Terminar();
        }
    }
}