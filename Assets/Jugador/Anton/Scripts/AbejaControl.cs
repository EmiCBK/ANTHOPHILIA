using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class AbejaControl : MonoBehaviour
{
    public float velocidad = 6f;
    public float margen = 0.45f;

    public Proyectil balaPrefab;
    public Transform puntoDisparo;
    public float intervaloDisparo = 0.15f;

    private Rigidbody2D cuerpo;
    private Camera camara;
    private Vector2 entrada;
    private float proximoDisparo;
    private AntonAnimacion animacion;

    public Vector2 Entrada => entrada;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        camara = Camera.main;
        animacion = GetComponent<AntonAnimacion>();
    }

    private void Update()
    {
        entrada = Vector2.zero;

        Keyboard teclado = Keyboard.current;

        if (teclado == null || Time.timeScale == 0f)
            return;

        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)
            entrada.x -= 1f;

        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed)
            entrada.x += 1f;

        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed)
            entrada.y += 1f;

        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed)
            entrada.y -= 1f;

        entrada = Vector2.ClampMagnitude(entrada, 1f);

        if (teclado.spaceKey.isPressed &&
            Time.time >= proximoDisparo &&
            balaPrefab != null &&
            puntoDisparo != null)
        {
            Proyectil bala = Instantiate(
                balaPrefab,
                puntoDisparo.position,
                Quaternion.identity
            );

            bala.dueno = GetComponent<PoderAbeja>();

            proximoDisparo = Time.time + intervaloDisparo;
            animacion?.Disparo();
        }
    }

    private void FixedUpdate()
    {
        if (camara == null)
            return;

        Vector2 siguiente = cuerpo.position
            + entrada * velocidad * Time.fixedDeltaTime;

        Vector3 minimo = camara.ViewportToWorldPoint(
            new Vector3(0f, 0f, 10f)
        );

        Vector3 maximo = camara.ViewportToWorldPoint(
            new Vector3(1f, 1f, 10f)
        );

        siguiente.x = Mathf.Clamp(
            siguiente.x,
            minimo.x + margen,
            maximo.x - margen
        );

        siguiente.y = Mathf.Clamp(
            siguiente.y,
            minimo.y + margen,
            maximo.y - margen
        );

        cuerpo.linearVelocity =
            (siguiente - cuerpo.position) / Time.fixedDeltaTime;
    }
}