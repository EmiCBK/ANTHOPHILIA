using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public sealed class PortadaColmena : MonoBehaviour
{
    private const int FotogramasPorSegundo = 24;
    private RawImage imagen;
    private Texture2D respaldo, textura;
    private byte[] datos, jpeg;
    private (int inicio, int longitud)[] fotogramas;
    private int cuadrosEntrada, cuadrosBucle, cuadroAnterior = -1;
    private float inicio;
    private bool introduccion, reproduciendo;

    public void Configurar(RawImage destino, Texture2D fotograma, TextAsset secuencia)
    {
        imagen = destino;
        respaldo = fotograma;
        imagen.enabled = false;
        if (secuencia == null) return;

        // Dos recuentos seguidos de registros [longitud, JPEG] en orden de reproducción.
        datos = secuencia.bytes;
        using var lector = new BinaryReader(new MemoryStream(datos, false));
        cuadrosEntrada = lector.ReadInt32();
        cuadrosBucle = lector.ReadInt32();
        fotogramas = new (int, int)[cuadrosEntrada + cuadrosBucle];
        int mayor = 0;
        for (int i = 0; i < fotogramas.Length; i++)
        {
            int longitud = lector.ReadInt32();
            fotogramas[i] = ((int)lector.BaseStream.Position, longitud);
            lector.BaseStream.Seek(longitud, SeekOrigin.Current);
            mayor = Mathf.Max(mayor, longitud);
        }

        jpeg = new byte[mayor];
        textura = new Texture2D(2, 2, TextureFormat.RGB24, false)
        {
            name = "Colmena · fotograma",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
    }

    public IEnumerator Presentar(bool reproducirEntrada)
    {
        if (textura == null)
        {
            MostrarRespaldo();
            yield break;
        }

        inicio = Time.unscaledTime;
        introduccion = reproducirEntrada;
        reproduciendo = true;
        ActualizarImagen();
        while (introduccion && reproduciendo) yield return null;
    }

    public void Omitir()
    {
        if (!introduccion) return;
        introduccion = false;
        inicio = Time.unscaledTime;
    }

    private void Update()
    {
        if (reproduciendo) ActualizarImagen();
    }

    private void ActualizarImagen()
    {
        float tiempo = Time.unscaledTime - inicio;
        int cuadro = Mathf.FloorToInt(tiempo * FotogramasPorSegundo);
        if (introduccion && cuadro >= cuadrosEntrada)
        {
            introduccion = false;
            inicio += (float)cuadrosEntrada / FotogramasPorSegundo;
            cuadro -= cuadrosEntrada;
        }
        if (!introduccion) cuadro = cuadrosEntrada + cuadro % cuadrosBucle;
        if (cuadro == cuadroAnterior) return;

        var (origen, longitud) = fotogramas[cuadro];
        // El marcador de fin del JPEG permite reutilizar un solo búfer entre fotogramas.
        System.Buffer.BlockCopy(datos, origen, jpeg, 0, longitud);
        if (!textura.LoadImage(jpeg, true))
        {
            MostrarRespaldo();
            return;
        }
        cuadroAnterior = cuadro;
        imagen.texture = textura;
        imagen.enabled = true;
    }

    private void MostrarRespaldo()
    {
        reproduciendo = false;
        imagen.texture = respaldo;
        imagen.enabled = respaldo != null;
    }

    private void OnDestroy()
    {
        if (textura != null) Destroy(textura);
    }
}
