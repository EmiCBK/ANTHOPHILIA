using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Proyectil : MonoBehaviour
{
    public bool delJugador = true;
    public float velocidad = 14f;
    public int danio = 1;
    public float duracion = 3f;
    public bool limpiarAlSalirDePantalla;
    private bool entroEnPantalla;

    private void Update()
    {
        if (!limpiarAlSalirDePantalla || !Camera.main) return;
        Vector3 p = Camera.main.WorldToViewportPoint(transform.position);
        if (p.x >= 0 && p.x <= 1 && p.y >= 0 && p.y <= 1) entroEnPantalla = true;
        if (entroEnPantalla && (p.x < -.08f || p.x > 1.08f || p.y < -.08f || p.y > 1.08f)) Destroy(gameObject);
    }

    [Header("Poder y parry")]
    public bool generaPoder = true;
    public bool parreable = false;

    [HideInInspector]
    public PoderAbeja dueno;

    private bool impacto;
    private Vector2? direccionPreparada;

    public void PrepararDireccion(Vector2 direccion, float rapidez)
    {
        direccionPreparada = direccion;
        velocidad = rapidez;
    }

    private void Start()
    {
        Rigidbody2D cuerpo = GetComponent<Rigidbody2D>();

        Vector2 direccion = direccionPreparada ?? (delJugador ? Vector2.right : Vector2.left);

        cuerpo.linearVelocity = direccion * velocidad;
        if (!direccionPreparada.HasValue)
            AudioAnthophilia.Reproducir(delJugador ? "Disparo" : "Disparo enemigo");

        if (!delJugador && parreable && !direccionPreparada.HasValue)
        {
            SpriteRenderer imagen = GetComponent<SpriteRenderer>();

            if (imagen != null)
                {
                var arte = Resources.Load<Sprite>("EntregaNoviembre/Parry");
                if (arte) { imagen.sprite = arte; imagen.color = Color.white; }
                }
        }

        Destroy(gameObject, duracion);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (impacto)
            return;

        Vida objetivo = otro.GetComponentInParent<Vida>();

        if (objetivo == null)
            return;

        if (objetivo.esJugador == delJugador)
            return;

        // El parry se comprueba antes de aplicar da�o.
        if (!delJugador && parreable && objetivo.esJugador)
        {
            PoderAbeja poder = objetivo.GetComponent<PoderAbeja>();

            if (poder != null && poder.IntentarParry())
            {
                impacto = true;
                Destroy(gameObject);
                return;
            }
        }

        impacto = true;

        bool hizoDanio = objetivo.RecibirDanio(danio);

        if (delJugador && generaPoder && hizoDanio && dueno != null)
            dueno.RegistrarImpacto();

        Destroy(gameObject);
    }
}

