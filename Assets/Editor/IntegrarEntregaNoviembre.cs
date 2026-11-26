using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;

public static class IntegrarEntregaNoviembre
{
    public static string Ejecutar()
    {
        const string dir = "Assets/Resources/EntregaNoviembre/";
        foreach (var archivo in Directory.GetFiles(dir, "*.png"))
        {
            string ruta = archivo.Replace('\\', '/');
            var imp = (TextureImporter)AssetImporter.GetAtPath(ruta);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100;
            imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
            imp.maxTextureSize = 4096; imp.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings(); imp.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
        }
        foreach (var archivo in Directory.GetFiles(dir, "*.mp3"))
        {
            var imp = (AudioImporter)AssetImporter.GetAtPath(archivo.Replace('\\', '/'));
            var s = imp.defaultSampleSettings;
            s.loadType = archivo.Contains("Musica") ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .8f;
            imp.defaultSampleSettings = s; imp.SaveAndReimport();
        }
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(dir + "Ethnocentric SDF.asset");
        if (!font)
        {
            font = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>(dir + "Ethnocentric-Regular.otf"));
            font.name = "Ethnocentric SDF";
            AssetDatabase.CreateAsset(font, dir + "Ethnocentric SDF.asset");
            AssetDatabase.AddObjectToAsset(font.material, font);
            foreach (var t in font.atlasTextures) AssetDatabase.AddObjectToAsset(t, font);
            font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 ÁÉÍÓÚÜÑáéíóúüñ¿?¡!%:.,×›-", out string faltantes);
            EditorUtility.SetDirty(font);
        }
        Bala("Assets/Sistemas/Combate/Prefabs/BalaJugador.prefab", "Balamiel", .36f);
        Bala("Assets/Sistemas/Combate/Prefabs/BalaEspecial.prefab", "Balamielgigante", 1.15f);
        Bala("Assets/Sistemas/Combate/Prefabs/BalaEnemiga.prefab", "BalaBase", .36f);
        Bala("Assets/Enemigos/Sapo/Prefabs/BurbujaTurquesaSapo.prefab", "BalaBase", .4f);
        Bala("Assets/Enemigos/Sapo/Prefabs/BurbujaRosaSapo.prefab", "Parry", .4f);
        AssetDatabase.SaveAssets();
        return "Recursos, fuente y cinco prefabs importados";
    }
    static void Bala(string ruta, string nombre, float diametro)
    {
        var go = PrefabUtility.LoadPrefabContents(ruta);
        try
        {
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/EntregaNoviembre/" + nombre + ".png");
            sr.color = Color.white;
            go.transform.localScale = Vector3.one * (diametro / sr.sprite.bounds.size.x);
            var box = go.GetComponent<BoxCollider2D>();
            float fraccion = nombre == "Balamiel" ? .66f : .82f;
            if (box) { box.offset = Vector2.zero; box.size = (Vector2)sr.sprite.bounds.size * fraccion; }
            var circle = go.GetComponent<CircleCollider2D>();
            if (circle) { circle.offset = Vector2.zero; circle.radius = sr.sprite.bounds.extents.x * .9f; }
            PrefabUtility.SaveAsPrefabAsset(go, ruta);
        }
        finally { PrefabUtility.UnloadPrefabContents(go); }
    }
}
