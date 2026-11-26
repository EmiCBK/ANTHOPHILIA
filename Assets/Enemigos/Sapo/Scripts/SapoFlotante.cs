using UnityEngine;

[RequireComponent(typeof(SapoEnemigo))]
public sealed class SapoFlotante : MonoBehaviour
{
    [Min(0)] public float velocidad = .55f;
    [Min(0)] public float balanceo = .06f;
    float altura, reloj;
    void Start() { altura = transform.position.y; }
    void Update()
    {
        reloj += Time.deltaTime;
        var p = transform.position;
        p.x -= velocidad * Time.deltaTime;
        p.y = altura + Mathf.Sin(reloj * 2) * balanceo;
        transform.position = p;
        if (GetComponent<Vida>().Derrotado && !GetComponent<SapoEnemigo>().Muriendo) Destroy(gameObject);
        var cam = Camera.main;
        if (cam && cam.WorldToViewportPoint(p).x < -.2f) Destroy(gameObject);
    }
}
