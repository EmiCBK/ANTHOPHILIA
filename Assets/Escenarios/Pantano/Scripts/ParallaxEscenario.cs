using UnityEngine;

public sealed class ParallaxEscenario : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField] private Transform abeja;
    [SerializeField] private Vector2 recorrido = new Vector2(0.5f, 0.25f);

    private Vector3 origen;
    private Vector2 desplazamiento;

    private void Awake()
    {
        origen = transform.localPosition;
    }

    private void LateUpdate()
    {
        if (camara == null || abeja == null)
            return;

        Vector3 vista = camara.WorldToViewportPoint(abeja.position);
        Vector2 direccion = new Vector2(
            Mathf.Clamp(vista.x * 2f - 1f, -1f, 1f),
            Mathf.Clamp(vista.y * 2f - 1f, -1f, 1f));

        Vector2 destino = -Vector2.Scale(direccion, recorrido);
        desplazamiento = Vector2.Lerp(
            desplazamiento, destino, 1f - Mathf.Exp(-4f * Time.deltaTime));
        transform.localPosition = origen + (Vector3)desplazamiento;
    }
}
