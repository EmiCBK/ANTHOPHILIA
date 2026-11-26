using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class IntegrarJefeSapo
{
    const string Raiz = "Assets/Jefes/Sapo";
    static Sprite Efecto(string nombre) => AssetDatabase.LoadAssetAtPath<Sprite>(Raiz + "/Efectos/" + nombre + ".png");
    static Material material;
    static SpriteRenderer Imagen(string nombre, Transform padre, Sprite sprite, int orden)
    {
        var go = new GameObject(nombre); go.transform.SetParent(padre, false);
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sortingOrder = orden; sr.sharedMaterial = material;
        return sr;
    }
    static Rigidbody2D Cuerpo(GameObject go)
    {
        var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0; rb.useFullKinematicContacts = true; rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        return rb;
    }
    [MenuItem("Tools/Anthophilia/Integrar jefe sapo en pantano")]
    public static void Ejecutar()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("La integración requiere modo edición.");
        var escena = EditorSceneManager.GetActiveScene();
        if (escena.path != "Assets/Scenes/SampleScene.unity") throw new InvalidOperationException("Abre la escena del pantano SampleScene.");
        if (UnityEngine.Object.FindAnyObjectByType<EncuentroJefeSapo>()) throw new InvalidOperationException("El encuentro ya está integrado. Edita sus referencias y prefabs existentes.");
        var spawner = UnityEngine.Object.FindAnyObjectByType<AparicionEnemigos>();
        var partida = UnityEngine.Object.FindAnyObjectByType<Partida>();
        if (!spawner || !partida) throw new InvalidOperationException("Faltan los sistemas existentes del nivel.");
        material = spawner.mosquito.prefab.GetComponent<SpriteRenderer>().sharedMaterial;
        var texto = AssetDatabase.LoadAssetAtPath<TextAsset>(Raiz + "/animaciones.json");
        var datos = JsonUtility.FromJson<DatosJefeSapo>(texto.text);

        var l = new GameObject("LenguaJefeSapo");
        var lengua = l.AddComponent<LenguaJefeSapo>(); Cuerpo(l);
        lengua.cuerpo = Imagen("Cuerpo extensible", l.transform, Efecto("Lengua_Cuerpo"), 9);
        lengua.punta = Imagen("Punta", l.transform, Efecto("Lengua_Punta"), 10);
        lengua.raiz = Imagen("Raiz", l.transform, Efecto("Lengua_Raiz"), 10);
        lengua.zona = l.AddComponent<BoxCollider2D>(); lengua.zona.isTrigger = true; lengua.zona.enabled = false;
        var lenguaAsset = PrefabUtility.SaveAsPrefabAsset(l, "Assets/Jefes/Sapo/Prefabs/LenguaJefeSapo.prefab").GetComponent<LenguaJefeSapo>();
        UnityEngine.Object.DestroyImmediate(l);

        var g = new GameObject("LagrimaJefeSapo"); Cuerpo(g);
        var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = Efecto("Lagrima_01"); sr.sortingOrder = 11; sr.sharedMaterial = material;
        var col = g.AddComponent<CapsuleCollider2D>(); col.isTrigger = true; col.size = new Vector2(1.1f, 1.8f); col.offset = new Vector2(0, -.1f);
        var bala = g.AddComponent<Proyectil>(); bala.delJugador = false; bala.generaPoder = false; bala.parreable = false; bala.duracion = 10;
        var lagrima = g.AddComponent<LagrimaJefeSapo>(); lagrima.impactos = new[] { Efecto("Impacto_Lagrima_01"), Efecto("Impacto_Lagrima_02") };
        var lagrimaAsset = PrefabUtility.SaveAsPrefabAsset(g, "Assets/Jefes/Sapo/Prefabs/LagrimaJefeSapo.prefab").GetComponent<LagrimaJefeSapo>();
        UnityEngine.Object.DestroyImmediate(g);

        var jefeGo = new GameObject("Jefe Sapo - Pantano");
        var imagen = jefeGo.AddComponent<SpriteRenderer>(); imagen.sharedMaterial = material; imagen.sortingOrder = 4;
        Cuerpo(jefeGo);
        var vida = jefeGo.AddComponent<Vida>(); vida.vidaMaxima = 100; vida.invulnerabilidad = .06f;
        var cuerpo = jefeGo.AddComponent<CapsuleCollider2D>(); cuerpo.isTrigger = true; cuerpo.size = new Vector2(3.1f, 3.8f); cuerpo.offset = new Vector2(.05f, 2f);
        var jefe = jefeGo.AddComponent<JefeSapo>(); jefe.manifiesto = texto;
        jefe.animaciones = datos.animaciones.Select(a => new JefeSapo.Animacion
        {
            nombre = a.name,
            cuadros = a.timeline.Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(Raiz + "/" + f.sprite)).ToArray()
        }).ToArray();
        if (jefe.animaciones.Any(a => a.cuadros.Any(s => !s))) throw new InvalidOperationException("Faltan sprites importados.");
        imagen.sprite = jefe.animaciones[1].cuadros[0];
        jefe.lenguaPrefab = lenguaAsset; jefe.lagrimaPrefab = lagrimaAsset; jefe.mosquitoPrefab = spawner.mosquito.prefab;
        jefe.lagrimas = new[] { Efecto("Lagrima_01"), Efecto("Lagrima_02"), Efecto("Lagrima_03") };
        jefe.salpicadura = Imagen("Agua al pie del jefe", jefeGo.transform, Efecto("Salpicadura_Agua"), 5);
        jefe.salpicadura.transform.localPosition = new Vector3(0, .12f, 0);
        jefe.salpicadura.transform.localScale = new Vector3(2.4f, .38f, 1);
        var cam = Camera.main;
        var posicion = cam.ViewportToWorldPoint(new Vector3(jefe.posicionHorizontal, jefe.nivelAgua, -cam.transform.position.z)); posicion.z = 0;
        jefeGo.transform.position = posicion;
        jefeGo.transform.localScale = Vector3.one * (cam.orthographicSize * 2 * jefe.altoPantalla / 4.3f);
        var jefePrefab = PrefabUtility.SaveAsPrefabAsset(jefeGo, "Assets/Jefes/Sapo/Prefabs/JefeSapo.prefab");
        UnityEngine.Object.DestroyImmediate(jefeGo);
        var instancia = (GameObject)PrefabUtility.InstantiatePrefab(jefePrefab, escena);
        instancia.SetActive(false);

        var encuentro = new GameObject("Encuentro jefe sapo - 8 enemigos").AddComponent<EncuentroJefeSapo>();
        encuentro.apariciones = spawner; encuentro.partida = partida; encuentro.jefe = instancia.GetComponent<JefeSapo>();
        encuentro.capas = UnityEngine.Object.FindObjectsByType<CapaBosqueNocturno>(FindObjectsSortMode.None);
        encuentro.parallax = UnityEngine.Object.FindObjectsByType<ParallaxEscenario>(FindObjectsSortMode.None);
        partida.enemigo = instancia.GetComponent<Vida>(); partida.completarAlDerrotarEnemigo = false;
        EditorUtility.SetDirty(partida);
        EditorSceneManager.MarkSceneDirty(escena); EditorSceneManager.SaveScene(escena); AssetDatabase.SaveAssets();
        Selection.activeGameObject = encuentro.gameObject;
    }
}
