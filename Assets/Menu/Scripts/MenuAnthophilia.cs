using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UI = UnityEngine.UI;

public sealed class MenuAnthophilia : MonoBehaviour
{
    [SerializeField] private bool inicio;
    [SerializeField] private Texture2D[] capasBosque;
    [SerializeField] private AudioClip musicaColmena;
    [SerializeField] private Texture2D[] anton;
    private Partida partida;

    private const string EscenaInicio = "MenuPrincipal";
    private const string EscenaTutorial = "Tutorial";
    private const string EscenaJuego = "SampleScene";
    private const string Prefijo = "Anthophilia.";
    private static readonly Color Tinta = new Color32(14, 22, 27, 255);
    private static readonly Color PanelBosque = new Color32(30, 49, 53, 255);
    private static readonly Color Crema = new Color32(250, 238, 201, 255);
    private static readonly Color Verde = new Color32(189, 207, 155, 255);

    private RectTransform lienzo;
    private CanvasGroup portada, pausa, ajustes, actual;
    private UI.Selectable focoAnterior;
    private UI.RawImage retrato;
    private Sprite papel;
    private bool ocupado;
    private float escalaAnterior;
    private (int ancho, int alto)[] resoluciones;
    private int resolucion;
    private bool completa;
    private AudioSource musica;
    private AudioClip tema;
    private InputAction escape;
    public void IniciarMusicaJefe()
    {
        var clip = Resources.Load<AudioClip>("EntregaNoviembre/MusicaJefe");
        if (!clip || !musica) return;
        musica.Stop(); musica.clip = clip; musica.loop = true; musica.Play();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegistrarCarga()
    {
        SceneManager.sceneLoaded -= AgregarPausa;
        SceneManager.sceneLoaded += AgregarPausa;
    }

    private static void AgregarPausa(Scene escena, LoadSceneMode modo)
    {
        if (escena.name != EscenaJuego) return;
        new GameObject("MenuAnthophilia").AddComponent<MenuAnthophilia>();
    }

    private void Awake()
    {
        if (inicio) Time.timeScale = 1f;
        else partida = FindAnyObjectByType<Partida>();
        if (EventSystem.current == null && FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvas = new GameObject("Menús", typeof(RectTransform), typeof(Canvas),
            typeof(UI.CanvasScaler), typeof(UI.GraphicRaycaster));
        canvas.transform.SetParent(transform, false);
        var capa = canvas.GetComponent<Canvas>();
        capa.renderMode = RenderMode.ScreenSpaceOverlay;
        capa.sortingOrder = 100;
        var escalador = canvas.GetComponent<UI.CanvasScaler>();
        escalador.uiScaleMode = UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1280, 720);
        escalador.screenMatchMode = UI.CanvasScaler.ScreenMatchMode.Expand;
        lienzo = (RectTransform)canvas.transform;
        papel = CrearFormaRedondeada();

        ConfigurarPantalla();
        AudioListener.volume = Leer("General", 1f);
        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true;
        musica.ignoreListenerPause = true;
        musica.volume = Leer("Musica", .65f);
        AudioClip nivel = !inicio ? Resources.Load<AudioClip>("Audio/MusicaNivelUno") : null;
        if (nivel == null && (!inicio || musicaColmena == null))
            tema = AudioAnthophilia.CrearTema();
        musica.clip = nivel != null ? nivel : tema != null ? tema : musicaColmena;
        musica.Play();

        if (inicio) CrearPortada();
        else CrearPausa();
        CrearAjustes();
        if (inicio) ConfigurarNavegacion(portada);
        else ConfigurarNavegacion(pausa);
        ConfigurarNavegacion(ajustes);
        var eventos = FindAnyObjectByType<InputSystemUIInputModule>();
        if (eventos != null) eventos.deselectOnBackgroundClick = false;
    }

    private static void ConfigurarNavegacion(CanvasGroup panel)
    {
        var controles = panel.GetComponentsInChildren<UI.Selectable>(true);
        for (int i = 0; i < controles.Length; i++)
        {
            controles[i].navigation = new UI.Navigation
            {
                mode = UI.Navigation.Mode.Explicit,
                selectOnUp = controles[(i + controles.Length - 1) % controles.Length],
                selectOnDown = controles[(i + 1) % controles.Length]
            };
        }
    }

    private void OnEnable()
    {
        escape ??= new InputAction("Pausa y volver", InputActionType.Button, "<Keyboard>/escape");
        escape.performed += PulsarEscape;
        escape.Enable();
    }

    private void OnDisable()
    {
        escape.performed -= PulsarEscape;
        escape.Disable();
    }

    private void Start()
    {
        if (inicio) Cambiar(portada);
    }

    private void Update()
    {
        if (retrato == null) return;
        float tiempo = Time.unscaledTime;
        retrato.rectTransform.anchoredPosition = new Vector2(
            274 + 12 * Mathf.Sin(tiempo * .95f), 28 + 9 * Mathf.Sin(tiempo * 1.6f));
        retrato.rectTransform.localRotation = Quaternion.Euler(0, 0, 3 * Mathf.Sin(tiempo * 1.6f));
        retrato.texture = anton[Mathf.FloorToInt(tiempo * 16f) % anton.Length];
    }

    private void PulsarEscape(InputAction.CallbackContext contexto)
    {
        if (ocupado) return;
        if (actual == ajustes) Volver();
        else if (!inicio && actual == pausa) Continuar();
        else if (!inicio && actual == null)
        {
            escalaAnterior = Time.timeScale;
            Time.timeScale = 0f;
            if (partida != null) partida.MenuAbierto = true;
            Cambiar(pausa);
        }
    }

    private void CrearPortada()
    {
        var fondo = Imagen("Fondo del bosque", lienzo, Tinta);
        Estirar(fondo.rectTransform);
        foreach (var textura in capasBosque ?? Array.Empty<Texture2D>())
        {
            if (textura == null) continue;
            var capa = Caja(textura.name, fondo.transform, 0, 0, 0, 0).gameObject.AddComponent<UI.RawImage>();
            Estirar(capa.rectTransform);
            capa.texture = textura;
            capa.raycastTarget = false;
        }

        portada = Panel("Portada", false);
        var p = portada.transform;
        var marco = Caja("Menú de inicio", p, -287, 0, 0, 0);
        Marco(marco, 522, 460, "Anthophilia");
        Boton("Jugar", marco, 0, 30, 330, () => Cargar(EscenaTutorial));
        Boton("Ajustes", marco, 0, -42, 330, AbrirAjustes);
        Boton("Salir", marco, 0, -114, 330, Salir);

        if (anton != null && anton.Length > 0)
        {
            float aspecto = (float)anton[0].width / anton[0].height;
            retrato = Caja("Anton Mellis", p, 274, 28, 350, 350 / aspecto)
                .gameObject.AddComponent<UI.RawImage>();
            retrato.texture = anton[0];
            retrato.raycastTarget = false;
        }
    }

    private void CrearPausa()
    {
        pausa = Panel("Pausa", true);
        var p = pausa.transform;
        Marco(p, 460, 458, "Pausa");
        Boton("Continuar", p, 0, 40, 360, Continuar);
        Boton("Reiniciar", p, 0, -30, 360, () => Cargar(SceneManager.GetActiveScene().name));
        Boton("Ajustes", p, 0, -100, 360, AbrirAjustes);
        Boton("Menú", p, 0, -170, 360, () => Cargar(EscenaInicio));

    }

    private void CrearAjustes()
    {
        ajustes = Panel("Ajustes", true);
        var p = ajustes.transform;
        Marco(p, 610, 600, "Ajustes");
        Deslizador(p, 89, "Volumen general", "General", 1f, v => AudioListener.volume = v);
        Deslizador(p, 22, "Volumen de música", "Musica", .65f, v => musica.volume = v);
        Deslizador(p, -45, "Efectos de sonido", "Efectos", .8f, _ => AudioAnthophilia.Reproducir("Prueba"));
        TMP_Text modo = null;
        modo = Boton(completa ? "Pantalla completa" : "Modo ventana", p, 0, -117, 482, () =>
        {
            completa = !completa;
            modo.text = completa ? "Pantalla completa" : "Modo ventana";
            AplicarPantalla();
        });
        TMP_Text calidad = null;
        calidad = Boton(EtiquetaResolucion(), p, 0, -183, 482, () =>
        {
            resolucion = (resolucion + 1) % resoluciones.Length;
            calidad.text = EtiquetaResolucion();
            AplicarPantalla();
        });
        Boton("Volver", p, 0, -251, 282, Volver);
    }

    private void Marco(Transform p, float ancho, float alto, string titulo)
    {
        var marco = Caja("Titulo ilustrado", p, 0, alto / 2 - 64, ancho - 40, 120);
        ArteMenuMiel.Crear(marco, ancho - 40, 120, true);
        Texto(titulo.ToUpperInvariant(), marco, 0, -3, ancho - 90, 60, 38, Color.white, true);
    }
    private void Deslizador(Transform p, float y, string etiqueta, string clave, float inicial, Action<float> aplicar)
    {
        var nombre = Texto(etiqueta, p, -151, y, 238, 36, 22, Crema);
        nombre.alignment = TextAlignmentOptions.MidlineLeft;
        var valor = Texto("", p, 246, y, 64, 36, 20, Verde);
        var rect = Caja(etiqueta, p, 104, y, 210, 42);
        var pista = Imagen("Pista", rect, new Color32(207, 153, 24, 255), 0, 0, 210, 12, papel);
        pista.raycastTarget = true;
        var recorrido = Caja("Recorrido", rect, 0, 0, 186, 26);
        var mango = Imagen("Mango", recorrido, new Color32(230, 172, 30, 255), 0, 0, 24, 0, papel);
        mango.sprite = ArteMenuMiel.Recorte("Ajustes", 1258, 329, 51, 51);
        mango.color = Color.white; mango.type = UI.Image.Type.Simple;
        mango.raycastTarget = true;
        var slider = rect.gameObject.AddComponent<UI.Slider>();
        slider.handleRect = mango.rectTransform;
        slider.targetGraphic = mango;
        slider.maxValue = 20;
        slider.wholeNumbers = true;
        slider.colors = UI.ColorBlock.defaultColorBlock;
        slider.value = Mathf.Round(Leer(clave, inicial) * 20f);
        valor.text = $"{slider.value * 5:0}%";
        slider.onValueChanged.AddListener(v =>
        {
            float nivel = v / 20f;
            PlayerPrefs.SetFloat(Prefijo + clave, nivel);
            valor.text = $"{v * 5:0}%";
            aplicar(nivel);
        });
    }

    private void ConfigurarPantalla()
    {
        resoluciones = Screen.resolutions.Select(r => (r.width, r.height)).Distinct()
            .OrderBy(r => r.width).ThenBy(r => r.height).ToArray();
        if (resoluciones.Length == 0) resoluciones = new[] { (Screen.width, Screen.height) };
        int ancho = PlayerPrefs.GetInt(Prefijo + "Ancho", Screen.width);
        int alto = PlayerPrefs.GetInt(Prefijo + "Alto", Screen.height);
        resolucion = Array.FindIndex(resoluciones, r => r == (ancho, alto));
        if (resolucion < 0)
            resolucion = Enumerable.Range(0, resoluciones.Length)
                .OrderBy(i => Mathf.Abs(resoluciones[i].ancho - ancho) + Mathf.Abs(resoluciones[i].alto - alto)).First();
        completa = PlayerPrefs.GetInt(Prefijo + "Completa", Screen.fullScreen ? 1 : 0) == 1;
        if (inicio && PlayerPrefs.HasKey(Prefijo + "Ancho")) AplicarPantalla();
    }

    private string EtiquetaResolucion() => $"{resoluciones[resolucion].ancho} × {resoluciones[resolucion].alto}   ›";

    private void AplicarPantalla()
    {
        var (ancho, alto) = resoluciones[resolucion];
        if (!Application.isEditor)
            Screen.SetResolution(ancho, alto, completa ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        PlayerPrefs.SetInt(Prefijo + "Completa", completa ? 1 : 0);
        PlayerPrefs.SetInt(Prefijo + "Ancho", ancho);
        PlayerPrefs.SetInt(Prefijo + "Alto", alto);
        PlayerPrefs.Save();
    }

    private void AbrirAjustes()
    {
        var seleccionado = EventSystem.current?.currentSelectedGameObject;
        focoAnterior = seleccionado != null ? seleccionado.GetComponent<UI.Selectable>() : null;
        Cambiar(ajustes);
    }

    private void Volver()
    {
        PlayerPrefs.Save();
        Cambiar(inicio ? portada : pausa, focoAnterior);
    }

    private void Continuar()
    {
        Cambiar(null, alTerminar: () =>
        {
            if (partida != null) partida.MenuAbierto = false;
            Time.timeScale = escalaAnterior;
        });
    }

    private void Cargar(string escena)
    {
        Cambiar(null, alTerminar: () =>
        {
            PlayerPrefs.Save();
            Time.timeScale = 1f;
            SceneManager.LoadScene(escena);
        });
    }

    private void Salir()
    {
        Cambiar(null, alTerminar: () =>
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    private void Cambiar(CanvasGroup destino, UI.Selectable foco = null, Action alTerminar = null)
    {
        if (!ocupado) StartCoroutine(Transicion(destino, foco, alTerminar));
    }

    private IEnumerator Transicion(CanvasGroup destino, UI.Selectable foco, Action alTerminar)
    {
        ocupado = true;
        EventSystem.current?.SetSelectedGameObject(null);
        if (actual != null)
        {
            actual.interactable = false;
            yield return Fundido(actual, 1f, 0f);
            actual.gameObject.SetActive(false);
        }
        if (inicio && destino == null)
            yield return CerrarPortada();

        actual = destino;
        if (actual != null)
        {
            actual.alpha = 0f;
            actual.gameObject.SetActive(true);
            yield return Fundido(actual, 0f, 1f);
            actual.interactable = true;
            (foco != null ? foco : actual.GetComponentInChildren<UI.Selectable>())?.Select();
        }
        ocupado = false;
        alTerminar?.Invoke();
    }

    private IEnumerator CerrarPortada()
    {
        var velo = Imagen("Fundido de salida", lienzo, Color.clear);
        Estirar(velo.rectTransform);
        velo.raycastTarget = true;
        float volumen = musica.volume;
        float comienzo = Time.unscaledTime;
        while (Time.unscaledTime - comienzo < .46f)
        {
            float avance = Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - comienzo) / .46f);
            velo.color = new Color(0, 0, 0, avance);
            musica.volume = volumen * (1f - avance);
            yield return null;
        }
        velo.color = Color.black;
        musica.volume = 0f;
    }

    private static IEnumerator Fundido(CanvasGroup grupo, float desde, float hasta)
    {
        float inicio = Time.unscaledTime;
        while (Time.unscaledTime - inicio < .16f)
        {
            float t = (Time.unscaledTime - inicio) / .16f;
            grupo.alpha = Mathf.SmoothStep(desde, hasta, t);
            yield return null;
        }
        grupo.alpha = hasta;
    }

    private CanvasGroup Panel(string nombre, bool oscurecer)
    {
        var rect = Caja(nombre, lienzo, 0, 0, 0, 0);
        Estirar(rect);
        if (oscurecer)
        {
            var velo = Imagen("Velo", rect, new Color32(8, 14, 25, 208));
            Estirar(velo.rectTransform);
            velo.raycastTarget = true;
        }
        var grupo = rect.gameObject.AddComponent<CanvasGroup>();
        grupo.interactable = false;
        rect.gameObject.SetActive(false);
        return grupo;
    }

    private TMP_Text Boton(string texto, Transform p, float x, float y, float ancho, Action accion)
    {
        var baseBoton = Caja(texto, p, x, y, ancho, 58);
        var cara = ArteMenuMiel.Crear(baseBoton, ancho, 100, false);
        var rotulo = Texto(texto, cara.transform, 4, -1, ancho - 65, 45, 21, new Color32(40, 30, 12, 255));
        var boton = baseBoton.gameObject.AddComponent<UI.Button>();
        boton.targetGraphic = cara;
        boton.transition = UI.Selectable.Transition.None;
        boton.colors = Colores();
        var animacion = baseBoton.gameObject.AddComponent<BotonAnthophilia>();
        animacion.Configurar(cara.rectTransform);
        boton.onClick.AddListener(() =>
        {
            if (ocupado) return;
            AudioAnthophilia.Reproducir("Menú", true);
            accion();
        });
        return rotulo;
    }

    private static UI.ColorBlock Colores()
    {
        var colores = UI.ColorBlock.defaultColorBlock;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color32(255, 240, 175, 255);
        colores.selectedColor = colores.highlightedColor;
        colores.pressedColor = new Color32(220, 180, 90, 255);
        colores.fadeDuration = .12f;
        return colores;
    }

    private static TMP_Text Texto(string texto, Transform p, float x, float y,
        float ancho, float alto, float tamano, Color color, bool enfasis = false)
    {
        var tmp = Caja(texto, p, x, y, ancho, alto).gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = texto;
        var fuente = Resources.Load<TMP_FontAsset>("EntregaNoviembre/Ethnocentric SDF");
        if (fuente) tmp.font = fuente;
        tmp.enableAutoSizing = true; tmp.fontSizeMin = 12; tmp.fontSizeMax = tamano;
        tmp.fontSize = tamano;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = enfasis ? FontStyles.Bold : FontStyles.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static UI.Image Imagen(string nombre, Transform p, Color color,
        float x = 0, float y = 0, float ancho = 0, float alto = 0, Sprite sprite = null)
    {
        var img = Caja(nombre, p, x, y, ancho, alto).gameObject.AddComponent<UI.Image>();
        img.sprite = sprite;
        img.type = sprite != null && sprite.border.x > 0 ? UI.Image.Type.Sliced : UI.Image.Type.Simple;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static RectTransform Caja(string nombre, Transform padre, float x, float y, float ancho, float alto)
    {
        var rect = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
        rect.SetParent(padre, false);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(ancho, alto);
        return rect;
    }

    private static void Estirar(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Sprite CrearFormaRedondeada()
    {
        const int lado = 64;
        float centro = (lado - 1) * .5f;
        var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.wrapMode = TextureWrapMode.Clamp;
        var pixeles = new Color32[lado * lado];
        for (int y = 0; y < lado; y++)
        for (int x = 0; x < lado; x++)
        {
            float u = Mathf.Abs(x - centro), v = Mathf.Abs(y - centro);
            float distancia = new Vector2(Mathf.Max(0, u - 18), Mathf.Max(0, v - 18)).magnitude - 12;
            pixeles[y * lado + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(.5f - distancia)));
        }
        textura.SetPixels32(pixeles);
        textura.Apply();
        return Sprite.Create(textura, new Rect(0, 0, lado, lado), Vector2.one * .5f, 100f,
            0, SpriteMeshType.FullRect, Vector4.one * 16);
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
        if (musica != null) musica.Stop();
        if (tema != null) Destroy(tema);
        escape?.Dispose();
        if (papel != null) { Destroy(papel.texture); Destroy(papel); }
    }

    public static float Leer(string clave, float inicial) =>
        Mathf.Clamp01(PlayerPrefs.GetFloat(Prefijo + clave, inicial));
}



