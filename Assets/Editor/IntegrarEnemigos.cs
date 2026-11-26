using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class IntegrarEnemigos
{
    static Sprite[] Cuadros(string tipo, string carpeta) => Directory.GetFiles("Assets/Enemigos/" + tipo + "/Sprites/" + carpeta, "*.png").OrderBy(p => p).Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p.Replace('\\', '/'))).ToArray();
    [MenuItem("Anthophilia/Integrar cocodrilo y mosquito")]
    public static void Ejecutar()
    {
        foreach (string ruta in new[] { "Cocodrilo", "Mosquito" }.SelectMany(tipo => Directory.GetFiles("Assets/Enemigos/" + tipo + "/Sprites", "*.png", SearchOption.AllDirectories)))
        {
            var t = (TextureImporter)AssetImporter.GetAtPath(ruta.Replace('\\', '/'));
            bool cocodrilo = ruta.Contains("Cocodrilo");
            t.textureType = TextureImporterType.Sprite; t.spriteImportMode = SpriteImportMode.Single;
            t.spritePixelsPerUnit = cocodrilo ? 140 : 240;
            var ajustes = new TextureImporterSettings(); t.ReadTextureSettings(ajustes);
            ajustes.spriteAlignment = (int)SpriteAlignment.Custom;
            ajustes.spritePivot = cocodrilo ? new Vector2(.5f, .15625f) : new Vector2(.5f, .5f);
            t.SetTextureSettings(ajustes); t.alphaIsTransparency = true; t.mipmapEnabled = false; t.SaveAndReimport();
        }
        var c = Base("CocodriloEnemigo", 14);
        var coc = c.AddComponent<CocodriloEnemigo>();
        c.GetComponent<Vida>().invencible = true; coc.tamano = 1.2f;
        coc.caminata = Cuadros("Cocodrilo", "01_Caminata");
        coc.miradaAdelante = Cuadros("Cocodrilo", "02_Caminata_Mirada_Adelante");
        coc.miradaAtras = Cuadros("Cocodrilo", "03_Caminata_Mirada_Atras");
        coc.disparo = Cuadros("Cocodrilo", "04_Disparo_En_Marcha");
        coc.balaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemigos/Sapo/Prefabs/BurbujaTurquesaSapo.prefab").GetComponent<Proyectil>();
        coc.boca = new GameObject("AberturaCanon").transform; coc.boca.SetParent(c.transform, false);
        // Original (420,73), top-left pixels. The body faces left without reflection.
        coc.boca.localPosition = new Vector3((420 - 320) / 140f, (640 - 73 - 100) / 140f, 0);
        c.GetComponent<SpriteRenderer>().sprite = coc.caminata[0]; c.GetComponent<SpriteRenderer>().flipX = false;
        var cc = c.AddComponent<BoxCollider2D>(); cc.isTrigger = true; cc.size = new Vector2(2.1f, 2.8f); cc.offset = new Vector2(0, 1.4f);
        var cp = PrefabUtility.SaveAsPrefabAsset(c, "Assets/Enemigos/Cocodrilo/Prefabs/CocodriloEnemigo.prefab"); Object.DestroyImmediate(c);
        var m = Base("MosquitoEnemigo", 3); var mos = m.AddComponent<MosquitoEnemigo>();
        mos.vuelo = Cuadros("Mosquito", "01_Vuelo_en_sitio"); mos.horizontal = Cuadros("Mosquito", "04_Persecucion_horizontal");
        mos.ascenso = Cuadros("Mosquito", "05_Persecucion_subiendo"); mos.descenso = Cuadros("Mosquito", "06_Persecucion_bajando"); mos.giro = Cuadros("Mosquito", "07_Giro");
        m.GetComponent<SpriteRenderer>().sprite = mos.vuelo[0]; m.GetComponent<SpriteRenderer>().flipX = true;
        var mc = m.AddComponent<CapsuleCollider2D>(); mc.isTrigger = true; mc.size = new Vector2(.8f, 1f);
        var mp = PrefabUtility.SaveAsPrefabAsset(m, "Assets/Enemigos/Mosquito/Prefabs/MosquitoEnemigo.prefab"); Object.DestroyImmediate(m);
        var sp = Object.FindAnyObjectByType<AparicionEnemigos>();
        if (!sp) sp = new GameObject("AparicionEnemigosNivel").AddComponent<AparicionEnemigos>();
        sp.cocodrilo.prefab = cp; sp.cocodrilo.primeraAparicion = 4; sp.cocodrilo.intervalo = 24; sp.cocodrilo.maximosSimultaneos = 1; sp.cocodrilo.alturaPantalla = -.14f;
        sp.mosquito.prefab = mp; sp.mosquito.primeraAparicion = 2; sp.mosquito.intervalo = 6; sp.mosquito.maximosSimultaneos = 3; sp.mosquito.alturaPantalla = .65f;
        EditorUtility.SetDirty(sp); EditorSceneManager.MarkSceneDirty(sp.gameObject.scene); EditorSceneManager.SaveScene(sp.gameObject.scene); AssetDatabase.SaveAssets();
    }
    static GameObject Base(string nombre, int vida)
    {
        var go = new GameObject(nombre); var sr = go.AddComponent<SpriteRenderer>(); sr.sortingOrder = 10;
        sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Enemigos/Sapo/Prefabs/SapoEnemigo.prefab").GetComponent<SpriteRenderer>().sharedMaterial;
        var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        go.AddComponent<Vida>().vidaMaxima = vida;
        return go;
    }
}

