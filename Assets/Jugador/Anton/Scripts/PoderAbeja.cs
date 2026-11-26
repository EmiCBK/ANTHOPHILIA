using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PoderAbeja : MonoBehaviour
{
    [Header("Interfaz")]
    public Slider[] barrasPoder = new Slider[5];
    public TMP_Text textoPoder;

    [Header("Energia")]
    public int poderMaximo = 100;
    public int poderPorImpacto = 5;
    public int poderPorParry = 20;

    [Header("Definitiva")]
    public Proyectil balaEspecialPrefab;
    public Transform puntoDisparo;
    public int costoEspecial = 100;

    [Header("Parry")]
    public float ventanaParry = 0.25f;
    public float recargaParry = 0.5f;

    private int poderActual;
    public float CargaNormalizada => poderMaximo > 0 ? Mathf.Clamp01((float)poderActual / poderMaximo) : 0f;
    public bool DefinitivaLista => poderActual >= costoEspecial && costoEspecial > 0;
    public event System.Action CargaCambiada;
    public event System.Action DefinitivaGastada;
    public event System.Action ParryRealizado;
    private float finParry = -1f;
    private float proximoParry;

    private SpriteRenderer imagen;
    private Color colorOriginal;
    private AntonAnimacion animacion;

    private void Start()
    {
        imagen = GetComponent<SpriteRenderer>();
        animacion = GetComponent<AntonAnimacion>();

        if (imagen != null)
            colorOriginal = imagen.color;

        foreach (Slider barra in barrasPoder)
        {
            if (barra == null)
                continue;

            barra.minValue = 0f;
            barra.maxValue = 1f;
            barra.wholeNumbers = false;
            barra.interactable = false;
        }

        ActualizarBarra();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (finParry >= 0f && Time.time >= finParry)
        {
            finParry = -1f;
            animacion?.Parry(false);
        }

        Keyboard teclado = Keyboard.current;

        if (teclado == null)
            return;

        bool presionoParry =
            teclado.leftShiftKey.wasPressedThisFrame ||
            teclado.rightShiftKey.wasPressedThisFrame ||
            teclado.jKey.wasPressedThisFrame;

        if (presionoParry && Time.time >= proximoParry)
        {
            finParry = Time.time + ventanaParry;
            proximoParry = Time.time + recargaParry;
        }

        if (teclado.eKey.wasPressedThisFrame || teclado.kKey.wasPressedThisFrame)
            LanzarEspecial();

        if (imagen != null)
        {
            imagen.color = Time.time < finParry
                ? Color.cyan
                : colorOriginal;
        }
    }

    public void RegistrarImpacto()
    {
        SumarPoder(poderPorImpacto);
    }

    public bool IntentarParry()
    {
        if (Time.time >= finParry)
            return false;

        finParry = -1f;
        SumarPoder(poderPorParry);
        animacion?.Parry(true);
        ParryRealizado?.Invoke();

        return true;
    }

    private void SumarPoder(int cantidad)
    {
        bool teniaEspecial = poderActual >= costoEspecial;
        poderActual = Mathf.Clamp(
            poderActual + cantidad,
            0,
            poderMaximo
        );

        ActualizarBarra();
        if (!teniaEspecial && poderActual >= costoEspecial)
            animacion?.CargarEspecial();
    }

    private void LanzarEspecial()
    {
        if (poderActual < costoEspecial ||
            balaEspecialPrefab == null ||
            puntoDisparo == null)
        {
            return;
        }

        Proyectil bala = Instantiate(
            balaEspecialPrefab,
            puntoDisparo.position,
            Quaternion.identity
        );

        bala.dueno = this;
        bala.generaPoder = false;

        poderActual -= costoEspecial;
        DefinitivaGastada?.Invoke();
        animacion?.Especial();
        ActualizarBarra();
    }

    private void ActualizarBarra()
    {
        CargaCambiada?.Invoke();
        float poderPorBarra = poderMaximo / 5f;

        for (int i = 0; i < barrasPoder.Length; i++)
        {
            if (barrasPoder[i] == null)
                continue;

            float progreso =
                (poderActual - i * poderPorBarra) / poderPorBarra;

            barrasPoder[i].value = Mathf.Clamp01(progreso);
        }

        if (textoPoder != null)
        {
            int completas = Mathf.FloorToInt(
                poderActual / poderPorBarra
            );

            completas = Mathf.Clamp(completas, 0, 5);

            textoPoder.text = $"PODER: {completas}/5";

            if (poderActual >= poderMaximo)
                textoPoder.text = "DEFINITIVA LISTA: E / K";
        }
    }
}
