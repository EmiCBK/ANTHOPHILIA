using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Vida), typeof(SpriteRenderer))]
public sealed class SapoEnemigo : MonoBehaviour
{
    [SerializeField] private Sprite[] reposo, escupir, dano, derrota;
    [SerializeField] private Proyectil turquesa, rosa;
    [SerializeField] private Transform boca;
    [SerializeField] private Collider2D cuerpo;
    [SerializeField, Min(0)] private float intervaloEntreRafagas = .35f;
    [SerializeField, Min(.1f)] private float velocidadBurbujas = 4f;
    [SerializeField, Range(30, 140)] private float aperturaAbanico = 100f;

    private static readonly int[][] Angulos =
    {
        new[] {30, 18, 6, -6, -18, -30},
        new[] {25, 14, 3, -8, -19, -30},
        new[] {38, 26, 14, 2, -10, -22},
        new[] {22, 12, 2, -8, -18, -28},
        new[] {40, 28, 16, 4, -8, -20, -32}
    };

    private static readonly WaitForSeconds Fotograma = new(1f / 25f);
    private SpriteRenderer imagen;
    private bool danoPendiente;
    private Vida jugador;
    public bool Muriendo { get; private set; }

    private void Awake() => imagen = GetComponent<SpriteRenderer>();
    private void Start()
    {
        foreach (var vida in FindObjectsByType<Vida>(FindObjectsSortMode.None))
        {
            if (!vida.esJugador) continue;
            jugador = vida;
            break;
        }
        StartCoroutine(Combo());
    }

    private IEnumerator Combo()
    {
        while (true)
        {
            yield return Reproducir(reposo);
            for (int rafaga = 0; rafaga < Angulos.Length; rafaga++)
            {
                yield return MostrarDanio();
                for (int i = 0; i < escupir.Length; i++)
                {
                    imagen.sprite = escupir[i];
                    if (i == 8) Disparar(rafaga);
                    yield return Fotograma;
                }
                if (rafaga < Angulos.Length - 1 && intervaloEntreRafagas > 0)
                {
                    imagen.sprite = reposo[0];
                    yield return new WaitForSeconds(intervaloEntreRafagas);
                }
            }

            yield return MostrarDanio();
        }
    }

    private void Disparar(int rafaga)
    {
        if (jugador == null || jugador.Derrotado) return;

        Vector2 haciaJugador = jugador.transform.position - boca.position;
        Vector2 frente = haciaJugador.sqrMagnitude > .0001f ? haciaJugador.normalized : Vector2.left;
        Vector2 lateral = Vector2.Perpendicular(frente);
        int[] abanico = Angulos[rafaga];
        float centro = (abanico[0] + abanico[abanico.Length - 1]) * .5f;
        float amplitud = Mathf.Abs(abanico[0] - abanico[abanico.Length - 1]);

        AudioAnthophilia.Reproducir("Disparo sapo");
        for (int i = 0; i < abanico.Length; i++)
        {
            bool parry = (rafaga == 1 || rafaga == 4) && i == 2;
            float angulo = (abanico[i] - centro) * (aperturaAbanico / amplitud) * Mathf.Deg2Rad;
            Vector2 direccion = frente * Mathf.Cos(angulo) + lateral * Mathf.Sin(angulo);
            var burbuja = Instantiate(parry ? rosa : turquesa, boca.position, Quaternion.identity);
            burbuja.PrepararDireccion(direccion, velocidadBurbujas);
        }
    }

    public void MostrarImpacto() => danoPendiente = true;

    private IEnumerator MostrarDanio()
    {
        if (!danoPendiente) yield break;
        danoPendiente = false;
        yield return Reproducir(dano);
    }

    public void Morir()
    {
        Muriendo = true;
        StopAllCoroutines();
        cuerpo.enabled = false;
        StartCoroutine(AnimarDerrota());
    }

    private IEnumerator AnimarDerrota()
    {
        yield return Reproducir(derrota);
        Muriendo = false;
    }

    private IEnumerator Reproducir(Sprite[] cuadros)
    {
        foreach (var cuadro in cuadros)
        {
            imagen.sprite = cuadro;
            yield return Fotograma;
        }
    }

}
