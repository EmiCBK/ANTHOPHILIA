using UnityEngine;

[RequireComponent(typeof(CapsuleCollider2D))]
public sealed class EntradaCueva : MonoBehaviour
{
    [SerializeField] private Transform abertura;
    public Transform Abertura => abertura;
    TramoCueva tramo;
    CapsuleCollider2D zona;
    public void Preparar(TramoCueva propietario)
    {
        tramo = propietario; zona = GetComponent<CapsuleCollider2D>();
        zona.isTrigger = true; zona.enabled = false;
    }
    public void Armar(bool activa) => zona.enabled = activa;
    void OnTriggerEnter2D(Collider2D otro) => Comprobar(otro);
    void OnTriggerStay2D(Collider2D otro) => Comprobar(otro);
    void Comprobar(Collider2D otro)
    {
        if (!tramo || !tramo.EntradaDisponible) return;
        var vida = otro.GetComponentInParent<Vida>();
        if (vida && vida.esJugador) tramo.IntentarEntrar(vida);
    }
}
