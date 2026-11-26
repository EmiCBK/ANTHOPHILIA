using UnityEngine;

[RequireComponent(typeof(Proyectil), typeof(SpriteRenderer))]
public sealed class LagrimaJefeSapo : MonoBehaviour
{
    public Sprite[] impactos;
    public float alturaAgua = -4.6f;
    float reloj;
    bool impactando;
    void Update()
    {
        if (Time.timeScale == 0) return;
        if (!impactando && transform.position.y <= alturaAgua)
        {
            impactando = true;
            gameObject.AddComponent<AudioAmbienteEnemigo>().Iniciar("Lagrimas", .32f);
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = false;
            transform.position = new Vector3(transform.position.x, alturaAgua, 0);
        }
        if (!impactando) return;
        reloj += Time.deltaTime;
        int cuadro = (int)(reloj * 12);
        if (cuadro >= impactos.Length) { Destroy(gameObject); return; }
        GetComponent<SpriteRenderer>().sprite = impactos[cuadro];
    }
}
