using TMPro;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public sealed class MarcaTutorial : MonoBehaviour
{
    public TutorialAnthophilia tutorial;
    public LineRenderer aro;
    public TMP_Text etiqueta;
    public bool Visitada { get; private set; }
    void OnTriggerEnter2D(Collider2D otro) => Visitar(otro);
    void OnTriggerStay2D(Collider2D otro) => Visitar(otro);
    void Visitar(Collider2D otro)
    {
        var vida = otro.GetComponentInParent<Vida>();
        if (vida && vida.esJugador) tutorial.VisitarMarca(this);
    }
    public void Marcar()
    {
        Visitada = true;
        var verde = new Color(.20f, .45f, .25f);
        aro.startColor = aro.endColor = verde;
        etiqueta.color = verde;
        etiqueta.text = "OK";
    }
}
