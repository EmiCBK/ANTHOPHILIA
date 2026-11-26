using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Controla ejercicios ya colocados en Tutorial. No construye el escenario.</summary>
public sealed class TutorialAnthophilia : MonoBehaviour
{
    [Serializable]
    public sealed class Leccion
    {
        public string nombre;
        public GameObject elementos;
        public GameObject instrucciones;
        public Transform inicioJugador;
    }

    [Header("Elementos guardados en la escena")]
    public Leccion[] lecciones;
    public Vida jugador;
    public PoderAbeja poder;
    public AbejaControl movimiento;
    public Camera camara;
    public MarcaTutorial[] marcasMovimiento;
    public MarcaTutorial salidaObstaculos;
    public Vida objetivoDisparo;
    public Vida enemigoContacto;
    public TramoCueva ajustesEstalactitas;
    public EstalactitaCueva[] estalactitas;

    [Header("Interfaz")]
    public TMP_Text numeroPaso;
    public TMP_Text objetivo;
    public TMP_Text respuesta;
    public Image[] indicadores;
    public Button continuar;
    public Button repetir;
    public Button saltar;
    public string nivelPrincipal = "SampleScene";
    [Min(2)] public float segundosEsquivar = 8;
    [Min(.8f)] public float intervaloEstalactitas = 1.7f;

    public int PasoActual { get; private set; }
    public int MarcasVisitadas { get; private set; }
    public int ParrysLogrados { get; private set; }
    public bool Completado => PasoActual == lecciones.Length - 1;
    float tiempoSeguro, tiempoPaso, proximaCaida, hastaRespuesta, ultimoParry = -10;
    bool cambiando, saliendo;
    int siguienteEstalactita;
    Rigidbody2D cuerpo;
    readonly Color dorado = new Color(.94f, .65f, .07f);
    readonly Color verde = new Color(.20f, .45f, .25f);

    void Start()
    {
        Time.timeScale = 1;
        cuerpo = jugador.GetComponent<Rigidbody2D>();
        poder.ParryRealizado += Parry;
        poder.DefinitivaGastada += Especial;
        continuar.onClick.AddListener(ContinuarAventura);
        repetir.onClick.AddListener(RepetirTutorial);
        if (saltar) saltar.onClick.AddListener(SaltarTutorial);
        foreach (var e in estalactitas) e.Preparar(ajustesEstalactitas, jugador, -6);
        MostrarPaso(0);
    }

    void OnDestroy()
    {
        if (poder) { poder.ParryRealizado -= Parry; poder.DefinitivaGastada -= Especial; }
        if (continuar) continuar.onClick.RemoveListener(ContinuarAventura);
        if (repetir) repetir.onClick.RemoveListener(RepetirTutorial);
        if (saltar) saltar.onClick.RemoveListener(SaltarTutorial);
    }

    void MostrarPaso(int indice)
    {
        PasoActual = indice;
        tiempoPaso = tiempoSeguro = 0;
        cambiando = false;
        proximaCaida = 1;
        // Limpiar únicamente los proyectiles de esta práctica entre ejercicios.
        foreach (var bala in FindObjectsByType<Proyectil>(FindObjectsSortMode.None))
            if (bala.gameObject.scene == gameObject.scene) Destroy(bala.gameObject);
        for (int i = 0; i < lecciones.Length; i++)
        {
            lecciones[i].elementos.SetActive(i == indice);
            lecciones[i].instrucciones.SetActive(i == indice);
            indicadores[i].color = i <= indice ? dorado : new Color(.85f, .84f, .80f);
        }
        cuerpo.position = lecciones[indice].inicioJugador.position;
        cuerpo.linearVelocity = Vector2.zero;
        numeroPaso.text = $"{indice + 1:00} / {lecciones.Length:00}";
        respuesta.text = "";
        hastaRespuesta = 0;
        movimiento.enabled = !Completado;
        poder.enabled = !Completado;
        if (saltar) saltar.gameObject.SetActive(!Completado);
        if (Completado) continuar.Select();
        ActualizarObjetivo();
    }

    void Update()
    {
        if (saliendo || Time.timeScale == 0) return;
        if (Completado)
        {
            if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
                ContinuarAventura();
            return;
        }
        if (cambiando) return;
        tiempoPaso += Time.deltaTime;
        if (hastaRespuesta > 0 && Time.time > hastaRespuesta) { respuesta.text = ""; hastaRespuesta = 0; }
        if (PasoActual == 1 && (!objetivoDisparo || objetivoDisparo.Derrotado)) CompletarPaso();
        if (PasoActual == 4 && tiempoPaso >= proximaCaida)
        {
            for (int i = 0; i < estalactitas.Length; i++)
            {
                var e = estalactitas[siguienteEstalactita++ % estalactitas.Length];
                if (e.Disponible) { e.Avisar(); break; }
            }
            proximaCaida = tiempoPaso + intervaloEstalactitas;
        }
        if (PasoActual == 5 || PasoActual == 6)
        {
            tiempoSeguro += Time.deltaTime;
            if (tiempoSeguro >= segundosEsquivar ||
                (PasoActual == 6 && (!enemigoContacto || enemigoContacto.Derrotado))) CompletarPaso();
        }
        ActualizarObjetivo();
    }

    void LateUpdate()
    {
        if (!cuerpo || !camara || Completado) return;
        // Reserva el encabezado y las instrucciones sin modificar el control del juego principal.
        Vector3 p = camara.WorldToViewportPoint(cuerpo.position);
        p.x = Mathf.Clamp(p.x, .055f, .945f);
        p.y = Mathf.Clamp(p.y, .32f, .82f);
        var limitado = camara.ViewportToWorldPoint(p);
        cuerpo.position = limitado;
    }

    void ActualizarObjetivo()
    {
        switch (PasoActual)
        {
            case 0: objetivo.text = $"DESTINOS  {MarcasVisitadas} / {marcasMovimiento.Length}"; break;
            case 1: objetivo.text = "DERRIBA AL MOSQUITO"; break;
            case 2: objetivo.text = $"PARRY  {ParrysLogrados} / 2"; break;
            case 3: objetivo.text = poder.DefinitivaLista ? "¡LISTO!  E / K" : $"LLENA TU MIEL  {Mathf.RoundToInt(poder.CargaNormalizada * 100)}%"; break;
            case 4: objetivo.text = "ALCANZA LA META"; break;
            case 5: case 6: objetivo.text = $"ESQUIVA  {Mathf.CeilToInt(Mathf.Max(0, segundosEsquivar - tiempoSeguro))} s"; break;
            default: objetivo.text = "¡TUTORIAL COMPLETADO!"; break;
        }
    }

    public void VisitarMarca(MarcaTutorial marca)
    {
        if (cambiando || marca.Visitada) return;
        if (PasoActual == 0 && Array.IndexOf(marcasMovimiento, marca) >= 0)
        {
            marca.Marcar(); MarcasVisitadas++;
            if (MarcasVisitadas == marcasMovimiento.Length) CompletarPaso();
            else Mensaje("¡Bien! Visita los otros destinos.", false);
        }
        else if (PasoActual == 4 && marca == salidaObstaculos && tiempoPaso > 2)
        { marca.Marcar(); CompletarPaso(); }
    }

    void Parry()
    {
        ultimoParry = Time.time;
        if (PasoActual != 2 || cambiando) return;
        ParrysLogrados++;
        if (ParrysLogrados >= 2) CompletarPaso();
        else Mensaje("¡Parry! Recuperaste miel. Haz uno más.", false);
    }

    void Especial() { if (PasoActual == 3 && !cambiando) CompletarPaso(); }

    public void ContactoPeligroso()
    {
        if (cambiando || Completado || Time.time - ultimoParry < .15f) return;
        if (PasoActual == 5 || PasoActual == 6) tiempoSeguro = 0;
        if (PasoActual >= 2)
            Mensaje(PasoActual == 2 ? "Un poco antes: pulsa justo al tocar la burbuja rosa." :
                "¡Cuidado! En la aventura perderías un corazón. Inténtalo otra vez.", true);
    }

    void Mensaje(string texto, bool aviso)
    {
        respuesta.text = texto;
        respuesta.color = aviso ? new Color(.65f, .23f, .12f) : verde;
        hastaRespuesta = Time.time + 2.7f;
    }

    void CompletarPaso()
    {
        if (cambiando || Completado) return;
        cambiando = true;
        Mensaje("¡Muy bien!", false);
        StartCoroutine(Siguiente());
    }

    IEnumerator Siguiente()
    {
        yield return new WaitForSeconds(1.3f);
        MostrarPaso(PasoActual + 1);
    }

    public void ContinuarAventura()
    {
        if (!Completado) return;
        IniciarPartida();
    }

    public void SaltarTutorial()
    {
        IniciarPartida();
    }

    void IniciarPartida()
    {
        if (saliendo) return;
        saliendo = true; Time.timeScale = 1;
        StopAllCoroutines();
        SceneManager.LoadScene(nivelPrincipal);
    }

    public void RepetirTutorial()
    {
        if (saliendo) return;
        saliendo = true; Time.timeScale = 1;
        SceneManager.LoadScene(gameObject.scene.name);
    }
}
