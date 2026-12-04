using UnityEngine;

public class ActivadorDialogo : MonoBehaviour
{
    [Header("Sistema de dialogo")]
    [SerializeField] private DialogoInicial sistemaDialogo;

    [Header("Configuracion")]
    [SerializeField, TextArea]
    private string mensaje;

    [SerializeField] private float duracion = 3f;
    [SerializeField] private AudioClip voz;

    [SerializeField] private bool reproducirUnaVez = true;

    private bool reproducido;

    public void ReproducirDialogo()
    {
        if (sistemaDialogo == null)
            return;

        if (reproducirUnaVez && reproducido)
            return;

        reproducido = true;

        sistemaDialogo.MostrarDialogo(
            mensaje,
            duracion,
            voz
        );
    }
}