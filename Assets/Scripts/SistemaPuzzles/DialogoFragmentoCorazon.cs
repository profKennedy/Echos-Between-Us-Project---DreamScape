using System.Collections;
using UnityEngine;

public class DialogoFragmentoCorazon : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private FragmentoCorazon fragmento;
    [SerializeField] private DialogoInicial sistemaDialogo;

    [Header("Primer dialogo")]
    [SerializeField]
    private string frase1 =
        "Ahora lo entiendo...";

    [SerializeField] private AudioClip voz1;
    [SerializeField] private float duracion1 = 2.5f;

    [Header("Segundo dialogo")]
    [SerializeField]
    private string frase2 =
        "Ya no quiero esconderme.";

    [SerializeField] private AudioClip voz2;
    [SerializeField] private float duracion2 = 3f;

    [Header("Configuracion")]
    [SerializeField] private float pausaEntreDialogos = 0.7f;

    private bool reproducido;

    private void OnEnable()
    {
        if (fragmento != null)
            fragmento.OnRecogido += ActivarDialogo;
    }

    private void OnDisable()
    {
        if (fragmento != null)
            fragmento.OnRecogido -= ActivarDialogo;
    }

    private void ActivarDialogo()
    {
        if (reproducido || sistemaDialogo == null)
            return;

        reproducido = true;

        StartCoroutine(SecuenciaDialogos());
    }

    private IEnumerator SecuenciaDialogos()
    {
        sistemaDialogo.MostrarDialogo(
            frase1,
            duracion1,
            voz1
        );

        yield return new WaitForSeconds(
            sistemaDialogo.ObtenerDuracion(
                duracion1,
                voz1
            )
        );

        yield return new WaitForSeconds(pausaEntreDialogos);

        sistemaDialogo.MostrarDialogo(
            frase2,
            duracion2,
            voz2
        );
    }
}