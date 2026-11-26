using UnityEngine;

public sealed class HUDAnthophilia : MonoBehaviour
{
    [SerializeField] private Vida vida; // Opcional para mostrar solo la barra en el tutorial.
    [SerializeField] private PoderAbeja poder;
    [SerializeField] private UnityEngine.UI.Image[] corazones;
    [SerializeField] private Sprite[] aleteo;
    [SerializeField] private Sprite[] goteo;
    [SerializeField] private Sprite vacio;
    [SerializeField] private UnityEngine.UI.Image barra;
    [SerializeField] private Sprite[] estadosBarra;
    [SerializeField] private PolenHUD polen;

    private float[] inicioGoteo;
    private Material materialBarra;
    private bool estabaLlena;
    private bool gastada;

    private void Awake()
    {
        // Instancia por HUD: no modificar el material compartido del proyecto.
        materialBarra = new Material(barra.material);
        barra.material = materialBarra;
    }

    private void OnEnable()
    {
        if (vida != null) vida.VidaCambiada += RecibirDanio;
        poder.CargaCambiada += ActualizarCarga;
        poder.DefinitivaGastada += Gastar;
    }

    private void Start()
    {
        if (vida != null) AjustarCorazones();
        ActualizarCarga();
    }

    private void AjustarCorazones()
    {
        int cantidad = Mathf.Max(0, vida.vidaMaxima);
        if (corazones.Length < cantidad)
        {
            int anteriores = corazones.Length;
            System.Array.Resize(ref corazones, cantidad);
            for (int i = anteriores; i < cantidad; i++)
            {
                corazones[i] = Instantiate(corazones[0], corazones[0].transform.parent);
                corazones[i].name = "Corazon " + (i + 1);
                corazones[i].rectTransform.anchoredPosition = new Vector2(i * (corazones[0].rectTransform.sizeDelta.x + 6f), 0);
            }
        }
        inicioGoteo = new float[corazones.Length];
        for (int i = 0; i < corazones.Length; i++)
        {
            inicioGoteo[i] = float.NegativeInfinity;
            corazones[i].gameObject.SetActive(i < cantidad);
        }
    }

    private void RecibirDanio(int anterior, int actual)
    {
        if (inicioGoteo == null) AjustarCorazones();
        for (int i = actual; i < Mathf.Min(anterior, corazones.Length); i++)
            inicioGoteo[i] = Time.time;
    }

    private void Update()
    {
        if (materialBarra != null) materialBarra.SetFloat("_TiempoHUD", Time.time);
        if (inicioGoteo == null) return;
        int frame = Mathf.FloorToInt(Time.time * 20f);
        for (int i = 0; i < corazones.Length; i++)
        {
            float transcurrido = Time.time - inicioGoteo[i];
            corazones[i].sprite = i < vida.Actual
                ? aleteo[frame % aleteo.Length]
                : transcurrido < goteo.Length / 20f
                    ? goteo[Mathf.Clamp(Mathf.FloorToInt(transcurrido * 20f), 0, goteo.Length - 1)]
                    : vacio;
        }
    }

    private void ActualizarCarga()
    {
        float carga = poder.CargaNormalizada;
        int estado = Mathf.Clamp(Mathf.FloorToInt(carga * 4f), 0, 4);
        barra.sprite = estadosBarra[estado];
        if (materialBarra != null)
        {
            Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(barra.sprite);
            materialBarra.SetVector("_SpriteRect", new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y));
            materialBarra.SetFloat("_Llena", carga >= 1f ? 1f : 0f);
        }
        bool llena = carga >= 1f;
        if (llena && !estabaLlena) polen.Destellar();
        estabaLlena = llena;
        // Un gasto detiene la emisión incluso si queda energía residual.
        if (carga > cargaAnterior) gastada = false;
        cargaAnterior = carga;
        float tramoVisible = estado * .25f;
        polen.Configurar(tramoVisible, poder.DefinitivaLista, !gastada && tramoVisible > 0f);
    }

    private float cargaAnterior;

    private void Gastar()
    {
        gastada = true;
        polen.Apagar();
    }

    private void OnDisable()
    {
        if (vida != null) vida.VidaCambiada -= RecibirDanio;
        poder.CargaCambiada -= ActualizarCarga;
        poder.DefinitivaGastada -= Gastar;
        polen.Apagar();
    }

    private void OnDestroy()
    {
        if (materialBarra != null) Destroy(materialBarra);
    }
}
