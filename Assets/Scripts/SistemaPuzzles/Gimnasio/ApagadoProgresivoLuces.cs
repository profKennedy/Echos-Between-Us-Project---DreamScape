using System.Collections;
using UnityEngine;

public class ApagadoProgresivoLuces : MonoBehaviour
{
    [Header("Luces del gimnasio")]
    [SerializeField] private Light[] luces;

    [Header("Configuracion")]
    [SerializeField] private float tiempoEntreLuces = 0.25f;
    [SerializeField] private float duracionApagado = 0.3f;


    [Range(0f, 1f)]
    [SerializeField] private float intensidadResidual = 0.05f;

    [Header("Sonido")]
    [SerializeField] private AudioSource audioEfectos;
    [SerializeField] private AudioClip sonidoApagado;

    public IEnumerator ApagarLuces()
    {
        foreach (Light luz in luces)
        {
            if (luz == null)
                continue;

            if (audioEfectos != null &&
                sonidoApagado != null)
            {
                audioEfectos.PlayOneShot(sonidoApagado);
            }

            float intensidadInicial = luz.intensity;

            float intensidadFinal =
                intensidadInicial * intensidadResidual;

            float tiempo = 0f;

            while (tiempo < duracionApagado)
            {
                tiempo += Time.deltaTime;

                float progreso = Mathf.Clamp01(
                    tiempo / duracionApagado
                );

                luz.intensity = Mathf.Lerp(
                    intensidadInicial,
                    intensidadFinal,
                    progreso
                );

                yield return null;
            }

            luz.intensity = intensidadFinal;

            yield return new WaitForSeconds(
                tiempoEntreLuces
            );
        }
    }
}