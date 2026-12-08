using UnityEngine;
using UnityEngine.UI;

public class BotonInteraccionMobile : MonoBehaviour
{
    [Header("Imagen del boton")]
    [SerializeField] private Image imagenBoton;

    [Header("Estados visuales")]
    [SerializeField] private Sprite imagenNormal;
    [SerializeField] private Sprite imagenResaltada;

    private void Awake()
    {
        if (imagenBoton == null)
            imagenBoton = GetComponent<Image>();
    }

    private void OnEnable()
    {
        ActualizarImagen();
    }

    private void LateUpdate()
    {
        ActualizarImagen();
    }

    private void ActualizarImagen()
    {
        if (imagenBoton == null)
            return;

        bool disponible =
            CartelInteraccion.HayInteraccionDisponible;

        Sprite imagen = disponible
            ? imagenResaltada
            : imagenNormal;

        if (imagen != null &&
            imagenBoton.sprite != imagen)
        {
            imagenBoton.sprite = imagen;
        }
    }
}