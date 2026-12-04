using System.Collections;
using UnityEngine;
using TMPro;
using Cinemachine;

public class EventoRecuerdoGimnasio : MonoBehaviour
{
    [Header("Recuerdo")]
    [SerializeField] private GameObject grupoSiluetas;
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TMP_Text textoDialogo;

    [TextArea(2, 4)]
    [SerializeField]
    private string frase =
        "Estamos completos. No queremos que estes con nosotros.";

    [Header("Voz de los ninos")]
    [SerializeField] private AudioSource audioRecuerdo;
    [SerializeField] private AudioClip vozNinos;

    [Header("Camaras Cinemachine")]
    [SerializeField] private CinemachineVirtualCameraBase camaraDani;
    [SerializeField] private CinemachineVirtualCameraBase camaraRecuerdo;
    [SerializeField] private CinemachineVirtualCameraBase camaraBoss;
    [SerializeField] private CinemachineVirtualCameraBase camaraLuces;

    [Header("Movimiento")]
    [SerializeField] private MovimientoPersonaje movimientoDani;

    [SerializeField] private GestorEntradas gestorEntradas;

    [Header("Inventario")]
    [SerializeField] private InterfazMochila interfazMochila;

    [Header("Dialogo final de Dani")]
    [SerializeField] private DialogoInicial sistemaDialogo;

    [SerializeField, TextArea]
    private string fraseDani = "Otra vez...";

    [SerializeField] private float duracionDialogoDani = 3f;
    [SerializeField] private AudioClip vozDaniRecuerdo;

    [Header("Presentacion del Boss")]
    [SerializeField] private GameObject gatoNegro;
    [SerializeField] private GameObject luzBoss;

    [SerializeField] private ApagadoProgresivoLuces sistemaLuces;

    [SerializeField] private float tiempoObservandoBoss = 2f;

    [Header("Reaccion de Dani al Boss")]
    [SerializeField, TextArea]
    private string fraseBoss = "¿Que... que es eso?";

    [SerializeField] private float duracionDialogoBoss = 3f;
    [SerializeField] private AudioClip vozDaniBoss;

    [Header("Musica")]
    [SerializeField] private GestorMusica gestorMusica;

    [Header("Duraciones")]
    [SerializeField] private float esperaInicial = 1f;
    [SerializeField] private float duracionRecuerdo = 6f;
    [SerializeField] private float esperaRegreso = 1f;

    [Header("Desbloqueo")]
    [SerializeField] private GameObject barreraNiebla;
    [SerializeField] private GameObject esferaGuiaEscape;

    [Header("Persecucion del gimnasio")]
    [SerializeField]
    private PersecucionNieblaGimnasio persecucionGimnasio;

    private bool recuerdoActivado = false;

    private int prioridadOriginalDani;
    private int prioridadOriginalRecuerdo;
    private int prioridadOriginalBoss;
    private int prioridadOriginalLuces;

    private void Start()
    {
        if (grupoSiluetas != null)
            grupoSiluetas.SetActive(false);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        if (camaraLuces != null)
            prioridadOriginalLuces = camaraLuces.Priority;

        if (gatoNegro != null)
            gatoNegro.SetActive(false);

        if (luzBoss != null)
            luzBoss.SetActive(false);

        if (esferaGuiaEscape != null)
            esferaGuiaEscape.SetActive(false);

        prioridadOriginalDani = camaraDani.Priority;
        prioridadOriginalRecuerdo = camaraRecuerdo.Priority;
        prioridadOriginalBoss = camaraBoss.Priority;
    }

    public void ActivarRecuerdo()
    {
        if (recuerdoActivado)
            return;

        recuerdoActivado = true;

        StartCoroutine(SecuenciaRecuerdo());
    }

    private IEnumerator SecuenciaRecuerdo()
    {
        // 1. Bloquear los controles de Dani.
        if (interfazMochila != null)
            interfazMochila.Bloquear(true);

        if (gestorEntradas != null)
            gestorEntradas.enabled = false;

        if (movimientoDani != null)
            movimientoDani.Bloquear(true);

        // 2. Disminuir la musica de exploracion.
        if (gestorMusica != null)
            gestorMusica.SilenciarMusica();

        yield return new WaitForSeconds(esperaInicial);

        // 3. Enfocar el recuerdo.
        camaraRecuerdo.Priority = 30;

        yield return new WaitForSeconds(1f);

        // 4. Mostrar a los ninos.
        if (grupoSiluetas != null)
            grupoSiluetas.SetActive(true);

        if (textoDialogo != null)
            textoDialogo.text = frase;

        if (panelDialogo != null)
            panelDialogo.SetActive(true);

        float tiempoRecuerdo = duracionRecuerdo;

        if (audioRecuerdo != null && vozNinos != null)
        {
            audioRecuerdo.PlayOneShot(vozNinos);

            tiempoRecuerdo = Mathf.Max(
                duracionRecuerdo,
                vozNinos.length
            );
        }

        yield return new WaitForSeconds(tiempoRecuerdo);

        // 5. Ocultar el recuerdo.
        if (grupoSiluetas != null)
            grupoSiluetas.SetActive(false);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);

        // 6. Regresar a Dani.
        camaraDani.Priority = 40;

        yield return new WaitForSeconds(esperaRegreso);

        camaraRecuerdo.Priority = prioridadOriginalRecuerdo;

        // 7. Dani dice "Otra vez...".
        yield return MostrarDialogoDani(
            fraseDani,
            duracionDialogoDani,
            vozDaniRecuerdo
        );

        yield return new WaitForSeconds(0.5f);

        // 8. Enfocar las luces del gimnasio.
        if (camaraLuces != null)
        {
            camaraLuces.Priority = 45;

            // Esperar la transicion de la camara.
            yield return new WaitForSeconds(1.5f);
        }

        // Apagar las luces progresivamente.
        if (sistemaLuces != null)
        {
            yield return StartCoroutine(
                sistemaLuces.ApagarLuces()
            );
        }

        // Mantener un instante de oscuridad.
        yield return new WaitForSeconds(0.7f);

        // 9. Comenzar la musica de suspenso.
        if (gestorMusica != null)
            gestorMusica.ReproducirSuspenso();

        // 10. Mostrar al gato.
        if (gatoNegro != null)
            gatoNegro.SetActive(true);

        if (luzBoss != null)
            luzBoss.SetActive(true);

        // 11. Enfocar al gato.
        camaraBoss.Priority = 50;

        // Restaurar la prioridad de la camara de luces.
        if (camaraLuces != null)
            camaraLuces.Priority = prioridadOriginalLuces;

        yield return new WaitForSeconds(
            tiempoObservandoBoss
        );

        // 12. Dani reacciona con miedo.
        yield return MostrarDialogoDani(
            fraseBoss,
            duracionDialogoBoss,
            vozDaniBoss
        );

        yield return new WaitForSeconds(0.5f);

        // 13. Desaparece el gato.
        if (gatoNegro != null)
            gatoNegro.SetActive(false);

        if (luzBoss != null)
            luzBoss.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        // 14. Desbloquear el vestuario.
        if (barreraNiebla != null)
            barreraNiebla.SetActive(false);

        // 15. Reaparece la esfera guia.
        if (esferaGuiaEscape != null)
            esferaGuiaEscape.SetActive(true);

        // 16. Regresar a la camara de Dani.
        camaraBoss.Priority = prioridadOriginalBoss;

        yield return new WaitForSeconds(esperaRegreso);

        camaraDani.Priority = prioridadOriginalDani;

        // 17. Devolver los controles.
        if (movimientoDani != null)
            movimientoDani.Bloquear(false);

        if (gestorEntradas != null)
            gestorEntradas.enabled = true;


        // Iniciar el escape del gimnasio.
        if (persecucionGimnasio != null)
        {
            persecucionGimnasio.IniciarPersecucion();
        }

        Debug.Log("Presentacion del boss finalizada.");
    }

    private IEnumerator MostrarDialogoDani(
        string mensaje,
        float duracion,
        AudioClip voz)
    {
        float tiempo = duracion;

        if (sistemaDialogo != null)
        {
            sistemaDialogo.MostrarDialogo(
                mensaje,
                duracion,
                voz
            );

            tiempo = sistemaDialogo.ObtenerDuracion(
                duracion,
                voz
            );
        }

        yield return new WaitForSeconds(tiempo);
    }
}