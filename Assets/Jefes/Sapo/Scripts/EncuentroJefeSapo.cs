using System.Collections;
using UnityEngine;

public sealed class EncuentroJefeSapo : MonoBehaviour
{
    [Min(1)] public int enemigosParaJefe = 8;
    public AparicionEnemigos apariciones;
    public JefeSapo jefe;
    public Partida partida;
    public CapaBosqueNocturno[] capas;
    public ParallaxEscenario[] parallax;
    [Min(1.5f)] public float duracionPresentacion = 2.6f;
    [Range(0, .3f)] public float intensidadTemblor = .09f;
    [SerializeField] private int enemigosSuperados;
    public int EnemigosSuperados => enemigosSuperados;
    public bool Iniciado { get; private set; }
    [Tooltip("Tiempo de recorrido; empieza al terminar de abrirse el iris.")]
    [Min(3)] public float duracionCueva = 18f;
    public bool RecorriendoCueva { get; private set; }
    public TramoCueva cuevaPrefab;
    float tiempoCueva;
    TramoCueva cueva;
    Camera camara;
    Vector3 origenCamara;
    AbejaControl control;
    PoderAbeja poder;
    Rigidbody2D cuerpo;
    bool presentando, controlAnterior, poderAnterior, simulacionAnterior, invencibleAnterior;

    void OnEnable() => Vida.EnemigoSuperado += Contar;
    void OnDisable() { Vida.EnemigoSuperado -= Contar; Restaurar(); }
    void Start() => partida.completarAlDerrotarEnemigo = false;
    void Contar(Vida enemigo)
    {
        if (!Iniciado && enemigo.gameObject.scene == gameObject.scene &&
            enemigo.transform.IsChildOf(apariciones.transform)) enemigosSuperados++;
    }
    bool HayEnemigosVisibles()
    {
        var planos = GeometryUtility.CalculateFrustumPlanes(Camera.main);
        foreach (var vida in FindObjectsByType<Vida>(FindObjectsSortMode.None))
        {
            if (vida.esJugador || vida == jefe.GetComponent<Vida>()) continue;
            foreach (var r in vida.GetComponentsInChildren<Renderer>())
                if (r.enabled && r.gameObject.activeInHierarchy && GeometryUtility.TestPlanesAABB(planos, r.bounds)) return true;
        }
        return false;
    }
    void Update()
    {
        if (Iniciado || Time.timeScale == 0 || partida.abeja.Derrotado || enemigosSuperados < enemigosParaJefe) return;
        apariciones.enabled = false;
        if (!cueva)
        {
            if (HayEnemigosVisibles()) return;
            cueva = cuevaPrefab ? Instantiate(cuevaPrefab, transform) : GetComponent<TramoCueva>();
            if (!cueva) return;
            cueva.Preparar(capas);
        }
        if (!cueva.InteriorListo) return;
        RecorriendoCueva = true;
        tiempoCueva += Time.deltaTime;
        if (tiempoCueva < duracionCueva) return;
        Iniciado = true;
        cueva.IniciarCombateJefe(jefe);
        foreach (var capa in capas) if (capa) capa.DetenerAvance();
        foreach (var capa in parallax) if (capa) capa.enabled = false;
        foreach (Transform enemigo in apariciones.transform) { enemigo.gameObject.SetActive(false); Destroy(enemigo.gameObject); }
        foreach (var bala in FindObjectsByType<Proyectil>(FindObjectsSortMode.None))
        { bala.gameObject.SetActive(false); Destroy(bala.gameObject); }
        StartCoroutine(Presentar());
    }
    IEnumerator Presentar()
    {
        camara = Camera.main; origenCamara = camara.transform.localPosition;
        control = partida.abeja.GetComponent<AbejaControl>();
        poder = partida.abeja.GetComponent<PoderAbeja>();
        cuerpo = partida.abeja.GetComponent<Rigidbody2D>();
        controlAnterior = control.enabled; poderAnterior = poder.enabled;
        simulacionAnterior = cuerpo.simulated; invencibleAnterior = partida.abeja.invencible;
        presentando = true;
        control.enabled = poder.enabled = false;
        cuerpo.linearVelocity = Vector2.zero; cuerpo.simulated = false;
        partida.abeja.invencible = true;
        jefe.Presentacion = true;
        jefe.gameObject.SetActive(true);
        FindAnyObjectByType<MenuAnthophilia>()?.IniciarMusicaJefe();
        partida.enemigo = jefe.GetComponent<Vida>();
        partida.completarAlDerrotarEnemigo = true;
        yield return null;
        float t = 0;
        while (t < duracionPresentacion)
        {
            if (Time.timeScale > 0)
            {
                t += Time.deltaTime;
                float amplitud = intensidadTemblor * Mathf.Sin(Mathf.Clamp01(t / duracionPresentacion) * Mathf.PI);
                camara.transform.localPosition = origenCamara + new Vector3(Mathf.Sin(t * 63), Mathf.Sin(t * 79) * .7f, 0) * amplitud;
            }
            yield return null;
        }
        Restaurar();
    }
    void Restaurar()
    {
        if (!presentando) return;
        presentando = false;
        if (camara) camara.transform.localPosition = origenCamara;
        if (control) control.enabled = controlAnterior;
        if (poder) poder.enabled = poderAnterior;
        if (cuerpo) cuerpo.simulated = simulacionAnterior;
        if (partida && partida.abeja) partida.abeja.invencible = invencibleAnterior;
        if (jefe) jefe.Presentacion = false;
    }
}
