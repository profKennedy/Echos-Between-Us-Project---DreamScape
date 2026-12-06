using UnityEngine;

public class ModoPersecucionBoss : IModoMovimiento
{
    private readonly Vector3 _adelante;
    private readonly Vector3 _derecha;
    private readonly float _sensibilidadLateral;
    private readonly bool _invertirLateral;

    public ModoPersecucionBoss(
        Transform direccionPasillo,
        float sensibilidadLateral = 0.8f,
        bool invertirLateral = false)
    {
        _adelante = Vector3.ProjectOnPlane(
            direccionPasillo.forward,
            Vector3.up
        ).normalized;

        _derecha = Vector3.Cross(
            Vector3.up,
            _adelante
        ).normalized;

        _sensibilidadLateral = sensibilidadLateral;
        _invertirLateral = invertirLateral;
    }

    public Vector3 CalcularDireccion(Vector2 entradaDir)
    {
        float lateral = Mathf.Clamp(
            entradaDir.x, -1f, 1f
        );

        if (_invertirLateral)
            lateral *= -1f;

        return (
            _adelante +
            _derecha * lateral * _sensibilidadLateral
        ).normalized;
    }
}