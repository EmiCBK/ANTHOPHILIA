using System;
using UnityEngine;
using UnityEditor;

public static class AjustarCapturas
{
    const string Prefabs = "Assets/Escenarios/Cueva/Prefabs/";

    public static string Ejecutar()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Guardar estos ajustes fuera de Play.");
        Editar("EntradaCueva", raiz =>
        {
            foreach (var roca in raiz.GetComponentsInChildren<SpriteRenderer>(true))
                roca.transform.localPosition = new Vector3(11.02f, 0, 0);
            raiz.GetComponent<EntradaCueva>().Abertura.localPosition = new Vector3(16.15f, 0, 0);
            var zona = raiz.GetComponent<CapsuleCollider2D>();
            zona.isTrigger = true; zona.enabled = false;
            zona.direction = CapsuleDirection2D.Vertical;
            zona.offset = new Vector2(16.15f, 0);
            zona.size = new Vector2(8.16f, 17.93f);
        });
        Editar("TechoCueva", raiz =>
        {
            raiz.GetComponent<SpriteRenderer>().sortingOrder = 6;
            raiz.transform.localPosition = new Vector3(0, 1.95f, 0);
            raiz.transform.localScale = new Vector3(.4678363f, .3f, .4678363f);
        });
        Editar("EstalactitaCueva", raiz =>
        {
            raiz.transform.localPosition = new Vector3(0, 5.22f, 0);
            raiz.transform.localScale = Vector3.one * .3525641f;
            raiz.GetComponent<SpriteRenderer>().sortingOrder = 7;
        });
        Editar("SueloCueva", raiz => raiz.GetComponent<SpriteRenderer>().sortingOrder = 6);
        Editar("CuevaAnthophilia", raiz =>
        {
            var tramo = raiz.GetComponent<TramoCueva>();
            tramo.alturaTecho = .195f;
            tramo.escalaVerticalTecho = .3f;
            tramo.alturaEstalactitas = 5.22f;
        });
        AssetDatabase.SaveAssets();
        return "Guardados entrada, trigger, techo (Y 1.95, escala Y 0.3, orden 6) y picas (Y 5.22, orden 7). Sin ejecutar Play ni pruebas.";
    }

    static void Editar(string nombre, Action<GameObject> cambiar)
    {
        string ruta = Prefabs + nombre + ".prefab";
        var raiz = PrefabUtility.LoadPrefabContents(ruta);
        try
        {
            cambiar(raiz);
            PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }
}
