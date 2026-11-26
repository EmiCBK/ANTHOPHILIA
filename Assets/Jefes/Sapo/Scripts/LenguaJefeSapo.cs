using UnityEngine;

public sealed class LenguaJefeSapo : MonoBehaviour
{
    [System.Serializable] public class Contorno { public Vector2[] puntos; }
    [System.Serializable] public class Cuadro { public Contorno[] contornos; }
    [System.Serializable] public class Datos { public Cuadro[] cuadros; }
    public TextAsset contornosCurva;
    public PolygonCollider2D zonaCurva;
    Datos datos;
    int ultimoCuadro = -1;
    public SpriteRenderer cuerpo, punta, raiz;
    public BoxCollider2D zona;
    public int danio = 1;

    public void MostrarCurva(Transform jefe, int cuadro, bool activa)
    {
        if (datos == null) datos = JsonUtility.FromJson<Datos>(contornosCurva.text);
        gameObject.SetActive(true);
        cuerpo.enabled = punta.enabled = raiz.enabled = false;
        zona.enabled = false;
        transform.SetPositionAndRotation(jefe.position, jefe.rotation);
        transform.localScale = jefe.lossyScale;
        var contornos = datos.cuadros[cuadro].contornos;
        zonaCurva.enabled = activa && contornos.Length > 0;
        if (!zonaCurva.enabled || ultimoCuadro == cuadro) return;
        zonaCurva.pathCount = contornos.Length;
        for (int i = 0; i < contornos.Length; i++) zonaCurva.SetPath(i, contornos[i].puntos);
        ultimoCuadro = cuadro;
    }

    public void Mostrar(Vector3 boca, float longitud, float escala, bool activa)
    {
        gameObject.SetActive(longitud > .01f);
        transform.position = boca;
        cuerpo.transform.localPosition = Vector3.left * longitud * .5f;
        cuerpo.transform.localScale = new Vector3(longitud / cuerpo.sprite.bounds.size.x, escala, 1);
        punta.transform.localPosition = Vector3.left * longitud;
        punta.transform.localScale = Vector3.one * escala;
        raiz.transform.localScale = Vector3.one * escala;
        float longitudVisible = longitud + punta.sprite.bounds.size.x * escala * .5f;
        zona.offset = Vector2.left * longitudVisible * .5f;
        zona.size = new Vector2(longitudVisible, cuerpo.sprite.bounds.size.y * escala * .8f);
        zona.enabled = activa && longitud > .01f;
    }
    void OnTriggerStay2D(Collider2D otro)
    {
        if (Time.timeScale == 0 || (!zona.enabled && (!zonaCurva || !zonaCurva.enabled))) return;
        var vida = otro.GetComponentInParent<Vida>();
        if (vida && vida.esJugador) vida.RecibirDanio(danio);
    }
}
