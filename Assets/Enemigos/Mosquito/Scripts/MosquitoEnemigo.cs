using UnityEngine;

[RequireComponent(typeof(Vida), typeof(SpriteRenderer), typeof(Rigidbody2D))]
public sealed class MosquitoEnemigo : MonoBehaviour
{
    public Sprite[] vuelo, horizontal, ascenso, descenso, giro;
    [Min(.1f)] public float tamano = 1f;
    [Min(0)] public float velocidad = 2.3f;
    [Min(1)] public int danio = 1;
    [Range(0, 40)] public float inclinacion = 12;
    [Min(.1f)] public float duracionMuerte = .9f;
    [Range(.1f, 2f)] public float duracionAviso = .75f;
    public bool Muriendo { get; private set; }
    float tiempoMuerte;
    Vector3 inicioMuerte;
    Color colorInicial;
    public void Morir()
    {
        if (Muriendo) return;
        Muriendo = true;
        if (zumbido) zumbido.Detener();
        imagen = GetComponent<SpriteRenderer>(); cuerpo = GetComponent<Rigidbody2D>();
        inicioMuerte = transform.position; colorInicial = imagen.color;
        cuerpo.simulated = false;
        foreach (var col in GetComponentsInChildren<Collider2D>()) col.enabled = false;
    }
    SpriteRenderer imagen;
    Rigidbody2D cuerpo;
    Vida jugador;
    bool derecha = true, girando, destinoDerecha;
    float reloj, relojGiro;
    Vector2 movimiento;
    AudioAmbienteEnemigo zumbido;
    void Start()
    {
        imagen = GetComponent<SpriteRenderer>(); cuerpo = GetComponent<Rigidbody2D>();
        transform.localScale = Vector3.one * tamano;
        AudioAnthophilia.AvisoMosquito(duracionAviso);
        zumbido = gameObject.AddComponent<AudioAmbienteEnemigo>();
        zumbido.Iniciar("VueloMosquito", .16f);
        foreach (var v in FindObjectsByType<Vida>(FindObjectsSortMode.None)) if (v.esJugador) jugador = v;
    }
    void FixedUpdate()
    {
        if (Muriendo) return;
        movimiento = jugador && !jugador.Derrotado ? (Vector2)jugador.transform.position - cuerpo.position : Vector2.zero;
        cuerpo.MovePosition(Vector2.MoveTowards(cuerpo.position, cuerpo.position + movimiento, velocidad * Time.fixedDeltaTime));
    }
    void Update()
    {
        if (Muriendo)
        {
            tiempoMuerte += Time.deltaTime;
            float t = Mathf.Clamp01(tiempoMuerte / duracionMuerte);
            // Death animation: tumble, fall, shrink and fade while the wings stop.
            transform.position = inicioMuerte + new Vector3(.6f * t, -3f * t * t, 0);
            transform.Rotate(0, 0, 540f * Time.deltaTime);
            transform.localScale = Vector3.one * tamano * Mathf.Lerp(1, .4f, t);
            imagen.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, 1f - t);
            if (t >= 1) Destroy(gameObject);
            return;
        }
        reloj += Time.deltaTime;
        if (!girando && Mathf.Abs(movimiento.x) > .15f && (movimiento.x > 0) != derecha)
        { girando = true; destinoDerecha = movimiento.x > 0; relojGiro = 0; }
        Sprite[] cuadros;
        int indice;
        if (girando && giro.Length > 0)
        {
            relojGiro += Time.deltaTime;
            cuadros = giro; indice = Mathf.Min((int)(relojGiro * 24), giro.Length - 1);
            imagen.flipX = !destinoDerecha;
            if (relojGiro >= giro.Length / 24f) { girando = false; derecha = destinoDerecha; }
        }
        else
        {
            cuadros = movimiento.magnitude < .15f ? vuelo : Mathf.Abs(movimiento.y) > Mathf.Abs(movimiento.x) * .4f ? (movimiento.y > 0 ? ascenso : descenso) : horizontal;
            indice = cuadros.Length > 0 ? (int)(reloj * 24) % cuadros.Length : 0;
            imagen.flipX = derecha;
        }
        if (cuadros.Length > 0) imagen.sprite = cuadros[indice];
        float angulo = movimiento.sqrMagnitude > .01f ? Mathf.Clamp(movimiento.normalized.y * (derecha ? 1 : -1) * inclinacion, -inclinacion, inclinacion) : 0;
        transform.rotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(transform.eulerAngles.z, angulo, Time.deltaTime * 8));
    }
}
