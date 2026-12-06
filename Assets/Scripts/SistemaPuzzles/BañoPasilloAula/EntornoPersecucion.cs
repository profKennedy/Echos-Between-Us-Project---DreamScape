using UnityEngine;

public class EntornoPersecucion : MonoBehaviour
{
    [Header("Elementos temporales")]
    [SerializeField] private GameObject murosNiebla;
    [SerializeField] private GameObject obstaculos;

    private void Awake()
    {
        DesactivarEntorno();
    }

    public void ActivarEntorno()
    {
        if (murosNiebla != null)
            murosNiebla.SetActive(true);

        if (obstaculos != null)
            obstaculos.SetActive(true);
    }

    public void DesactivarEntorno()
    {
        if (murosNiebla != null)
            murosNiebla.SetActive(false);

        if (obstaculos != null)
            obstaculos.SetActive(false);
    }
}