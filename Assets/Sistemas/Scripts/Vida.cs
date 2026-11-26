using UnityEngine;

public class Vida : MonoBehaviour
{
    public bool esJugador;
    public bool invencible;
    public int vidaMaxima = 3;
    public float invulnerabilidad = 0f;

    [Header("Destello al recibir dano (enemigos)")]
    [SerializeField, Min(0)] private float duracionDestello = .12f;
    [SerializeField, ColorUsage(false)] private Color colorDestello = new Color(1f, .22f, .22f, 1f);

    public int Actual { get; private set; }
    public event System.Action<int, int> VidaCambiada;
    public bool Derrotado => Actual <= 0;

    private float proximoDanio;
    private AntonAnimacion animacion;
    private SpriteRenderer imagenEnemigo;
    private Color colorSinDestello;
    private float finDestello;
    private bool destellando;

    private SapoEnemigo sapo;
    private MosquitoEnemigo mosquito;
    private JefeSapo jefe;
    private bool contabilizado;
    public static event System.Action<Vida> EnemigoSuperado;
    public bool Muriendo => (jefe != null && jefe.Muriendo) || (animacion != null && animacion.Muriendo) || (sapo != null && sapo.Muriendo) || (mosquito != null && mosquito.Muriendo);

    public void RegistrarSuperado()
    {
        if (esJugador || contabilizado || jefe != null) return;
        contabilizado = true;
        EnemigoSuperado?.Invoke(this);
    }

    private void Awake()
    {
        Actual = vidaMaxima;
        jefe = GetComponent<JefeSapo>();
        mosquito = GetComponent<MosquitoEnemigo>();
        if (esJugador)
            animacion = GetComponent<AntonAnimacion>();
        else
        {
            sapo = GetComponent<SapoEnemigo>();
            imagenEnemigo = GetComponent<SpriteRenderer>();
        }
    }

    public bool RecibirDanio(int cantidad)
    {
        if (Time.timeScale == 0 || invencible || Derrotado || Time.time < proximoDanio || cantidad <= 0)
            return false;

        // La animacion de muerte debe capturar el color real, incluso entre impactos seguidos.
        RestaurarColor();
        AudioAnthophilia.Reproducir("Golpe");
        int anterior = Actual;
        Actual = Mathf.Max(0, Actual - cantidad);
        VidaCambiada?.Invoke(anterior, Actual);
        proximoDanio = Time.time + invulnerabilidad;

        if (Derrotado)
        {
            if (jefe != null)
                jefe.Morir();
            else if (mosquito != null)
                mosquito.Morir();
            else if (sapo != null)
                sapo.Morir();
            else if (animacion == null)
                gameObject.SetActive(false);
            else
            {
                GetComponent<AbejaControl>().enabled = false;
                if (TryGetComponent(out PoderAbeja poder))
                    poder.enabled = false;
                GetComponent<Rigidbody2D>().simulated = false;
                animacion.Morir();
            }
            RegistrarSuperado();
        }
        else if (sapo != null)
            sapo.MostrarImpacto();
        else
            animacion?.Danio(invulnerabilidad);

        if (!esJugador && imagenEnemigo && gameObject.activeInHierarchy && duracionDestello > 0)
        {
            colorSinDestello = imagenEnemigo.color;
            finDestello = Time.time + duracionDestello;
            destellando = true;
            PintarDestello();
        }

        return true;
    }

    private void LateUpdate()
    {
        if (!destellando) return;
        if (Time.time >= finDestello) RestaurarColor();
        else PintarDestello();
    }

    private void PintarDestello()
    {
        if (!imagenEnemigo) return;
        Color color = colorDestello;
        color.a = imagenEnemigo.color.a;
        imagenEnemigo.color = color;
    }

    private void RestaurarColor()
    {
        if (!destellando) return;
        destellando = false;
        if (!imagenEnemigo) return;
        // Conserva el desvanecimiento de muerte del mosquito.
        Color color = colorSinDestello;
        color.a = imagenEnemigo.color.a;
        imagenEnemigo.color = color;
    }

    private void OnDisable() => RestaurarColor();

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (!esJugador)
            return;

        Vida rival = otro.GetComponentInParent<Vida>();

        if (rival != null && !rival.esJugador && !rival.Derrotado)
        {
            int cantidad = 1;
            if (rival.TryGetComponent(out MosquitoEnemigo mosquito)) cantidad = mosquito.danio;
            else if (rival.TryGetComponent(out CocodriloEnemigo cocodrilo)) cantidad = cocodrilo.danio;
            else if (rival.TryGetComponent(out JefeSapo jefeSapo)) cantidad = jefeSapo.danioContacto;
            RecibirDanio(cantidad);
        }
    }
}
