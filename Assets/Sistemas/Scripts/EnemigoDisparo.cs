using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemigoDisparo : MonoBehaviour
{
    public Proyectil balaPrefab;
    public Transform puntoDisparo;

    public float intervaloDisparo = 0.9f;
    public float velocidadVertical = 1.5f;
    public float limiteVertical = 3.5f;

    [Range(0f, 1f)]
    public float probabilidadRosa = 0.25f;

    private Rigidbody2D cuerpo;
    private float direccion = 1f;
    private float proximoDisparo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        proximoDisparo = Time.time + intervaloDisparo;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Time.time >= proximoDisparo &&
            balaPrefab != null &&
            puntoDisparo != null)
        {
            Proyectil bala = Instantiate(
                balaPrefab,
                puntoDisparo.position,
                Quaternion.identity
            );

            bala.parreable = Random.value < probabilidadRosa;

            proximoDisparo = Time.time + intervaloDisparo;
        }
    }

    private void FixedUpdate()
    {
        if (cuerpo.position.y >= limiteVertical)
            direccion = -1f;
        else if (cuerpo.position.y <= -limiteVertical)
            direccion = 1f;

        cuerpo.linearVelocity =
            Vector2.up * direccion * velocidadVertical;
    }
}