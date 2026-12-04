using System.Collections;
using UnityEngine;
using TMPro;

public class DialogoPorZona : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TMP_Text textoDialogo;

    [Header("Dialogo individual")]
    [TextArea(2, 4)]
    [SerializeField] private string mensaje;

    [SerializeField] private float duracion = 3f;

    [Header("Dialogos consecutivos")]
    [SerializeField] private bool usarSecuencia = false;

    [System.Serializable]
    public class LineaDialogo
    {
        [TextArea(2, 4)]
        public string mensaje;
        public float duracion = 3f;
    }

    [SerializeField] private LineaDialogo[] dialogos;
    [SerializeField] private float pausaEntreDialogos = 1f;

    [Header("Configuracion")]
    [SerializeField] private bool reproducirUnaVez = true;

    private bool reproducido = false;
    private bool reproduciendo = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<MovimientoPersonaje>() == null)
            return;

        if (reproducido && reproducirUnaVez)
            return;

        if (reproduciendo)
            return;

        if (panelDialogo == null || textoDialogo == null)
            return;

        if (panelDialogo.activeSelf)
            return;

        StartCoroutine(MostrarDialogo());
    }

    private IEnumerator MostrarDialogo()
    {
        reproduciendo = true;
        reproducido = true;

        if (usarSecuencia && dialogos != null &&
            dialogos.Length > 0)
        {
            for (int i = 0; i < dialogos.Length; i++)
            {
                textoDialogo.text = dialogos[i].mensaje;
                panelDialogo.SetActive(true);

                yield return new WaitForSeconds(
                    dialogos[i].duracion
                );

                panelDialogo.SetActive(false);

                if (i < dialogos.Length - 1)
                {
                    yield return new WaitForSeconds(
                        pausaEntreDialogos
                    );
                }
            }
        }
        else
        {
            textoDialogo.text = mensaje;
            panelDialogo.SetActive(true);

            yield return new WaitForSeconds(duracion);

            panelDialogo.SetActive(false);
        }

        reproduciendo = false;
    }
}