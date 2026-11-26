using UnityEngine;

// Fuente ligada a la vida del enemigo; se pausa junto con el combate.
public sealed class AudioAmbienteEnemigo : MonoBehaviour
{
    static readonly System.Collections.Generic.Dictionary<string, AudioClip> normalizados = new();
    static int mosquitos;
    bool esMosquito;
    AudioSource fuente;
    float volumen;
    bool pausado;
    public void Iniciar(string recurso, float nivel)
    {
        volumen = nivel;
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = true;
        fuente.clip = Cargar(recurso);
        esMosquito = recurso == "VueloMosquito";
        if (esMosquito) mosquitos++;
        fuente.volume = volumen * MenuAnthophilia.Leer("Efectos", .8f) / (esMosquito ? Mathf.Sqrt(Mathf.Max(1, mosquitos)) : 1);
        if (fuente.clip)
        {
            if (recurso == "VueloMosquito") fuente.time = Random.Range(.8f, 2f);
            fuente.Play();
        }
    }
    void Update()
    {
        if (!fuente) return;
        fuente.volume = volumen * MenuAnthophilia.Leer("Efectos", .8f) / (esMosquito ? Mathf.Sqrt(Mathf.Max(1, mosquitos)) : 1);
        if (Time.timeScale == 0 && !pausado) { fuente.Pause(); pausado = true; }
        else if (Time.timeScale > 0 && pausado) { fuente.UnPause(); pausado = false; }
    }
    public void Detener() { if (fuente) fuente.Stop(); enabled = false; }
    void OnDisable() { if (fuente) fuente.Stop(); if (esMosquito) { mosquitos = Mathf.Max(0, mosquitos - 1); esMosquito = false; } }
    static AudioClip Cargar(string nombre)
    {
        if (normalizados.TryGetValue(nombre, out var clip) && clip) return clip;
        var original = Resources.Load<AudioClip>("EntregaNoviembre/" + nombre);
        if (!original) return null;
        var datos = new float[original.samples * original.channels];
        if (!original.GetData(datos, 0)) return original;
        float pico = .001f;
        foreach (float muestra in datos) pico = Mathf.Max(pico, Mathf.Abs(muestra));
        float ganancia = .45f / pico;
        for (int i = 0; i < datos.Length; i++) datos[i] *= ganancia;
        clip = AudioClip.Create(nombre, original.samples, original.channels, original.frequency, false);
        clip.SetData(datos, 0); normalizados[nombre] = clip;
        return clip;
    }
}


