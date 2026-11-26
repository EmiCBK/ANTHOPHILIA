using System.Collections.Generic;
using UnityEngine;

public sealed class AudioAnthophilia : MonoBehaviour
{
    private const int Frecuencia = 22050;
    private static AudioAnthophilia instancia;
    private readonly Dictionary<string, AudioClip> clips = new();
    private AudioSource salida;

    public static void AvisoMosquito(float duracion)
    {
        var original = Resources.Load<AudioClip>("Audio/AvisoMosquito");
        if (!original) return;
        if (instancia == null)
        {
            instancia = new GameObject("Efectos de Anthophilia").AddComponent<AudioAnthophilia>();
            instancia.salida = instancia.gameObject.AddComponent<AudioSource>();
        }
        string clave = "Aviso mosquito " + duracion;
        if (!instancia.clips.ContainsKey(clave))
        {
            int frames = Mathf.Min(original.samples, Mathf.Max(1, Mathf.RoundToInt(original.frequency * duracion)));
            var datos = new float[frames * original.channels];
            if (!original.GetData(datos, 0)) return;
            for (int i = 0; i < frames; i++)
            {
                float t = (float)i / original.frequency;
                float ganancia = Mathf.Clamp01(t / .015f) * Mathf.Clamp01(((float)frames / original.frequency - t) / .12f);
                for (int c = 0; c < original.channels; c++) datos[i * original.channels + c] *= ganancia;
            }
            var breve = AudioClip.Create(clave, frames, original.channels, original.frequency, false);
            breve.SetData(datos, 0); instancia.clips.Add(clave, breve);
        }
        Reproducir(clave);
    }

    public static void Reproducir(string efecto, bool interfaz = false)
    {
        if (Time.timeScale == 0f && !interfaz && efecto != "Prueba") return;
        if (instancia == null)
        {
            instancia = new GameObject("Efectos de Anthophilia").AddComponent<AudioAnthophilia>();
            instancia.salida = instancia.gameObject.AddComponent<AudioSource>();
        }
        if (!instancia.clips.TryGetValue(efecto, out var clip))
        {
            string recurso = efecto switch
            {
                "Disparo sapo" => "DisparoSapo",
                "Aparicion jefe" => "AparicionJefe",
                "Sacar mosquitos" => "SacarMosquitos",
                _ => null
            };
            clip = recurso == null ? CrearEfecto(efecto) : Resources.Load<AudioClip>("EntregaNoviembre/" + recurso);
            if (!clip) return;
            instancia.clips.Add(efecto, clip);
        }
        instancia.salida.PlayOneShot(clip, MenuAnthophilia.Leer("Efectos", .8f));
    }

    private static AudioClip CrearEfecto(string efecto)
    {
        float tono = efecto switch
        {
            "Golpe" => 164f,
            "Disparo" => 510f,
            "Disparo enemigo" => 280f,
            _ => 740f
        };
        int muestras = Frecuencia / 8;
        var datos = new float[muestras];
        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / Frecuencia;
            float fase = 2 * Mathf.PI * tono * t * (1 - 3.8f * t);
            float envolvente = Mathf.Min(1, t * 330) * Mathf.Pow(1 - (float)i / muestras, 3);
            datos[i] = .18f * envolvente * (Mathf.Sin(fase) + .26f * Mathf.Sin(2 * fase));
        }
        return Clip(efecto, datos);
    }

    public static AudioClip CrearTema()
    {
        // Motivo original de ocho compases, con ataques cortos y bajo a contratiempo.
        int[] melodia = {
            69, 72, 76, 79, 76, 72, 71, 67, 65, 69, 72, 76, 74, 72, 69, 65,
            62, 65, 69, 72, 69, 65, 64, 62, 64, 68, 71, 74, 72, 71, 68, 64,
            69, 72, 76, 81, 79, 76, 74, 72, 65, 69, 72, 77, 76, 72, 69, 65,
            62, 65, 69, 74, 72, 69, 65, 62, 64, 68, 71, 76, 74, 71, 68, 0
        };
        int[] bajos = { 45, 41, 38, 40, 45, 41, 38, 40 };
        int pulso = Mathf.RoundToInt(Frecuencia * .235f);
        var datos = new float[pulso * melodia.Length];
        for (int i = 0; i < melodia.Length; i++)
        {
            if (melodia[i] > 0) Nota(datos, i * pulso, pulso * 2, melodia[i], .065f);
            if (i % 2 == 0)
                Nota(datos, i * pulso, pulso * 2, bajos[i / 8] + (i % 4 == 2 ? 7 : 0), .077f);
        }
        return Clip("Vals de la colmena", datos);
    }

    private static void Nota(float[] datos, int inicio, int longitud, int midi, float amplitud)
    {
        float frecuencia = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
        for (int i = 0; i < longitud; i++)
        {
            float t = (float)i / Frecuencia;
            float fase = 2 * Mathf.PI * frecuencia * t;
            float envolvente = Mathf.Min(1, t * 170) * Mathf.Pow(1 - (float)i / longitud, 3);
            datos[(inicio + i) % datos.Length] += amplitud * envolvente *
                (Mathf.Sin(fase) + .28f * Mathf.Sin(2 * fase) + .12f * Mathf.Sin(3 * fase));
        }
    }

    private static AudioClip Clip(string nombre, float[] datos)
    {
        var clip = AudioClip.Create(nombre, datos.Length, 1, Frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }

    private void OnDestroy()
    {
        foreach (var clip in clips.Values)
            if (clip && !Resources.Load<AudioClip>("EntregaNoviembre/" + clip.name)) Destroy(clip);
    }
}
