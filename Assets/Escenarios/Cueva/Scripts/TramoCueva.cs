using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public sealed class TramoCueva : MonoBehaviour
{
    [Header("Arte definitivo")]
    public Sprite fondo;
    public EntradaCueva entradaPrefab;
    public GameObject techoPrefab, sueloPrefab;
    public EstalactitaCueva estalactitaPrefab;
    public Material materialCueva, materialIris;
    [Header("Entrada voluntaria")]
    [Min(.1f)] public float velocidadAparicion = 3f;
    [Min(.5f)] public float duracionTransicion = 1.5f;
    [Range(0, .25f)] public float acercamientoCamara = .12f;
    [Header("Recorrido interior")]
    [Min(0)] public float velocidadRecorrido = .85f;
    [Range(.15f, .4f)] public float alturaTecho = .195f;
    [Min(.01f)] public float escalaVerticalTecho = .3f;
    [Header("Caidas individuales")]
    [Range(3, 20)] public int cantidadEstalactitas = 12;
    [Min(0)] public float alturaEstalactitas = 5.22f;
    [Min(.35f)] public float intervaloMinimoCaidas = .65f;
    [Min(.35f)] public float intervaloMaximoCaidas = 1.1f;
    [Min(.6f)] public float duracionAviso = .7f;
    [Range(.02f, .2f)] public float amplitudAviso = .075f;
    [Min(.5f)] public float velocidadCaida = 6.5f;
    [Min(1)] public int danioEstalactita = 1;
    [Min(0)] public float tiempoDesaparicionImpacto = .2f;
    [Header("Iluminacion interior")]
    [Range(.15f, 1)] public float luzAmbienteInterior = .48f;
    [Range(.2f, 3)] public float intensidadLuzAnton = 1.15f;
    [Min(1)] public float radioLuzAnton = 4.2f;
    [Header("Ambiente sonoro")]
    [Tooltip("Opcional. Sin clip, se conserva la musica del nivel a menor volumen.")]
    public AudioClip ambienteCueva;
    [Range(0, 1)] public float volumenBosqueInterior = .55f;
    [Range(0, 1)] public float volumenAmbienteCueva = .5f;

    enum Estado { SinPreparar, Aparicion, EsperandoJugador, CerrandoIris, AbriendoIris, Interior, CombateJefe, Detenido }
    Estado estado;
    readonly List<SpriteRenderer> exteriores = new();
    readonly List<Color> coloresExterior = new();
    readonly List<int> ordenesExterior = new();
    readonly List<EstalactitaCueva> estalactitas = new();
    readonly List<Transform> paneles = new();
    CapaBosqueNocturno[] capas;
    EntradaCueva entrada;
    EstalactitaCueva activa;
    SpriteRenderer agua, imagenJugador;
    Color colorAgua, colorJugador;
    int ordenAgua;
    Camera camara;
    Vida jugador;
    JefeSapo jefe;
    Vida vidaJefe;
    AbejaControl control;
    PoderAbeja poder;
    Rigidbody2D cuerpo;
    Light2D ambiental, luzAnton;
    AudioSource musicaBosque, sonidoCueva;
    float luzOriginal, volumenOriginal, tiempo, ancho, alto, siguienteCaida, tamanoCamara;
    Vector3 centro, posicionCamara, posicionAntesEntrada;
    bool controlBloqueado, controlAnterior, poderAnterior, simulacionAnterior, invencibleAnterior, interiorCreado;
    GameObject lienzoIris;
    Material iris;

    public bool InteriorListo => estado == Estado.Interior || estado == Estado.CombateJefe || estado == Estado.Detenido;
    public bool Detenido => estado == Estado.Detenido;
    public bool PeligrosSuspendidos => Detenido ||
        (estado == Estado.CombateJefe && (!vidaJefe || vidaJefe.Derrotado || !jefe || jefe.Presentacion));
    public float VelocidadDesplazamiento => estado == Estado.Interior ? velocidadRecorrido : 0;
    public bool EntradaDisponible => estado == Estado.EsperandoJugador;
    public bool TransicionEnCurso => estado == Estado.CerrandoIris || estado == Estado.AbriendoIris;

    public void Preparar(CapaBosqueNocturno[] existentes)
    {
        if (estado != Estado.SinPreparar) return;
        camara = Camera.main;
        jugador = FindAnyObjectByType<Partida>().abeja;
        capas = existentes;
        centro = camara.transform.position; centro.z = 0;
        alto = camara.orthographicSize * 2; ancho = alto * camara.aspect;
        foreach (var capa in capas)
        {
            if (!capa) continue;
            var sr = capa.GetComponent<SpriteRenderer>();
            if (sr.sharedMaterial.shader.name == "Anthophilia/AguaNocturna")
            { agua = sr; colorAgua = sr.color; ordenAgua = sr.sortingOrder; continue; }
            exteriores.Add(sr); coloresExterior.Add(sr.color); ordenesExterior.Add(sr.sortingOrder);
            // La vegetacion del bosque no se dibuja encima de la roca de la entrada.
            if (sr.sortingOrder > 5) sr.sortingOrder = 3;
        }
        foreach (var luz in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            if (luz.lightType == Light2D.LightType.Global) { ambiental = luz; luzOriginal = luz.intensity; break; }
        var menu = FindAnyObjectByType<MenuAnthophilia>();
        if (menu) musicaBosque = menu.GetComponent<AudioSource>();
        if (musicaBosque) volumenOriginal = musicaBosque.volume;
        entrada = Instantiate(entradaPrefab, transform);
        entrada.name = "Entrada de la cueva - abertura";
        float escala = ancho / fondo.bounds.size.x;
        entrada.transform.localScale = Vector3.one * escala;
        entrada.transform.position = centro + Vector3.right * ancho;
        entrada.Preparar(this);
        estado = Estado.Aparicion;
    }

    void Update()
    {
        if (!jugador || Time.timeScale == 0 || jugador.Derrotado) return;
        if (estado == Estado.Aparicion)
        {
            entrada.transform.position = Vector3.MoveTowards(entrada.transform.position, centro, velocidadAparicion * Time.deltaTime);
            if ((entrada.transform.position - centro).sqrMagnitude < .0001f)
            {
                estado = Estado.EsperandoJugador;
                entrada.Armar(true);
                foreach (var capa in capas) if (capa) capa.DetenerAvance();
            }
            return;
        }
        if (interiorCreado) ActualizarLuz();
        if (estado != Estado.Interior && estado != Estado.CombateJefe) return;
        if (estado == Estado.CombateJefe && (!vidaJefe || vidaJefe.Derrotado)) { Detener(); return; }
        if (PeligrosSuspendidos) return;
        tiempo += Time.deltaTime;
        float paso = VelocidadDesplazamiento * Time.deltaTime;
        foreach (var panel in paneles)
        {
            panel.position += Vector3.left * paso;
            if (panel.position.x < centro.x - ancho * 1.5f)
            {
                panel.position += Vector3.right * ancho * 3;
                var escala = panel.localScale; escala.x = -escala.x; panel.localScale = escala;
            }
        }
        foreach (var e in estalactitas) e.Avanzar(-paso, centro.x - ancho * .6f, ancho * 1.2f);
        if (activa)
        {
            if (activa.Ocupada) return;
            activa = null;
            siguienteCaida = tiempo + Random.Range(Mathf.Max(.35f, intervaloMinimoCaidas), Mathf.Max(.35f, intervaloMinimoCaidas, intervaloMaximoCaidas));
        }
        if (tiempo < siguienteCaida) return;
        int inicio = Random.Range(0, estalactitas.Count);
        for (int i = 0; i < estalactitas.Count; i++)
        {
            var e = estalactitas[(inicio + i) % estalactitas.Count];
            if (!e.Disponible || Mathf.Abs(e.transform.position.x - centro.x) > ancho * .43f) continue;
            if (Vector2.Distance(e.transform.position, jugador.transform.position) < 2f) continue;
            activa = e; e.Avisar(); break;
        }
        if (!activa) siguienteCaida = tiempo + .35f;
    }

    public bool IntentarEntrar(Vida candidato)
    {
        if (!EntradaDisponible || candidato != jugador || jugador.Derrotado || Time.timeScale == 0) return false;
        estado = Estado.CerrandoIris;
        entrada.Armar(false);
        StartCoroutine(Transitar());
        return true;
    }

    IEnumerator Transitar()
    {
        control = jugador.GetComponent<AbejaControl>(); poder = jugador.GetComponent<PoderAbeja>();
        cuerpo = jugador.GetComponent<Rigidbody2D>(); imagenJugador = jugador.GetComponent<SpriteRenderer>();
        controlAnterior = control.enabled; poderAnterior = poder.enabled;
        simulacionAnterior = cuerpo.simulated; invencibleAnterior = jugador.invencible;
        colorJugador = imagenJugador.color; posicionAntesEntrada = jugador.transform.position;
        posicionCamara = camara.transform.position; tamanoCamara = camara.orthographicSize;
        controlBloqueado = true;
        control.enabled = poder.enabled = false; cuerpo.linearVelocity = Vector2.zero; cuerpo.simulated = false;
        jugador.invencible = true;
        CrearIris();
        Vector3 abertura = entrada.Abertura.position;
        Vector3 destino = abertura + Vector3.right * .55f;
        float mitad = Mathf.Max(.5f, duracionTransicion) * .5f;
        for (float t = 0; t < mitad; t += Time.deltaTime)
        {
            float f = Mathf.SmoothStep(0, 1, t / mitad);
            jugador.transform.position = Vector3.Lerp(posicionAntesEntrada, destino, f);
            camara.transform.position = Vector3.Lerp(posicionCamara, new Vector3(abertura.x, abertura.y, posicionCamara.z), f * .18f);
            camara.orthographicSize = tamanoCamara * (1 - acercamientoCamara * f);
            imagenJugador.color = Color.Lerp(colorJugador, new Color(0, 0, 0, 0), f);
            if (musicaBosque) musicaBosque.volume = Mathf.Lerp(volumenOriginal, volumenOriginal * volumenBosqueInterior, f);
            DibujarIris(abertura, 1 - f);
            yield return null;
        }
        DibujarIris(abertura, 0);
        // Garantiza un fotograma completamente negro antes de cambiar el escenario.
        yield return null;
        camara.transform.position = posicionCamara; camara.orthographicSize = tamanoCamara;
        entrada.gameObject.SetActive(false);
        CrearInterior();
        jugador.transform.position = centro + new Vector3(-ancho * .3f, 0, 0);
        imagenJugador.color = colorJugador;
        estado = Estado.AbriendoIris;
        Vector3 puntoInterior = jugador.transform.position;
        for (float t = 0; t < mitad; t += Time.deltaTime)
        {
            float f = Mathf.SmoothStep(0, 1, t / mitad);
            DibujarIris(puntoInterior, f);
            if (sonidoCueva) sonidoCueva.volume = volumenAmbienteCueva * f;
            yield return null;
        }
        OcultarIris();
        RestaurarControl();
        tiempo = 0; siguienteCaida = 1f;
        estado = Estado.Interior;
    }

    void CrearIris()
    {
        iris = new Material(materialIris);
        lienzoIris = new GameObject("Transicion iris negro", typeof(RectTransform), typeof(Canvas));
        lienzoIris.transform.SetParent(transform, false);
        var canvas = lienzoIris.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 50;
        var pantalla = new GameObject("Iris", typeof(RectTransform), typeof(UnityEngine.UI.RawImage));
        pantalla.transform.SetParent(lienzoIris.transform, false);
        var rect = pantalla.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var imagen = pantalla.GetComponent<UnityEngine.UI.RawImage>(); imagen.material = iris; imagen.raycastTarget = false;
        DibujarIris(entrada.Abertura.position, 1);
    }

    void DibujarIris(Vector3 foco, float apertura)
    {
        Vector3 uv = camara.WorldToViewportPoint(foco);
        iris.SetVector("_Centro", new Vector4(uv.x, uv.y, 0, 0));
        iris.SetFloat("_Aspecto", camara.aspect);
        iris.SetFloat("_Radio", apertura * (Mathf.Sqrt(camara.aspect * camara.aspect + 1) + .1f));
    }

    void CrearInterior()
    {
        interiorCreado = true;
        foreach (var sr in exteriores) if (sr) { var c = sr.color; c.a = 0; sr.color = c; }
        if (agua) { var c = colorAgua * .6f; c.a = colorAgua.a; agua.color = c; agua.sortingOrder = -12; }
        Imagen("Fondo interior", fondo, -15, centro, Mathf.Max(ancho / fondo.bounds.size.x, alto / fondo.bounds.size.y));
        float escala = ancho / fondo.bounds.size.x;
        for (int i = -1; i <= 1; i++)
        {
            CrearBorde(techoPrefab, "Techo decorativo", i, alto * alturaTecho, escala, escalaVerticalTecho);
            CrearBorde(sueloPrefab, "Suelo decorativo", i, -alto * .27f, escala, escala);
        }
        var luzGO = new GameObject("Luz calida de Anton"); luzGO.transform.SetParent(jugador.transform, false);
        luzAnton = luzGO.AddComponent<Light2D>(); luzAnton.lightType = Light2D.LightType.Point;
        luzAnton.color = new Color(1f, .84f, .5f); luzAnton.pointLightInnerRadius = .6f;
        ActualizarLuz();
        int cantidad = Mathf.Clamp(cantidadEstalactitas, 3, 20);
        for (int i = 0; i < cantidad; i++)
        {
            var e = Instantiate(estalactitaPrefab, transform); e.name = "Estalactita " + (i + 1);
            e.transform.position = centro + new Vector3(Mathf.Lerp(-ancho * .42f, ancho * .42f, i / (float)(cantidad - 1)), alturaEstalactitas, 0);
            e.Preparar(this, jugador, centro.y - alto * .5f - .15f); estalactitas.Add(e);
        }
        if (ambienteCueva)
        {
            sonidoCueva = gameObject.AddComponent<AudioSource>(); sonidoCueva.clip = ambienteCueva;
            sonidoCueva.loop = true; sonidoCueva.volume = 0; sonidoCueva.Play();
        }
    }

    void ActualizarLuz()
    {
        if (ambiental) ambiental.intensity = luzAmbienteInterior;
        if (luzAnton) { luzAnton.intensity = intensidadLuzAnton; luzAnton.pointLightOuterRadius = radioLuzAnton; }
    }

    void Imagen(string nombre, Sprite sprite, int orden, Vector3 pos, float escala)
    {
        var go = new GameObject(nombre); go.transform.SetParent(transform, false); go.transform.position = pos;
        go.transform.localScale = Vector3.one * escala;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sharedMaterial = materialCueva; sr.sortingOrder = orden;
    }

    void CrearBorde(GameObject prefab, string nombre, int indice, float y, float escala, float escalaY)
    {
        var go = Instantiate(prefab, transform); go.name = nombre + " " + (indice + 2);
        go.transform.position = centro + new Vector3(indice * ancho, y, 0);
        go.transform.localScale = new Vector3(indice % 2 == 0 ? escala : -escala, escalaY, escala);
        paneles.Add(go.transform);
    }

    public void IniciarCombateJefe(JefeSapo enemigo)
    {
        jefe = enemigo; vidaJefe = enemigo.GetComponent<Vida>();
        estado = Estado.CombateJefe;
        // La presentacion se mantiene despejada; las caidas vuelven al recuperar el control.
        foreach (var e in estalactitas) if (e) e.VolverAlTecho();
        activa = null;
        siguienteCaida = tiempo + Mathf.Max(1f, intervaloMinimoCaidas);
        if (musicaBosque) musicaBosque.volume = volumenOriginal;
        if (sonidoCueva) sonidoCueva.Stop();
    }

    public void Detener()
    {
        estado = Estado.Detenido;
        foreach (var e in estalactitas) if (e) e.Retirar();
        if (musicaBosque) musicaBosque.volume = volumenOriginal;
        if (sonidoCueva) sonidoCueva.Stop();
    }

    void RestaurarControl()
    {
        if (!controlBloqueado) return;
        controlBloqueado = false;
        if (camara) { camara.transform.position = posicionCamara; camara.orthographicSize = tamanoCamara; }
        if (imagenJugador) imagenJugador.color = colorJugador;
        if (cuerpo) { cuerpo.position = jugador.transform.position; cuerpo.linearVelocity = Vector2.zero; cuerpo.simulated = simulacionAnterior; }
        if (control) control.enabled = controlAnterior;
        if (poder) poder.enabled = poderAnterior;
        if (jugador) jugador.invencible = invencibleAnterior;
    }

    void OcultarIris()
    {
        if (lienzoIris) { lienzoIris.SetActive(false); Destroy(lienzoIris); }
        if (iris) { Destroy(iris); iris = null; }
    }

    void OnDisable()
    {
        if (!TransicionEnCurso) return;
        StopAllCoroutines();
        if (!interiorCreado && jugador) jugador.transform.position = posicionAntesEntrada;
        RestaurarControl(); OcultarIris();
        estado = interiorCreado ? Estado.Interior : Estado.EsperandoJugador;
        if (entrada && !interiorCreado) entrada.Armar(true);
    }

    void OnDestroy()
    {
        RestaurarControl(); OcultarIris();
        if (luzAnton) Destroy(luzAnton.gameObject);
        if (ambiental) ambiental.intensity = luzOriginal;
        if (musicaBosque) musicaBosque.volume = volumenOriginal;
        if (agua) { agua.color = colorAgua; agua.sortingOrder = ordenAgua; }
        for (int i = 0; i < exteriores.Count; i++) if (exteriores[i])
        { exteriores[i].color = coloresExterior[i]; exteriores[i].sortingOrder = ordenesExterior[i]; }
    }
}
