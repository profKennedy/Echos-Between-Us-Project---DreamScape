using UnityEngine;
using System;

public class GatoPerseguidor : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform dani;

    [Header("Velocidad")]
    [SerializeField] private float velocidadInicial = 6f;
    [SerializeField] private float velocidadMaxima = 6.5f;
    [SerializeField] private float aceleracion = 0.5f;

    [Header("Captura")]
    [SerializeField] private float tiempoGracia = 1f;

    private Vector3 direccion;
    private float velocidadActual;
    private float tiempoTranscurrido;
    private bool persiguiendo;

    public event Action AlCapturarDani;

    public void Preparar(
        Transform puntoAparicion,
        Transform direccionPasillo)
    {
        persiguiendo = false;

        direccion = Vector3.ProjectOnPlane(
            direccionPasillo.forward,
            Vector3.up
        ).normalized;

        transform.SetPositionAndRotation(
            puntoAparicion.position,
            Quaternion.LookRotation(direccion, Vector3.up)
        );

        velocidadActual = velocidadInicial;
        tiempoTranscurrido = 0f;
    }

    public void IniciarPersecucion(
        Transform puntoAparicion,
        Transform direccionPasillo)
    {
        Preparar(puntoAparicion, direccionPasillo);

        persiguiendo = true;
    }

    public void DetenerPersecucion()
    {
        persiguiendo = false;
    }

    private void Update()
    {
        if (!persiguiendo)
            return;

        tiempoTranscurrido += Time.deltaTime;

        velocidadActual = Mathf.MoveTowards(
            velocidadActual,
            velocidadMaxima,
            aceleracion * Time.deltaTime
        );

        transform.position +=
            direccion * velocidadActual * Time.deltaTime;
    }

    public void IntentarCapturar(Collider other)
    {
        if (!persiguiendo)
            return;

        if (tiempoTranscurrido < tiempoGracia)
            return;

        if (dani == null)
            return;

        // Comprobar que el collider pertenece a Dani.
        if (other.transform != dani &&
            !other.transform.IsChildOf(dani))
            return;

        persiguiendo = false;

        Debug.Log("El gato alcanzo a Dani.");

        AlCapturarDani?.Invoke();
    }
}