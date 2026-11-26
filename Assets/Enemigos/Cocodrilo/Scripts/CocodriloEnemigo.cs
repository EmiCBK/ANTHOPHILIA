using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Vida), typeof(SpriteRenderer), typeof(Rigidbody2D))]
public sealed class CocodriloEnemigo : MonoBehaviour
{
    public Sprite[] caminata, miradaAdelante, miradaAtras, disparo;
    public Proyectil balaPrefab;
    public Transform boca;
    [Min(.1f)] public float tamano = 1f;
    [Min(0)] public float velocidad = 1.65f;
    [Tooltip("Distancia horizontal a Anton para disparar hacia arriba.")]
    [Min(.1f)] public float distanciaAtaque = 4f;
    bool JugadorCerca => jugador && !jugador.Derrotado && Mathf.Abs(jugador.transform.position.x - transform.position.x) <= distanciaAtaque;
    [Min(1)] public int danio = 1;
    [Min(.1f)] public float velocidadBalas = 3.8f;
    [Range(0, 90)] public float aperturaAbanico = 90f;
    [Tooltip("Pausa tras terminar el clip de disparo y antes del siguiente.")]
    [Min(0)] public float separacionRafagas = .15f;
    [Min(0)] public float pausaCiclos = 2f;
    [Min(.1f)] public float intervaloMirada = 3f;
    public int RafagasEmitidas { get; private set; }
    public int BalasEmitidas { get; private set; }
    public int CiclosCompletados { get; private set; }
    SpriteRenderer imagen;
    Rigidbody2D cuerpo;
    Vida jugador;
    float altura, reloj, proximaMirada;
    bool atacando;
    void Awake() { imagen = GetComponent<SpriteRenderer>(); cuerpo = GetComponent<Rigidbody2D>(); }
    void Start()
    {
        transform.localScale = Vector3.one * tamano;
        imagen.flipX = false;
        altura = cuerpo.position.y;
        foreach (var v in FindObjectsByType<Vida>(FindObjectsSortMode.None)) if (v.esJugador) jugador = v;
        proximaMirada = Time.time + intervaloMirada;
        StartCoroutine(Atacar());
    }
    void FixedUpdate() => cuerpo.MovePosition(new Vector2(cuerpo.position.x - velocidad * Time.fixedDeltaTime, altura));
    void Update()
    {
        reloj += Time.deltaTime;
        if (!atacando)
        {
            bool mirar = Time.time >= proximaMirada;
            var cuadros = mirar && jugador ? (jugador.transform.position.x <= transform.position.x ? miradaAdelante : miradaAtras) : caminata;
            if (cuadros.Length > 0) imagen.sprite = cuadros[(int)(reloj * 24) % cuadros.Length];
            if (mirar && Time.time >= proximaMirada + 1f) proximaMirada = Time.time + intervaloMirada;
        }
        var cam = Camera.main;
        if (cam && transform.position.x < cam.ViewportToWorldPoint(new Vector3(0, 0, -cam.transform.position.z)).x - 6)
        {
            GetComponent<Vida>().RegistrarSuperado();
            Destroy(gameObject);
        }
    }
    IEnumerator Atacar()
    {
        yield return new WaitForSeconds(1f);
        while (true)
        {
            yield return new WaitUntil(() => JugadorCerca);
            atacando = true;
            for (int r = 0; r < 3; r++)
            {
                // Showing frame 011 and emitting the fan share the same animation tick.
                for (int f = 0; f < disparo.Length; f++)
                {
                    imagen.sprite = disparo[f];
                    if (f == 10) Disparar();
                    yield return new WaitForSeconds(1f / 24f);
                }
                if (r < 2) { atacando = false; yield return new WaitForSeconds(separacionRafagas); atacando = true; }
            }
            CiclosCompletados++;
            atacando = false;
            yield return new WaitForSeconds(pausaCiclos);
        }
    }
    void Disparar()
    {
        if (!balaPrefab || !boca || !JugadorCerca) return;
        Vector2 direccion = Vector2.up;
        AudioAnthophilia.Reproducir("Disparo enemigo");
        for (int i = -1; i <= 1; i++)
        {
            Vector2 rumbo = Quaternion.Euler(0, 0, i * aperturaAbanico * .5f) * direccion;
            var bala = Instantiate(balaPrefab, boca.position, Quaternion.identity);
            bala.delJugador = false; bala.danio = danio;
            bala.PrepararDireccion(rumbo, velocidadBalas);
            BalasEmitidas++;
        }
        RafagasEmitidas++;
    }
}
