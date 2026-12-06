using UnityEngine;
using System.Collections;

public class CaidaProgresivaObjetos : MonoBehaviour
{
    [SerializeField]
    private ObjetoCaidaCinematica[] objetos;

    [SerializeField]
    private float tiempoEntreCaidas = 0.6f;

    private Coroutine rutina;

    public void IniciarCaidas()
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(SecuenciaCaidas());
    }

    private IEnumerator SecuenciaCaidas()
    {
        foreach (ObjetoCaidaCinematica objeto in objetos)
        {
            if (objeto != null)
                objeto.Caer();

            yield return new WaitForSeconds(
                tiempoEntreCaidas
            );
        }

        rutina = null;
    }

    public void ReiniciarObjetos()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        foreach (ObjetoCaidaCinematica objeto in objetos)
        {
            if (objeto != null)
                objeto.Reiniciar();
        }
    }
}