using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CartelInteraccion : MonoBehaviour
{
    [Header("Imagen del cartel")]
    [SerializeField] private Image imagenCartel;

    [Header("Sprites por plataforma")]
    [SerializeField] private Sprite imagenPC;
    [SerializeField] private Sprite imagenMobile;

    [Header("Aviso de llave")]
    [SerializeField] private Sprite imagenFaltaLlave;
    [SerializeField] private float duracionAviso = 2f;

    private Coroutine rutinaAviso;

    private static readonly HashSet<CartelInteraccion>
        cartelesActivos = new HashSet<CartelInteraccion>();

    public static bool HayInteraccionDisponible
    {
        get
        {
            return cartelesActivos.Count > 0;
        }
    }

    private void Awake()
    {
        if (imagenCartel == null)
            imagenCartel = GetComponent<Image>();

        if (imagenCartel == null)
            imagenCartel = GetComponentInChildren<Image>(true);
    }

    private void OnEnable()
    {
        cartelesActivos.Add(this);
        RestaurarImagen();
    }

    private void OnDisable()
    {
        cartelesActivos.Remove(this);

        if (rutinaAviso != null)
        {
            StopCoroutine(rutinaAviso);
            rutinaAviso = null;
        }
    }

    private void RestaurarImagen()
    {
        if (imagenCartel == null)
            return;

#if UNITY_ANDROID && !UNITY_EDITOR
        Sprite imagen = imagenMobile;
#else
        Sprite imagen = imagenPC;
#endif

        if (imagen != null)
            imagenCartel.sprite = imagen;
    }

    public void MostrarFaltaLlave()
    {
        if (!isActiveAndEnabled ||
            imagenCartel == null ||
            imagenFaltaLlave == null)
            return;

        if (rutinaAviso != null)
            StopCoroutine(rutinaAviso);

        rutinaAviso = StartCoroutine(AvisoLlave());
    }

    private IEnumerator AvisoLlave()
    {
        imagenCartel.sprite = imagenFaltaLlave;

        yield return new WaitForSeconds(duracionAviso);

        RestaurarImagen();

        rutinaAviso = null;
    }
}