using System;
using UnityEngine;

public sealed class AparicionEnemigos : MonoBehaviour
{
    [Serializable] public class Aparicion
    {
        public GameObject prefab;
        [Min(0)] public float primeraAparicion = 3;
        [Min(.1f)] public float intervalo = 15;
        [Min(1)] public int maximosSimultaneos = 2;
        [Range(-.4f, 1)] public float alturaPantalla = .5f;
        [Range(0, 1)] public float probabilidadArriba = .55f;
        [Range(0, 1)] public float probabilidadDerecha = .4f;
        [NonSerialized] public float siguiente;
    }
    public Aparicion cocodrilo = new Aparicion(), mosquito = new Aparicion(), sapo = new Aparicion();
    void Start() { cocodrilo.siguiente = Time.time + cocodrilo.primeraAparicion; mosquito.siguiente = Time.time + mosquito.primeraAparicion; sapo.siguiente = Time.time + sapo.primeraAparicion; }
    void Update() { Generar(cocodrilo); Generar(mosquito); Generar(sapo); }
    void Generar(Aparicion a)
    {
        if (!a.prefab || Time.timeScale == 0 || Time.time < a.siguiente || !Camera.main) return;
        int cantidad = 0;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var enemigo = transform.GetChild(i).gameObject;
            if (!enemigo.activeSelf) { Destroy(enemigo); continue; }
            if (enemigo.name.StartsWith(a.prefab.name, StringComparison.Ordinal)) cantidad++;
        }
        if (cantidad >= a.maximosSimultaneos) return;
        var cam = Camera.main;
        bool esCocodrilo = a.prefab.GetComponent<CocodriloEnemigo>() != null;
        Vector3 posicion = cam.ViewportToWorldPoint(new Vector3(esCocodrilo ? 1 : 0, a.alturaPantalla, -cam.transform.position.z));
        posicion.x += esCocodrilo ? 2.5f : -1f; posicion.z = 0;
        if (a.prefab.GetComponent<SapoEnemigo>())
        {
            posicion = cam.ViewportToWorldPoint(new Vector3(1.12f, a.alturaPantalla, -cam.transform.position.z)); posicion.z = 0;
        }
        else if (!esCocodrilo)
        {
            float borde = UnityEngine.Random.value;
            Vector3 uv = borde < a.probabilidadArriba ? new Vector3(UnityEngine.Random.Range(.1f, .9f), 1.12f, -cam.transform.position.z)
                : new Vector3(borde < a.probabilidadArriba + a.probabilidadDerecha ? 1.08f : -.08f, UnityEngine.Random.Range(.2f, .9f), -cam.transform.position.z);
            posicion = cam.ViewportToWorldPoint(uv); posicion.z = 0;
        }
        Instantiate(a.prefab, posicion, Quaternion.identity, transform);
        a.siguiente = Time.time + a.intervalo;
    }
}
