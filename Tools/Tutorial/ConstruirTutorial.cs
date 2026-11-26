using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Herramienta de autoría ejecutada una sola vez en el Editor. No forma parte del juego.
public static class ConstruirTutorial
{
    static Scene escena;
    static TMP_FontAsset texto, titulo;
    static Color tinta = new Color32(37, 31, 23, 255);
    static Color miel = new Color32(245, 181, 35, 255);
    static Color papel = new Color32(255, 251, 240, 255);
    static Material linea;
    static TutorialAnthophilia tutorial;

    public static string Ejecutar()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Salir de Play antes de editar.");
        escena = SceneManager.GetSceneByPath("Assets/Scenes/Tutorial.unity");
        if (!escena.IsValid()) escena = EditorSceneManager.OpenScene("Assets/Scenes/Tutorial.unity", OpenSceneMode.Additive);
        if (escena.GetRootGameObjects().Any(x => x.name == "Tutorial - Progresion"))
            throw new InvalidOperationException("Tutorial ya construido: editar los objetos existentes.");
        var origen = SceneManager.GetSceneByPath("Assets/Scenes/SampleScene.unity");
        if (!origen.IsValid()) origen = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Additive);
        SceneManager.SetActiveScene(escena);
        texto = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        titulo = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/EntregaNoviembre/Ethnocentric SDF.asset");
        linea = new Material(Shader.Find("Sprites/Default"));
        AssetDatabase.CreateAsset(linea, "Assets/Tutorial/Arte/LineasTutorial.mat");
        var sistema = Objeto("Tutorial - Progresion");
        tutorial = sistema.AddComponent<TutorialAnthophilia>();
        var actores = Objeto("01 - Anton y camara");
        var cameraGO = escena.GetRootGameObjects().FirstOrDefault(x => x.GetComponent<Camera>());
        if (!cameraGO) cameraGO = Objeto("Main Camera");
        cameraGO.transform.SetParent(actores.transform);
        var camara = cameraGO.GetComponent<Camera>();
        if (!camara) camara = cameraGO.AddComponent<Camera>();
        camara.orthographic = true; camara.orthographicSize = 5;
        camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = Color.white;
        camara.nearClipPlane = .3f; camara.farClipPlane = 100;
        cameraGO.transform.position = new Vector3(0, 0, -10); cameraGO.tag = "MainCamera";
        if (!cameraGO.GetComponent<AudioListener>()) cameraGO.AddComponent<AudioListener>();
        var luz = Objeto("Luz neutra - sprites originales", actores.transform).AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Global; luz.intensity = 1; luz.color = Color.white;
        tutorial.camara = camara;

        // Blanco visible en Scene y Game, sin ilustración de fondo.
        var blanco = GameObject.CreatePrimitive(PrimitiveType.Quad);
        blanco.name = "Lienzo blanco - visible en Scene";
        SceneManager.MoveGameObjectToScene(blanco, escena);
        blanco.transform.SetParent(actores.transform);
        blanco.transform.position = new Vector3(0, 0, 5);
        blanco.transform.localScale = new Vector3(18, 10, 1);
        UnityEngine.Object.DestroyImmediate(blanco.GetComponent<Collider>());
        var blancoMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        blancoMat.SetColor("_BaseColor", Color.white);
        AssetDatabase.CreateAsset(blancoMat, "Assets/Tutorial/Arte/BlancoTutorial.mat");
        blanco.GetComponent<MeshRenderer>().sharedMaterial = blancoMat;

        var fuente = origen.GetRootGameObjects().First(x => x.name == "Abeja");
        var anton = UnityEngine.Object.Instantiate(fuente, actores.transform);
        anton.name = "Anton - practica segura";
        anton.transform.position = new Vector3(-5, .5f);
        tutorial.jugador = anton.GetComponent<Vida>(); tutorial.jugador.invencible = true;
        tutorial.poder = anton.GetComponent<PoderAbeja>();
        tutorial.movimiento = anton.GetComponent<AbejaControl>();
        tutorial.poder.textoPoder = null;
        tutorial.poder.barrasPoder = new Slider[5];
        anton.AddComponent<ContactoTutorial>().tutorial = tutorial;

        var eventosOrigen = origen.GetRootGameObjects().First(x => x.GetComponent<EventSystem>());
        var eventos = UnityEngine.Object.Instantiate(eventosOrigen);
        eventos.name = "EventSystem - Tutorial";
        SceneManager.MoveGameObjectToScene(eventos, escena);

        var lienzo = Objeto("03 - Interfaz y lecciones", null, true);
        var canvas = lienzo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 30;
        var scaler = lienzo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = .5f;
        lienzo.AddComponent<GraphicRaycaster>();
        var ui = lienzo.transform;
        TextoUI("Marca", ui, "ANTHOPHILIA", 40, 663, 360, 32, 22, true);
        TextoUI("Subtitulo", ui, "ESCUELA DE VUELO", 42, 638, 340, 24, 15);
        Rectangulo("Linea del encabezado", ui, 40, 620, 1200, 2, miel);
        tutorial.numeroPaso = TextoUI("Paso actual", ui, "01 / 08", 760, 656, 140, 34, 22, true);
        tutorial.indicadores = new Image[8];
        for (int i = 0; i < 8; i++) tutorial.indicadores[i] = Rectangulo("Progreso " + (i + 1), ui, 477 + i * 31, 665, 23, 7, i == 0 ? miel : new Color(.85f, .84f, .80f));
        tutorial.poder.textoPoder = TextoUI("Carga de miel", ui, "PODER: 0/5", 950, 670, 290, 27, 16);
        for (int i = 0; i < 5; i++)
        {
            var marco = Rectangulo("Miel " + (i + 1), ui, 950 + i * 59, 641, 51, 18, tinta);
            Rectangulo("Vacio", marco.transform, 2, 2, 47, 14, papel);
            var area = RectUI("Area de relleno", marco.transform, 3, 3, 45, 12);
            var relleno = Rectangulo("Miel", area, 0, 0, 45, 12, miel);
            var barra = marco.gameObject.AddComponent<Slider>(); barra.transition = Selectable.Transition.None;
            barra.interactable = false; barra.fillRect = relleno.rectTransform; barra.minValue = 0; barra.maxValue = 1; barra.value = 0;
            tutorial.poder.barrasPoder[i] = barra;
        }
        tutorial.respuesta = TextoUI("Respuesta a la practica", ui, "", 40, 206, 1200, 34, 20);
        tutorial.respuesta.alignment = TextAlignmentOptions.Center;
        TextoUI("Practica segura", ui, "PRÁCTICA SEGURA  ·  Aquí no pierdes corazones. En la aventura, evita los golpes.", 40, 4, 1200, 22, 13).alignment = TextAlignmentOptions.Center;

        var panel = Rectangulo("Tarjeta de instrucciones", ui, 32, 32, 1216, 164, tinta);
        Rectangulo("Papel", panel.transform, 2, 2, 1212, 160, papel);
        tutorial.objetivo = TextoUI("Objetivo del ejercicio", ui, "DESTINOS  0 / 4", 58, 44, 1120, 27, 16, true);
        var mundos = Objeto("02 - Ejercicios editables");
        string[] nombres = { "Movimiento", "Disparo", "Parry", "Especial", "Obstaculos", "Proyectiles", "Contacto", "Aventura" };
        string[] titulos = { "APRENDE A VOLAR", "TU PRIMER DISPARO", "EL SECRETO DEL ROSA", "PODER DE MIEL", "MIRA EL ENTORNO", "ESQUIVA SUS PROYECTILES", "CUIDADO CON EL CONTACTO", "¡LISTO PARA LA AVENTURA!" };
        string[] descripciones = {
            "Muévete en las cuatro direcciones.\nVisita los cuatro círculos y toma confianza.",
            "Mantén ESPACIO para disparar hacia delante.\nApunta al mosquito y derríbalo.",
            "Solo los elementos ROSAS permiten parry.\nPulsa justo al tocarlos: te proteges y ganas miel.",
            "Acertar disparos y hacer parry llena tu miel.\nCon la barra llena, usa tu ataque especial.",
            "Las estalactitas tiemblan antes de caer.\nEspera el momento y llega al círculo de META.",
            "El sapo lanza burbujas: busca los huecos.\nEsquívalas durante 8 segundos seguidos.",
            "El mosquito te persigue y te daña al tocarte.\nDerríbalo o mantén la distancia durante 8 segundos.",
            "Ya sabes volar, disparar, hacer parry y usar tu especial.\n¡Antón está preparado!" };
        string[][] teclas = { new[]{"W", "A", "S", "D"}, new[]{"ESPACIO"}, new[]{"SHIFT IZQ", "J"}, new[]{"E", "K"}, new[]{"W A S D"}, new[]{"W A S D"}, new[]{"W A S D", "ESPACIO"}, new[]{"ENTER"} };
        tutorial.lecciones = new TutorialAnthophilia.Leccion[8];
        for (int i = 0; i < 8; i++)
        {
            var mundo = Objeto($"{i + 1:00} - {nombres[i]}", mundos.transform);
            var inicio = Objeto("Inicio de Anton", mundo.transform); inicio.transform.position = new Vector3(-5, .6f);
            var instrucciones = RectUI($"{i + 1:00} - {nombres[i]}", panel.transform, 0, 0, 1216, 164).gameObject;
            TextoUI("Titulo", instrucciones.transform, $"{i + 1:00}  {titulos[i]}", 26, 111, 1120, 32, 22, true);
            TextoUI("Instruccion", instrucciones.transform, descripciones[i], 26, 45, 790, 60, 21);
            float x = 860;
            for (int k = 0; k < teclas[i].Length; k++)
            {
                string tecla = teclas[i][k];
                float w = tecla.Length == 1 ? 48 : tecla.Length > 6 ? 128 : 112;
                Tecla(instrucciones.transform, tecla, x, 68, w);
                x += w + 11;
            }
            tutorial.lecciones[i] = new TutorialAnthophilia.Leccion { nombre = nombres[i], elementos = mundo, instrucciones = instrucciones, inicioJugador = inicio.transform };
            mundo.SetActive(i == 0); instrucciones.SetActive(i == 0);
        }

        Transform mundo0 = tutorial.lecciones[0].elementos.transform;
        tutorial.marcasMovimiento = new[] {
            Marca("W", mundo0, -5, 2.35f), Marca("A", mundo0, -7, .5f),
            Marca("S", mundo0, -5, -1.25f), Marca("D", mundo0, -3, .5f) };
        TextoMundo("Saludo", mundo0, "¡Hola, Antón!", 3, 1.3f, 5.8f, .6f, 5.3f, true);
        TextoMundo("Invitacion", mundo0, "Un pequeño vuelo antes\nde tu gran aventura.", 3, .3f, 6, 1.2f, 3.2f);

        var mosquito = Enemigo("Objetivo de disparo", tutorial.lecciones[1].elementos.transform, 3, .6f, 0);
        tutorial.objetivoDisparo = mosquito.GetComponent<Vida>();
        TextoMundo("Etiqueta", mosquito.transform.parent, "OBJETIVO", 3, -1.1f, 4, .5f, 2.9f);

        // Variante exclusiva de práctica: misma burbuja y mismo Proyectil, más lenta.
        var rosaOriginal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemigos/Sapo/Prefabs/BurbujaRosaSapo.prefab");
        var rosaTemp = UnityEngine.Object.Instantiate(rosaOriginal);
        var p = rosaTemp.GetComponent<Proyectil>(); p.velocidad = 2.4f; p.duracion = 12; p.parreable = true; p.limpiarAlSalirDePantalla = true;
        var rosaPrefab = PrefabUtility.SaveAsPrefabAsset(rosaTemp, "Assets/Tutorial/Prefabs/BurbujaRosaPractica.prefab");
        UnityEngine.Object.DestroyImmediate(rosaTemp);
        var emisor = Objeto("Emisor de burbujas rosas", tutorial.lecciones[2].elementos.transform);
        emisor.transform.position = new Vector3(6, .6f);
        var rb = emisor.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.gravityScale = 0;
        var disparo = emisor.AddComponent<EnemigoDisparo>(); disparo.velocidadVertical = 0;
        disparo.intervaloDisparo = 2.8f; disparo.probabilidadRosa = 1;
        disparo.balaPrefab = rosaPrefab.GetComponent<Proyectil>(); disparo.puntoDisparo = emisor.transform;
        var muestra = Objeto("Muestra rosa - elemento compatible", emisor.transform);
        var sr = muestra.AddComponent<SpriteRenderer>(); var rosaSR = rosaOriginal.GetComponent<SpriteRenderer>();
        sr.sprite = rosaSR.sprite; sr.sharedMaterial = rosaSR.sharedMaterial;
        muestra.transform.localScale = rosaOriginal.transform.localScale * 1.4f;
        TextoMundo("Etiqueta", emisor.transform.parent, "ROSA = PARRY", 5, 1.65f, 5, .6f, 3.1f);
        tutorial.lecciones[2].inicioJugador.position = new Vector3(-2.5f, .6f);

        var carga = Enemigo("Objetivo resistente - carga tu miel", tutorial.lecciones[3].elementos.transform, 3, .6f, 0);
        carga.GetComponent<Vida>().vidaMaxima = 10000;
        TextoMundo("Etiqueta", carga.transform.parent, "ACERTAR = MIEL", 3, -1.1f, 6, .5f, 3);

        var ajustes = Objeto("Ajustes del peligro existente - sin construir cueva", sistema.transform);
        tutorial.ajustesEstalactitas = ajustes.AddComponent<TramoCueva>();
        tutorial.ajustesEstalactitas.enabled = false;
        tutorial.ajustesEstalactitas.duracionAviso = 1; tutorial.ajustesEstalactitas.velocidadCaida = 3.5f;
        tutorial.estalactitas = new EstalactitaCueva[3];
        for (int i = 0; i < 3; i++)
        {
            var est = Prefab("Assets/Escenarios/Cueva/Prefabs/EstalactitaCueva.prefab", tutorial.lecciones[4].elementos.transform);
            est.name = "Estalactita de practica " + (i + 1); est.transform.position = new Vector3(-1 + i * 2, 2.35f);
            tutorial.estalactitas[i] = est.GetComponent<EstalactitaCueva>();
        }
        tutorial.salidaObstaculos = Marca("META", tutorial.lecciones[4].elementos.transform, 6, .1f);
        tutorial.lecciones[4].inicioJugador.position = new Vector3(-6, .1f);

        var sapo = Prefab("Assets/Enemigos/Sapo/Prefabs/SapoNenufar.prefab", tutorial.lecciones[5].elementos.transform);
        sapo.name = "Sapo - enemigo de proyectiles"; sapo.transform.position = new Vector3(5, .3f);
        sapo.GetComponent<SapoFlotante>().velocidad = 0; sapo.GetComponent<Vida>().invencible = true;
        var sapoDatos = new SerializedObject(sapo.GetComponent<SapoEnemigo>());
        sapoDatos.FindProperty("intervaloEntreRafagas").floatValue = 1.8f;
        sapoDatos.FindProperty("velocidadBurbujas").floatValue = 2.3f;
        sapoDatos.FindProperty("aperturaAbanico").floatValue = 60;
        sapoDatos.ApplyModifiedPropertiesWithoutUndo();
        TextoMundo("Etiqueta", sapo.transform.parent, "ENEMIGO DE PROYECTILES", 4.6f, -1.35f, 7, .5f, 2.6f);
        tutorial.enemigoContacto = Enemigo("Mosquito - enemigo de contacto", tutorial.lecciones[6].elementos.transform, 5, .6f, 1.7f).GetComponent<Vida>();
        TextoMundo("Etiqueta", tutorial.lecciones[6].elementos.transform, "MANTÉN LA DISTANCIA", 3.5f, 2.7f, 8, .5f, 3);

        var cierre = RectUI("Diploma de vuelo", tutorial.lecciones[7].instrucciones.transform, 150, 205, 900, 330);
        TextoUI("Felicitacion", cierre, "¡BUEN VUELO!", 60, 240, 780, 64, 38, true).alignment = TextAlignmentOptions.Center;
        TextoUI("Resumen", cierre, "W A S D   ·   Movimiento       ESPACIO   ·   Disparo\nSHIFT IZQ / J   ·   Parry       E / K   ·   Especial", 30, 145, 840, 80, 24).alignment = TextAlignmentOptions.Center;
        tutorial.continuar = Boton("Continuar al nivel", cierre, "COMENZAR AVENTURA", 225, 65, 450, miel);
        tutorial.repetir = Boton("Repetir tutorial", cierre, "REPETIR TUTORIAL", 270, 3, 360, papel);
        tutorial.lecciones[7].inicioJugador.position = new Vector3(-6.5f, .7f);

        var musica = Objeto("04 - Musica", null).AddComponent<AudioSource>();
        musica.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/Nivel1.mp3");
        musica.loop = true; musica.playOnAwake = true; musica.volume = .16f;
        var escenas = EditorBuildSettings.scenes.ToList();
        if (!escenas.Any(x => x.path == escena.path)) escenas.Add(new EditorBuildSettingsScene(escena.path, true));
        else escenas.First(x => x.path == escena.path).enabled = true;
        EditorBuildSettings.scenes = escenas.ToArray();
        EditorSceneManager.CloseScene(origen, true);
        SceneManager.SetActiveScene(escena);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = sistema;
        if (SceneView.lastActiveSceneView) { SceneView.lastActiveSceneView.in2DMode = true; SceneView.lastActiveSceneView.LookAt(Vector3.zero, Quaternion.identity, 6); }
        return "Tutorial guardado: 8 lecciones, fondo blanco, controles y objetivos editables.";
    }

    static GameObject Objeto(string nombre, Transform padre = null, bool ui = false)
    {
        var go = ui ? new GameObject(nombre, typeof(RectTransform)) : new GameObject(nombre);
        SceneManager.MoveGameObjectToScene(go, escena);
        if (padre) go.transform.SetParent(padre, false);
        return go;
    }
    static RectTransform RectUI(string nombre, Transform padre, float x, float y, float w, float h)
    {
        var r = (RectTransform)Objeto(nombre, padre, true).transform;
        r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
        r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h);
        return r;
    }
    static Image Rectangulo(string nombre, Transform padre, float x, float y, float w, float h, Color color)
    {
        var imagen = RectUI(nombre, padre, x, y, w, h).gameObject.AddComponent<Image>();
        imagen.color = color; imagen.raycastTarget = false; return imagen;
    }
    static TMP_Text TextoUI(string nombre, Transform padre, string contenido, float x, float y, float w, float h, float tamano, bool destacado = false)
    {
        var t = RectUI(nombre, padre, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = destacado ? titulo : texto; t.fontSize = tamano; t.color = tinta; t.text = contenido;
        t.alignment = TextAlignmentOptions.MidlineLeft; t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal; return t;
    }
    static TMP_Text TextoMundo(string nombre, Transform padre, string contenido, float x, float y, float w, float h, float tamano, bool destacado = false)
    {
        var go = Objeto(nombre, padre);
        var t = go.AddComponent<TextMeshPro>(); t.font = destacado ? titulo : texto;
        t.fontSize = tamano; t.color = tinta; t.text = contenido; t.alignment = TextAlignmentOptions.Center;
        t.rectTransform.sizeDelta = new Vector2(w, h); go.transform.position = new Vector3(x, y, 0);
        t.GetComponent<MeshRenderer>().sortingOrder = 10;
        return t;
    }
    static void Tecla(Transform padre, string tecla, float x, float y, float ancho)
    {
        var borde = Rectangulo("Tecla " + tecla, padre, x, y, ancho, 40, tinta);
        Rectangulo("Relleno", borde.transform, 2, 3, ancho - 4, 35, miel);
        TextoUI("Texto", borde.transform, tecla, 2, 3, ancho - 4, 35, tecla.Length > 5 ? 16 : 20).alignment = TextAlignmentOptions.Center;
    }
    static Button Boton(string nombre, Transform padre, string etiqueta, float x, float y, float ancho, Color color)
    {
        var borde = Rectangulo(nombre, padre, x, y, ancho, 50, tinta);
        borde.raycastTarget = true;
        var relleno = Rectangulo("Relleno", borde.transform, 2, 2, ancho - 4, 46, color);
        var b = borde.gameObject.AddComponent<Button>(); b.targetGraphic = relleno;
        var colores = b.colors; colores.highlightedColor = new Color(1, .87f, .5f); colores.selectedColor = colores.highlightedColor;
        colores.pressedColor = new Color(.8f, .66f, .25f); b.colors = colores;
        TextoUI("Etiqueta", borde.transform, etiqueta, 6, 3, ancho - 12, 44, 18, true).alignment = TextAlignmentOptions.Center;
        return b;
    }
    static GameObject Prefab(string ruta, Transform padre)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ruta), escena);
        go.transform.SetParent(padre, false); return go;
    }
    static GameObject Enemigo(string nombre, Transform padre, float x, float y, float velocidad)
    {
        var e = Prefab("Assets/Enemigos/Mosquito/Prefabs/MosquitoEnemigo.prefab", padre);
        e.name = nombre; e.transform.position = new Vector3(x, y);
        var mosquito = e.GetComponent<MosquitoEnemigo>(); mosquito.velocidad = velocidad; mosquito.tamano = .75f;
        e.transform.localScale = Vector3.one * mosquito.tamano;
        e.GetComponent<Vida>().vidaMaxima = 3; return e;
    }
    static MarcaTutorial Marca(string nombre, Transform padre, float x, float y)
    {
        var go = Objeto("Destino " + nombre, padre); go.transform.position = new Vector3(x, y);
        var marca = go.AddComponent<MarcaTutorial>(); marca.tutorial = tutorial;
        var forma = go.GetComponent<CircleCollider2D>(); forma.radius = .5f; forma.isTrigger = true;
        var aro = go.AddComponent<LineRenderer>(); aro.sharedMaterial = linea; aro.useWorldSpace = false;
        aro.loop = true; aro.positionCount = 48; aro.startWidth = aro.endWidth = .045f;
        aro.startColor = aro.endColor = miel; aro.sortingOrder = 9;
        for (int i = 0; i < 48; i++) { float a = i * Mathf.PI * 2 / 48; aro.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * .52f); }
        marca.aro = aro;
        marca.etiqueta = TextoMundo("Etiqueta", go.transform, nombre, x, y, 1.2f, .5f, nombre.Length > 1 ? 2.8f : 3.5f, true);
        return marca;
    }
}
