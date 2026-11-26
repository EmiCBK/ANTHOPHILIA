using UnityEngine;
using UnityEngine.UI;

// Recortes del arte entregado; las etiquetas siguen siendo texto accesible y editable.
public static class ArteMenuMiel
{
    static readonly System.Collections.Generic.Dictionary<string, Sprite> recortes = new();
    public static Sprite Recorte(string archivo, int x, int y, int ancho, int alto)
    {
        string clave = archivo + x + ":" + y + ":" + ancho + ":" + alto;
        if (recortes.TryGetValue(clave, out var existente) && existente) return existente;
        var t = Resources.Load<Texture2D>("EntregaNoviembre/" + archivo);
        return recortes[clave] = t ? Sprite.Create(t, new Rect(x, t.height - y - alto, ancho, alto), Vector2.one * .5f, 100) : null;
    }
    public static Image Crear(Transform padre, float ancho, float alto, bool titulo)
    {
        var raiz = new GameObject("Tablon de madera y miel", typeof(RectTransform), typeof(Image));
        var r = (RectTransform)raiz.transform; r.SetParent(padre, false); r.sizeDelta = new Vector2(ancho, alto);
        // El centro se toma de una franja sin letras; se conservan ambos extremos dibujados.
        int y = titulo ? 112 : 275, h = titulo ? 190 : 180;
        int izq = 740, corte = titulo ? 835 : 890, der = titulo ? 1140 : 1100, fin = 1235;
        float escala = alto / h;
        float a = (corte - izq) * escala, b = (fin - der) * escala;
        var centro = raiz.GetComponent<Image>();
        centro.color = Color.clear;
        Pieza(r, Recorte("Pausa", corte - 8, y, 8, h), (a - b) / 2, ancho - a - b, alto);
        centro.raycastTarget = true;
        Pieza(r, Recorte("Pausa", izq, y, corte - izq, h), -ancho / 2 + a / 2, a, alto);
        Pieza(r, Recorte("Pausa", der, y, fin - der, h), ancho / 2 - b / 2, b, alto);
        return centro;
    }
    static void Pieza(Transform padre, Sprite sprite, float x, float w, float h)
    {
        var go = new GameObject("Extremo ilustrado", typeof(RectTransform), typeof(Image));
        var r = (RectTransform)go.transform; r.SetParent(padre, false); r.anchoredPosition = new Vector2(x, 0); r.sizeDelta = new Vector2(w, h);
        var img = go.GetComponent<Image>(); img.sprite = sprite; img.raycastTarget = false;
    }
}


