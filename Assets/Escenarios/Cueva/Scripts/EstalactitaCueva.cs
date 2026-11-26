using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PolygonCollider2D), typeof(SpriteRenderer))]
public sealed class EstalactitaCueva : MonoBehaviour
{
    enum Estado { Espera, Aviso, Caida, Impacto, Recarga, Retirada }
    Estado estado;
    TramoCueva tramo;
    Vida jugador;
    Rigidbody2D cuerpo;
    PolygonCollider2D forma;
    SpriteRenderer imagen;
    Camera camara;
    bool golpeoJugador;
    Color colorOriginal;
    Vector2 ancla;
    float reloj, limiteInferior;
    readonly RaycastHit2D[] impactos = new RaycastHit2D[16];
    public bool Ocupada => estado == Estado.Aviso || estado == Estado.Caida || estado == Estado.Impacto;
    public bool Disponible => estado == Estado.Espera;
    public bool Cayendo => estado == Estado.Caida;

    public void Preparar(TramoCueva propietario, Vida objetivo, float fondo)
    {
        tramo = propietario; jugador = objetivo; limiteInferior = fondo;
        camara = Camera.main;
        cuerpo = GetComponent<Rigidbody2D>(); forma = GetComponent<PolygonCollider2D>(); imagen = GetComponent<SpriteRenderer>();
        colorOriginal = imagen.color;
        ancla = transform.position; forma.enabled = false;
        estado = Estado.Espera;
    }
    public void Avanzar(float paso, float bordeIzquierdo, float ancho)
    {
        ancla.x += paso;
        if (ancla.x < bordeIzquierdo && !Ocupada) ancla.x += ancho;
        if (estado == Estado.Espera || estado == Estado.Recarga) cuerpo.position = ancla;
        else if (estado == Estado.Impacto) cuerpo.position += Vector2.right * paso;
    }
    public void Avisar()
    {
        if (!Disponible || !tramo || tramo.PeligrosSuspendidos) return;
        estado = Estado.Aviso; reloj = 0; golpeoJugador = false;
    }
    void Update()
    {
        if (!tramo || tramo.PeligrosSuspendidos || Time.timeScale == 0 || jugador.Derrotado) return;
        reloj += Time.deltaTime;
        if (estado == Estado.Aviso)
        {
            float sacudida = Mathf.Sin(reloj * 48f);
            cuerpo.position = ancla + Vector2.right * (sacudida * tramo.amplitudAviso);
            transform.localRotation = Quaternion.Euler(0, 0, sacudida * 3f);
            if (reloj >= Mathf.Max(.6f, tramo.duracionAviso))
            {
                estado = Estado.Caida; reloj = 0;
                cuerpo.position = ancla; transform.localRotation = Quaternion.identity;
                forma.enabled = true;
            }
        }
        else if (estado == Estado.Impacto)
        {
            var color = colorOriginal;
            color.a *= 1 - Mathf.Clamp01(reloj / Mathf.Max(.01f, tramo.tiempoDesaparicionImpacto));
            imagen.color = color;
            if (reloj >= tramo.tiempoDesaparicionImpacto) Recargar();
        }
        else if (estado == Estado.Recarga && reloj > 4f && Vector2.Distance(ancla, jugador.transform.position) > 2f)
        { estado = Estado.Espera; imagen.enabled = true; imagen.color = colorOriginal; cuerpo.position = ancla; }
    }
    void FixedUpdate()
    {
        if (estado != Estado.Caida || !tramo || tramo.PeligrosSuspendidos || jugador.Derrotado) return;
        var paso = Vector2.down * (Mathf.Max(.5f, tramo.velocidadCaida) * Time.fixedDeltaTime);
        if (forma.enabled)
        {
            var filtro = new ContactFilter2D { useTriggers = true };
            int cantidad = forma.Cast(paso.normalized, filtro, impactos, paso.magnitude);
            for (int i = 0; i < cantidad; i++) if (Impactar(impactos[i].collider)) break;
        }
        cuerpo.MovePosition(cuerpo.position + paso);
        float bordePantalla = camara ? camara.transform.position.y - camara.orthographicSize - .15f : limiteInferior;
        // Esperar a que incluso la parte superior del sprite salga por debajo de la pantalla.
        if (imagen.bounds.max.y < bordePantalla) TerminarCaida();
    }
    void OnTriggerEnter2D(Collider2D otro) => Impactar(otro);
    bool Impactar(Collider2D otro)
    {
        if (estado != Estado.Caida || golpeoJugador || !otro || !tramo || tramo.PeligrosSuspendidos) return false;
        var vida = otro.GetComponentInParent<Vida>();
        if (vida && vida.esJugador)
        {
            vida.RecibirDanio(tramo.danioEstalactita);
            golpeoJugador = true; forma.enabled = false;
            return true;
        }
        return false;
    }
    void TerminarCaida()
    {
        estado = Estado.Impacto; reloj = 0; forma.enabled = false;
        cuerpo.linearVelocity = Vector2.zero;
        if (tramo.tiempoDesaparicionImpacto <= 0) Recargar();
    }
    void Recargar()
    {
        estado = Estado.Recarga; reloj = 0; forma.enabled = false;
        cuerpo.linearVelocity = Vector2.zero; imagen.enabled = false;
        transform.localRotation = Quaternion.identity;
    }
    public void Retirar()
    {
        estado = Estado.Retirada;
        if (forma) forma.enabled = false;
        if (imagen) imagen.enabled = false;
        if (cuerpo) cuerpo.linearVelocity = Vector2.zero;
    }

    public void VolverAlTecho()
    {
        estado = Estado.Espera; reloj = 0; golpeoJugador = false;
        forma.enabled = false;
        cuerpo.linearVelocity = Vector2.zero; cuerpo.position = ancla;
        transform.localRotation = Quaternion.identity;
        imagen.color = colorOriginal; imagen.enabled = true;
    }
}
