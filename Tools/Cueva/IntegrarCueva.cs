using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEditor.SceneManagement;

public static class IntegrarCueva
{
    const string Arte = "Assets/Escenarios/Cueva/Sprites/";
    const string Prefabs = "Assets/Escenarios/Cueva/Prefabs/";
    const string Corazones = "Assets/Interfaz/Arte/CorazonesMiel/CorazonesMiel.png";
    static Material material;

    public static string Ejecutar()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Salir de Play antes de integrar.");
        AssetDatabase.Refresh();
        foreach (string path in Directory.GetFiles(Arte, "*.png")) Importar(path.Replace('\\', '/'));
        Importar(Corazones);
        Cortar(Corazones, new[] {
            Rectangulo("CorazonMielLleno", new Rect(166, 1080-310, 240, 240), new Vector2(.5f,.5f)),
            Rectangulo("CorazonMielVacio", new Rect(656, 1080-550, 240, 240), new Vector2(.5f,.5f)) });
        CortarObjeto("Estalactitasuelta.png", "Estalactita", new Vector2(.5f, 1));
        const string matPath = "Assets/Escenarios/Cueva/CuevaIluminada.mat";
        material = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (!material) { material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default")); AssetDatabase.CreateAsset(material, matPath); }

        var techo = Borde("TechoCueva", "Estalactitasarriba.png", true);
        var suelo = Borde("SueloCueva", "Estalagmitasabajo.png", false);
        var eGO = Objeto("EstalactitaCueva", Sprite("Estalactitasuelta.png"), 7);
        eGO.transform.localScale = Vector3.one * .3525641f;
        var rb = eGO.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0; rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var col = eGO.AddComponent<PolygonCollider2D>(); col.isTrigger = true;
        AjustarForma(col, .92f); col.enabled = false;
        eGO.AddComponent<EstalactitaCueva>();
        var estalactita = Guardar(eGO).GetComponent<EstalactitaCueva>();
        var portal = new GameObject("EntradaCueva");
        Objeto("Roca posterior", Sprite("Entradacuevaatras.png"), 4).transform.SetParent(portal.transform, false);
        Objeto("Roca delantera", Sprite("Entradacuevadelante.png"), 9).transform.SetParent(portal.transform, false);
        foreach (var roca in portal.GetComponentsInChildren<SpriteRenderer>())
            roca.transform.localPosition = new Vector3(11.02f, 0, 0);
        var boca = new GameObject("Abertura - centro del iris").transform;
        boca.SetParent(portal.transform, false); boca.localPosition = new Vector3(16.15f, 0, 0);
        var zona = portal.AddComponent<CapsuleCollider2D>(); zona.isTrigger = true;
        zona.direction = CapsuleDirection2D.Vertical; zona.offset = new Vector2(16.15f, 0);
        zona.size = new Vector2(8.16f, 17.93f); zona.enabled = false;
        var entrada = portal.AddComponent<EntradaCueva>();
        var entradaSO = new SerializedObject(entrada); entradaSO.FindProperty("abertura").objectReferenceValue = boca; entradaSO.ApplyModifiedPropertiesWithoutUndo();
        var entradaPrefab = Guardar(portal).GetComponent<EntradaCueva>();
        const string irisPath = "Assets/Escenarios/Cueva/IrisCueva.mat";
        var irisMat = AssetDatabase.LoadAssetAtPath<Material>(irisPath);
        if (!irisMat) { irisMat = new Material(Shader.Find("Anthophilia/IrisCueva")); AssetDatabase.CreateAsset(irisMat, irisPath); }
        var raiz = new GameObject("CuevaAnthophilia");
        var tramo = raiz.AddComponent<TramoCueva>();
        tramo.fondo = Sprite("Cueva fondo.png");
        tramo.entradaPrefab = entradaPrefab; tramo.materialIris = irisMat;
        tramo.techoPrefab = techo; tramo.sueloPrefab = suelo;
        tramo.estalactitaPrefab = estalactita; tramo.materialCueva = material;
        var prefab = Guardar(raiz).GetComponent<TramoCueva>();
        var encuentro = UnityEngine.Object.FindAnyObjectByType<EncuentroJefeSapo>();
        Undo.RecordObject(encuentro, "Integrar cueva definitiva");
        encuentro.cuevaPrefab = prefab; encuentro.duracionCueva = 18f;
        EditorUtility.SetDirty(encuentro);

        var corazones = AssetDatabase.LoadAllAssetsAtPath(Corazones).OfType<Sprite>().ToDictionary(s => s.name);
        var hud = UnityEngine.Object.FindAnyObjectByType<HUDAnthophilia>();
        var so = new SerializedObject(hud);
        var llenos = so.FindProperty("aleteo"); llenos.arraySize = 1; llenos.GetArrayElementAtIndex(0).objectReferenceValue = corazones["CorazonMielLleno"];
        var golpe = so.FindProperty("goteo"); golpe.arraySize = 1; golpe.GetArrayElementAtIndex(0).objectReferenceValue = corazones["CorazonMielVacio"];
        so.FindProperty("vacio").objectReferenceValue = corazones["CorazonMielVacio"];
        var imagenes = so.FindProperty("corazones");
        for (int i=0;i<imagenes.arraySize;i++)
        {
            var img = (UnityEngine.UI.Image)imagenes.GetArrayElementAtIndex(i).objectReferenceValue;
            Undo.RecordObject(img, "Cambiar corazones");
            img.sprite = corazones["CorazonMielLleno"]; img.preserveAspect = true; img.color = Color.white;
            EditorUtility.SetDirty(img);
        }
        so.ApplyModifiedProperties();
        foreach (var path in Directory.GetFiles(Arte, "*.png").Append(Corazones))
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
            imp.isReadable = false; imp.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.DeleteAsset(Prefabs + "TroncoCueva.prefab");
        EditorSceneManager.MarkSceneDirty(encuentro.gameObject.scene);
        EditorSceneManager.SaveScene(encuentro.gameObject.scene);
        return "Entrada voluntaria, iris de 1.5 s, recorrido de 18 s; techo y suelo decorativos, sin tronco.";
    }

    static void Importar(string path)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100; imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
        imp.isReadable = true; imp.maxTextureSize = 4096;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.filterMode = FilterMode.Bilinear;
        var settings = new TextureImporterSettings(); imp.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; settings.spriteGenerateFallbackPhysicsShape = true;
        imp.SetTextureSettings(settings); imp.SaveAndReimport();
    }

    static SpriteRect Rectangulo(string nombre, Rect rect, Vector2 pivot) => new SpriteRect {
        name = nombre, rect = rect, pivot = pivot, alignment = SpriteAlignment.Custom, spriteID = GUID.Generate() };

    static void CortarObjeto(string archivo, string nombre, Vector2 pivot)
    {
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(Arte + archivo);
        var pixels = t.GetPixels32(); int minX=t.width, minY=t.height, maxX=0, maxY=0;
        for(int y=0;y<t.height;y++) for(int x=0;x<t.width;x++) if(pixels[y*t.width+x].a>20)
        { minX=Math.Min(minX,x); minY=Math.Min(minY,y); maxX=Math.Max(maxX,x); maxY=Math.Max(maxY,y); }
        Cortar(Arte+archivo, new[] { Rectangulo(nombre,new Rect(minX,minY,maxX-minX+1,maxY-minY+1),pivot) });
    }

    static void Cortar(string path, SpriteRect[] rects)
    {
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);
        imp.spriteImportMode=SpriteImportMode.Multiple; imp.SaveAndReimport();
        var factories=new SpriteDataProviderFactories(); factories.Init();
        var provider=factories.GetSpriteEditorDataProviderFromObject(imp); provider.InitSpriteEditorDataProvider();
        var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();
        if(capability==null || !capability.GetEditCapability().HasCapability(EEditCapability.CreateAndDeleteSprite))
            throw new InvalidOperationException("El importador no permite dividir sprites: "+path);
        var antiguos=provider.GetSpriteRects();
        foreach(var rect in rects) { var anterior=antiguos.FirstOrDefault(r=>r.name==rect.name); if(anterior!=null) rect.spriteID=anterior.spriteID; }
        provider.SetSpriteRects(rects);
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));
        provider.Apply(); imp.SaveAndReimport();
    }

    static Sprite Sprite(string archivo) => AssetDatabase.LoadAllAssetsAtPath(Arte+archivo).OfType<Sprite>().First();
    static GameObject Objeto(string nombre, Sprite sprite, int orden)
    {
        var go=new GameObject(nombre); var sr=go.AddComponent<SpriteRenderer>();
        sr.sprite=sprite; sr.sharedMaterial=material; sr.sortingOrder=orden;
        return go;
    }
    static void AjustarForma(PolygonCollider2D col,float factor)
    {
        for(int i=0;i<col.pathCount;i++) col.SetPath(i,col.GetPath(i).Select(p=>p*factor).ToArray());
    }
    static GameObject Borde(string nombre,string archivo,bool techo)
    {
        var s=Sprite(archivo); var go=Objeto(nombre,s,6);
        return Guardar(go);
    }
    static GameObject Guardar(GameObject go)
    {
        try { return PrefabUtility.SaveAsPrefabAsset(go,Prefabs+go.name+".prefab"); }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }
}
