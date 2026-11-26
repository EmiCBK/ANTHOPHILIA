using UnityEngine;
using UnityEngine.EventSystems;

public sealed class BotonAnthophilia : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
    private RectTransform cara;
    private UnityEngine.UI.Image marcador;
    private bool apuntado, seleccionado, presionado;
    private float pulsoHasta;

    public void Configurar(RectTransform rect, UnityEngine.UI.Image indicador = null)
    {
        cara = rect;
        marcador = indicador;
        if (marcador != null) marcador.canvasRenderer.SetAlpha(0f);
    }
    public void OnPointerEnter(PointerEventData evento) => apuntado = true;
    public void OnPointerExit(PointerEventData evento) => apuntado = false;
    public void OnPointerDown(PointerEventData evento) => presionado = evento.button == PointerEventData.InputButton.Left;
    public void OnPointerUp(PointerEventData evento) => presionado = false;
    public void OnSelect(BaseEventData evento) => seleccionado = true;
    public void OnDeselect(BaseEventData evento) => seleccionado = false;
    public void OnSubmit(BaseEventData evento) => pulsoHasta = Time.unscaledTime + .1f;

    private void Update()
    {
        bool pulso = presionado || Time.unscaledTime < pulsoHasta;
        float escala = pulso ? .975f : apuntado || seleccionado ? 1.045f : 1f;
        float mezcla = 1f - Mathf.Exp(-21f * Time.unscaledDeltaTime);
        if (marcador != null)
        {
            float opacidad = apuntado || seleccionado ? 1f : 0f;
            marcador.canvasRenderer.SetAlpha(Mathf.Lerp(marcador.canvasRenderer.GetAlpha(), opacidad, mezcla));
        }
        cara.localScale = Vector3.Lerp(cara.localScale, Vector3.one * escala, mezcla);
        cara.anchoredPosition = Vector2.Lerp(cara.anchoredPosition, new Vector2(0, pulso ? -3 : 0), mezcla);
    }

    private void OnDisable()
    {
        apuntado = seleccionado = presionado = false;
        pulsoHasta = 0;
    }
}
