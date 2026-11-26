using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class CapaBosqueNocturno : MonoBehaviour
{
    private static readonly int FotogramaA = Shader.PropertyToID("_FotogramaA");
    private static readonly int FotogramaB = Shader.PropertyToID("_FotogramaB");
    private static readonly int Mezcla = Shader.PropertyToID("_Mezcla");
    private static readonly int Desplazamiento = Shader.PropertyToID("_Desplazamiento");
    private static readonly int Repeticiones = Shader.PropertyToID("_Repeticiones");
    private static readonly int FaseAgua = Shader.PropertyToID("_FaseAgua");
    private static readonly int Tinte = Shader.PropertyToID("_Tinte");

    [SerializeField] private Texture2D[] fotogramas;
    [SerializeField] private float velocidadHorizontal = 0.05f;
    [SerializeField] private float fotogramasPorSegundo = 12f;
    [SerializeField] private float repeticiones = 2f;

    private SpriteRenderer imagen;
    private MaterialPropertyBlock propiedades;
    private double inicio;
    private bool avanceDetenido;
    private double instanteDetenido;

    public void DetenerAvance()
    {
        if (avanceDetenido) return;
        instanteDetenido = Time.timeAsDouble - inicio;
        avanceDetenido = true;
    }

    private void OnEnable()
    {
        imagen = GetComponent<SpriteRenderer>();
        propiedades ??= new MaterialPropertyBlock();
        inicio = Time.timeAsDouble;
        ActualizarCapa(0);
    }

    private void LateUpdate()
    {
        ActualizarCapa(Application.IsPlaying(gameObject) ? Time.timeAsDouble - inicio : 0);
    }

    private void ActualizarCapa(double segundos)
    {
        if (fotogramas == null || fotogramas.Length == 0)
            return;

        double fase = segundos * fotogramasPorSegundo % fotogramas.Length;
        int actual = (int)fase;
        propiedades.SetTexture(FotogramaA, fotogramas[actual]);
        propiedades.SetTexture(FotogramaB, fotogramas[(actual + 1) % fotogramas.Length]);
        propiedades.SetFloat(Mezcla, (float)(fase - actual));
        // El patrón reflejado se repite cada dos paneles.
        propiedades.SetFloat(Desplazamiento, (float)((avanceDetenido ? instanteDetenido : segundos) * velocidadHorizontal % 2.0));
        propiedades.SetFloat(Repeticiones, repeticiones);
        propiedades.SetFloat(FaseAgua, (float)(segundos % 5.6 / 5.6));
        propiedades.SetColor(Tinte, imagen.color);
        imagen.SetPropertyBlock(propiedades);
    }
}
