using System;
using UnityEngine;

[RequireComponent(typeof(Vida), typeof(SpriteRenderer))]
public sealed class JefeSapo : MonoBehaviour
{
    [Serializable] public class Animacion { public string nombre; public Sprite[] cuadros; }
    [Header("Arte original / secuencias a 24 FPS")]
    public TextAsset manifiesto;
    public Animacion[] animaciones;
    public LenguaJefeSapo lenguaPrefab;
    public GameObject mosquitoPrefab;
    public LagrimaJefeSapo lagrimaPrefab;
    public Sprite[] lagrimas;
    public SpriteRenderer salpicadura;
    [Header("Combate (salud máxima en Vida)")]
    [Range(.05f, .95f)] public float umbralFase2 = .5f;
    [Min(1)] public int danioLengua = 1, danioMosquito = 1, danioLagrimas = 1, danioContacto = 1;
    [Min(.1f)] public float pausaInicial = 1.5f, pausaTrasLengua = 1.6f, pausaTrasMosquitos = 2.4f;
    [Header("Lluvia aleatoria separada")]
    [Min(.2f)] public float intervaloLagrimas = .85f;
    [Min(.2f)] public float velocidadLagrimas = 4.3f;
    [Min(2)] public int carriles = 7;
    [Min(.5f)] public float anchoSeguro = 2.8f;
    [Min(.5f)] public float duracionOleada = 4f;
    [Min(.2f)] public float pausaOleadas = 1.2f;
    [Min(.1f)] public float escalaLagrimas = .65f;
    [Min(2)] public int cadaLagrimasRosa = 9;
    public Material materialLagrimaRosa;
    [Min(.5f)] public float separacionMinimaLagrimas = 1.4f;
    static readonly int[] CuadrosMosquitos = { 16, 18, 20, 22, 24 };
    int lagrimasEmitidas;
    [Header("Colocación en pantalla")]
    [Range(.5f, .9f)] public float posicionHorizontal = .79f;
    [Range(0, .3f)] public float nivelAgua = .035f;
    [Range(.4f, .9f)] public float altoPantalla = .72f;
    public bool Muriendo { get; private set; }
    public bool Presentacion { get; set; }
    [Range(0, .3f)] public float intensidadTemblorFase = .09f;
    Vector3 origenCamaraFase;
    bool temblandoFase;
    [Min(0)] public float separacionExtraMosquitos = .45f;
    [Min(1)] public float periodoOnda = 5f;
    float retencionMosquito;

    enum Estado { Entrada, Reposo, Lengua, Mosquitos, Transicion, Llanto, Derrota, Final }
    Estado estado;
    DatosJefeSapo datos;
    SpriteRenderer imagen;
    Vida vida;
    Camera camara;
    Transform ataques;
    LenguaJefeSapo lengua;
    double reloj;
    float espera, relojLluvia, relojOleada, centroSeguro;
    int secuencia, ultimoCuadro = -1;
    bool siguienteLengua = true;
    Vector3 escalaSalpicadura;

    void Awake()
    {
        imagen = GetComponent<SpriteRenderer>();
        vida = GetComponent<Vida>();
        datos = JsonUtility.FromJson<DatosJefeSapo>(manifiesto.text);
        camara = Camera.main;
    }
    void Start()
    {
        var posicion = camara.ViewportToWorldPoint(new Vector3(posicionHorizontal, nivelAgua, -camara.transform.position.z));
        posicion.z = 0;
        transform.position = posicion;
        transform.localScale = Vector3.one * (camara.orthographicSize * 2 * altoPantalla / 4.3f);
        ataques = new GameObject("Ataques del jefe sapo").transform;
        lengua = Instantiate(lenguaPrefab, ataques);
        lengua.gameObject.SetActive(false);
        escalaSalpicadura = salpicadura.transform.localScale;
        vida.invencible = true;
        foreach (var col in GetComponents<Collider2D>()) col.enabled = false;
        Cambiar(Estado.Entrada, 0);
    }
    void Cambiar(Estado nuevo, int animacion)
    {
        if (nuevo == Estado.Entrada) AudioAnthophilia.Reproducir("Aparicion jefe");
        if (nuevo == Estado.Mosquitos) AudioAnthophilia.Reproducir("Sacar mosquitos");
        RestaurarCamaraFase();
        if (nuevo == Estado.Transicion && camara)
        {
            origenCamaraFase = camara.transform.localPosition;
            temblandoFase = true;
        }
        estado = nuevo; secuencia = animacion; reloj = 0; ultimoCuadro = -1;
        MostrarCuadro(0);
    }
    void Update()
    {
        if (Time.timeScale == 0 || estado == Estado.Final) return;
        if (retencionMosquito > 0) { retencionMosquito -= Time.deltaTime; return; }
        reloj += Time.deltaTime;
        var clip = datos.animaciones[secuencia];
        int absoluto = (int)(reloj * datos.timelineFps);
        int cuadro = clip.loop ? absoluto % clip.totalTicks : Mathf.Min(absoluto, clip.totalTicks - 1);
        // Procesar cada cuadro cruzado evita perder emisiones a FPS bajos.
        if (estado == Estado.Mosquitos)
        {
            for (int f = ultimoCuadro + 1; f <= cuadro; f++)
            {
                if (Array.IndexOf(CuadrosMosquitos, f) < 0) continue;
                EmitirMosquito(f);
                cuadro = f;
                reloj = f / (double)datos.timelineFps;
                absoluto = f;
                break;
            }
        }
        MostrarCuadro(cuadro);
        ultimoCuadro = cuadro;
        if (estado == Estado.Lengua) ActualizarLengua(cuadro);
        if (salpicadura)
        {
            float pulso = Mathf.Sin((float)reloj * 4f);
            salpicadura.transform.localScale = Vector3.Scale(escalaSalpicadura, new Vector3(1 + .035f * pulso, 1 + .06f * pulso, 1));
            salpicadura.enabled = estado != Estado.Entrada || cuadro >= 10;
        }
        if (estado == Estado.Llanto) Llover();
        if (estado == Estado.Reposo)
        {
            if (vida.Actual <= vida.vidaMaxima * umbralFase2) { Cambiar(Estado.Transicion, 4); return; }
            if (Presentacion) return;
            espera -= Time.deltaTime;
            if (espera <= 0)
            {
                Cambiar(siguienteLengua ? Estado.Lengua : Estado.Mosquitos, siguienteLengua ? 2 : 3);
                siguienteLengua = !siguienteLengua;
            }
        }
        else if (!clip.loop && absoluto >= clip.totalTicks) TerminarSecuencia();
    }
    void MostrarCuadro(int tick)
    {
        var timeline = datos.animaciones[secuencia].timeline;
        int indice = 0;
        for (int i = 1; i < timeline.Length && timeline[i].tick <= tick; i++) indice = i;
        imagen.sprite = animaciones[secuencia].cuadros[indice];
    }
    void TerminarSecuencia()
    {
        if (estado == Estado.Derrota) { Muriendo = false; estado = Estado.Final; return; }
        if (estado == Estado.Transicion)
        {
            Cambiar(Estado.Llanto, 5);
            relojLluvia = .6f;
            return;
        }
        float pausa = estado == Estado.Entrada ? pausaInicial : estado == Estado.Lengua ? pausaTrasLengua : pausaTrasMosquitos;
        lengua.gameObject.SetActive(false);
        vida.invencible = false;
        foreach (var col in GetComponents<Collider2D>()) col.enabled = true;
        if (vida.Actual <= vida.vidaMaxima * umbralFase2) Cambiar(Estado.Transicion, 4);
        else { Cambiar(Estado.Reposo, 1); espera = pausa; }
    }
    Vector3 Boca(DatosJefeSapo.Boca[] puntos, int cuadro)
    {
        var punto = puntos[Mathf.Clamp(cuadro, 0, puntos.Length - 1)];
        var clip = datos.animaciones[secuencia];
        var canvas = clip.canvas != null && clip.canvas.Length == 2 ? clip.canvas : datos.canvas;
        var pivot = clip.pivot != null && clip.pivot.Length == 2 ? clip.pivot : datos.pivot;
        return transform.TransformPoint(new Vector3(
            (punto.x - canvas[0] * pivot[0]) / datos.pixelsPerUnit,
            (canvas[1] * (1 - pivot[1]) - punto.y) / datos.pixelsPerUnit, 0));
    }
    void ActualizarLengua(int cuadro)
    {
        var t = datos.events.tongue;
        float tick = (float)(reloj * datos.timelineFps);
        if (t.bakedTongue)
        {
            lengua.danio = danioLengua;
            lengua.MostrarCurva(transform, cuadro, tick >= t.extendFrames[0] && tick < t.activeFrames[1]);
            return;
        }
        float fraccion = tick < t.extendFrames[0] ? 0 : tick < t.extendFrames[1]
            ? Mathf.InverseLerp(t.extendFrames[0], t.extendFrames[1], tick)
            : tick < t.retractFrames[0] ? 1 : 1 - Mathf.InverseLerp(t.retractFrames[0], t.retractFrames[1], tick);
        Vector3 boca = Boca(t.mouthAnchors, cuadro);
        float izquierda = camara.ViewportToWorldPoint(new Vector3(0, 0, -camara.transform.position.z)).x - .5f;
        lengua.danio = danioLengua;
        lengua.Mostrar(boca, Mathf.Max(0, boca.x - izquierda) * fraccion, transform.lossyScale.y,
            tick >= t.extendFrames[0] && tick < t.activeFrames[1]);
    }
    void EmitirMosquito(int cuadro)
    {
        retencionMosquito = separacionExtraMosquitos;
        var mosquito = Instantiate(mosquitoPrefab, Boca(datos.events.mosquitoes.mouthAnchors, cuadro), Quaternion.identity, ataques);
        mosquito.GetComponent<MosquitoEnemigo>().danio = danioMosquito;
    }
    void ElegirCorredor()
    {
        float izquierda = camara.ViewportToWorldPoint(new Vector3(.06f, 0, -camara.transform.position.z)).x;
        float derecha = camara.ViewportToWorldPoint(new Vector3(.66f, 0, -camara.transform.position.z)).x;
        centroSeguro = UnityEngine.Random.Range(izquierda + anchoSeguro * .5f, derecha - anchoSeguro * .5f);
    }
    void Llover()
    {
        relojLluvia -= Time.deltaTime;
        if (relojLluvia > 0) return;
        relojLluvia = Mathf.Max(.08f, intervaloLagrimas) * UnityEngine.Random.Range(.8f, 1.25f);
        // Distribución aleatoria sobre toda la cámara, sin amontonar gotas cercanas.
        {
            Vector3 posicion = Vector3.zero;
            bool libre = false;
            for (int intento = 0; intento < 24; intento++)
            {
                posicion = camara.ViewportToWorldPoint(new Vector3(UnityEngine.Random.Range(.04f, .96f), 1.08f, -camara.transform.position.z));
                posicion.z = 0;
                libre = true;
                foreach (var existente in ataques.GetComponentsInChildren<LagrimaJefeSapo>())
                    if (Vector2.Distance(posicion, existente.transform.position) < separacionMinimaLagrimas)
                    { libre = false; break; }
                if (libre) break;
            }
            if (!libre) return;
            var gota = Instantiate(lagrimaPrefab, posicion, Quaternion.identity, ataques);
            gota.transform.localScale = Vector3.one * escalaLagrimas;
            gota.GetComponent<SpriteRenderer>().sprite = lagrimas[UnityEngine.Random.Range(0, lagrimas.Length)];
            gota.alturaAgua = transform.position.y + .15f;
            var proyectil = gota.GetComponent<Proyectil>();
            lagrimasEmitidas++;
            proyectil.parreable = materialLagrimaRosa && lagrimasEmitidas % Mathf.Max(2, cadaLagrimasRosa) == 0;
            if (proyectil.parreable) gota.GetComponent<SpriteRenderer>().sharedMaterial = materialLagrimaRosa;
            proyectil.danio = danioLagrimas;
            proyectil.duracion = (camara.orthographicSize * 2 + 3) / Mathf.Max(.2f, velocidadLagrimas) + 1;
            proyectil.PrepararDireccion(Vector2.down, velocidadLagrimas);
        }
    }
    public void Morir()
    {
        if (Muriendo || estado == Estado.Final) return;
        Muriendo = true; retencionMosquito = 0;
        foreach (var col in GetComponentsInChildren<Collider2D>()) col.enabled = false;
        if (ataques) { ataques.gameObject.SetActive(false); Destroy(ataques.gameObject); }
        Cambiar(Estado.Derrota, 6);
    }
    void LateUpdate()
    {
        if (!temblandoFase || !camara || Time.timeScale == 0) return;
        float duracion = datos.animaciones[4].totalTicks / (float)datos.timelineFps;
        float t = (float)reloj;
        float fuerza = intensidadTemblorFase * Mathf.Sin(Mathf.Clamp01(t / duracion) * Mathf.PI);
        camara.transform.localPosition = origenCamaraFase + new Vector3(Mathf.Sin(t * 61), Mathf.Sin(t * 83) * .7f, 0) * fuerza;
    }
    void RestaurarCamaraFase()
    {
        if (temblandoFase && camara) camara.transform.localPosition = origenCamaraFase;
        temblandoFase = false;
    }
    void OnDisable() => RestaurarCamaraFase();
    void OnDestroy() { RestaurarCamaraFase(); if (ataques) Destroy(ataques.gameObject); }
}


