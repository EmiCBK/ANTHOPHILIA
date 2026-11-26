using System.Collections;
using UnityEngine;

/// <summary>Da consejos sin quitar vidas durante la práctica.</summary>
public sealed class ContactoTutorial : MonoBehaviour
{
    public TutorialAnthophilia tutorial;
    float siguienteAviso;
    void OnTriggerEnter2D(Collider2D otro)
    {
        if (Time.time < siguienteAviso) return;
        var vida = otro.GetComponentInParent<Vida>();
        var bala = otro.GetComponentInParent<Proyectil>();
        var estalactita = otro.GetComponentInParent<EstalactitaCueva>();
        if ((vida && !vida.esJugador) || (bala && !bala.delJugador) || (estalactita && estalactita.Cayendo))
        { siguienteAviso = Time.time + .6f; StartCoroutine(Avisar()); }
    }
    IEnumerator Avisar()
    {
        // Esperar a que Proyectil resuelva el parry antes de indicar un impacto.
        yield return null;
        tutorial.ContactoPeligroso();
    }
}
