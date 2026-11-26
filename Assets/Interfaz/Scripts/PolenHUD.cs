using UnityEngine;

// Geometría de UI: se dibuja en el mismo Canvas, sin cámaras ni sistemas de partículas del escenario.
public sealed class PolenHUD : UnityEngine.UI.MaskableGraphic
{
    private struct Mota
    {
        public Vector2 posicion;
        public float edad, duracion, radio, fase;
        public bool destello;
    }

    private readonly Mota[] motas = new Mota[20];
    private int cantidad;
    private float carga, reloj, flash;
    private bool lista, emitir;

    public void Configurar(float tramo, bool preparada, bool emision)
    {
        carga = Mathf.Clamp01(tramo);
        lista = preparada;
        emitir = emision;
    }

    public void Destellar()
    {
        flash = .45f;
        carga = 1f;
        for (int i = 0; i < 10; i++) CrearMota();
        SetVerticesDirty();
    }

    private void CrearMota()
    {
        if (cantidad >= motas.Length) return;
        Rect r = rectTransform.rect;
        float inicio = r.xMin + r.width * .25f;
        float fin = Mathf.Lerp(inicio, r.xMin + r.width * .95f, carga);
        motas[cantidad++] = new Mota {
            posicion = new Vector2(Random.Range(inicio + 2, Mathf.Max(inicio + 2, fin - 2)), r.center.y + Random.Range(0f, 5f)),
            duracion = Random.Range(1.4f, 2.4f), radio = Random.Range(1.5f, 3f),
            fase = Random.Range(0, 6.28f), destello = Random.value < .45f
        };
    }

    public void Apagar()
    {
        emitir = false;
        reloj = flash = 0;
        cantidad = 0;
        SetVerticesDirty();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0) return;
        flash = Mathf.Max(0, flash - dt);
        for (int i = cantidad - 1; i >= 0; i--)
        {
            var m = motas[i];
            m.edad += dt;
            if (m.edad >= m.duracion) { motas[i] = motas[--cantidad]; continue; }
            m.posicion.y += dt * (lista ? 10f : 12f);
            motas[i] = m;
        }
        if (emitir)
        {
            reloj += dt * (lista ? 5f : 3f);
            if (reloj >= 1f && cantidad < motas.Length)
            {
                reloj %= 1f;
                CrearMota();
            }
        }
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;
        if (flash > 0)
            Brillo(vh, new Vector2(r.xMin + r.width * .61f, r.center.y),
                new Vector2(r.width * .35f, 15), .32f * Mathf.Sin(flash / .45f * Mathf.PI));
        if (lista && emitir)
            Brillo(vh, new Vector2(r.xMin + r.width * .61f, r.center.y),
                new Vector2(r.width * .35f, 13), .065f + .025f * Mathf.Sin(Time.time * 3));
        for (int i = 0; i < cantidad; i++)
        {
            var m = motas[i];
            float alpha = .8f * Mathf.Sin(m.edad / m.duracion * Mathf.PI);
            Vector2 p = m.posicion + new Vector2(Mathf.Sin(m.fase + m.edad * 2) * 1.3f, 0);
            p.x = Mathf.Max(p.x, r.xMin + r.width * .245f);
            Brillo(vh, p, new Vector2(m.radio, m.radio), alpha);
            if (m.destello)
            {
                Brillo(vh, p, new Vector2(m.radio * 2, .6f), alpha * .55f);
                Brillo(vh, p, new Vector2(.6f, m.radio * 2), alpha * .55f);
            }
        }
    }

    private static void Brillo(UnityEngine.UI.VertexHelper vh, Vector2 p, Vector2 tamano, float alpha)
    {
        int inicio = vh.currentVertCount;
        vh.AddVert(p, new Color(1f, .82f, .3f, alpha), Vector2.zero);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4;
            vh.AddVert(p + new Vector2(Mathf.Cos(a) * tamano.x, Mathf.Sin(a) * tamano.y),
                new Color(1f, .72f, .18f, 0), Vector2.zero);
        }
        for (int i = 0; i < 8; i++) vh.AddTriangle(inicio, inicio + 1 + i, inicio + 1 + (i + 1) % 8);
    }
}
