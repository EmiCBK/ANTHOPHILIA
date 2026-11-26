using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class ImportarJefeSapo
{
    [Serializable]
    private class Manifest
    {
        public int timelineFps;
        public ClipData[] animaciones;
    }

    [Serializable]
    private class ClipData
    {
        public string name;
        public bool loop;
        public int totalTicks;
        public FrameData[] timeline;
    }

    [Serializable]
    private class FrameData
    {
        public string sprite;
        public int tick;
        public int holdTicks;
    }

    [MenuItem("Tools/Anthophilia/Preparar animaciones del jefe sapo")]
    public static void Importar()
    {
        string[] scripts = AssetDatabase.FindAssets("ImportarJefeSapo t:MonoScript");
        if (scripts.Length != 1)
            throw new InvalidOperationException("Debe existir una sola copia de ImportarJefeSapo.cs dentro de Assets.");

        string scriptPath = AssetDatabase.GUIDToAssetPath(scripts[0]);
        string root = Path.GetDirectoryName(Path.GetDirectoryName(scriptPath)).Replace('\\', '/');
        Manifest manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(root + "/animaciones.json"));
        string output = root + "/Animaciones_Unity";
        Directory.CreateDirectory(output);
        AssetDatabase.Refresh();

        foreach (string file in Directory.GetFiles(root + "/Sprites", "*.png", SearchOption.AllDirectories))
            PrepareSprite(file.Replace('\\', '/'));
        foreach (string file in Directory.GetFiles(root + "/Efectos", "*.png", SearchOption.AllDirectories))
            PrepareSprite(file.Replace('\\', '/'));

        string controllerPath = output + "/JefeSapo.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        bool createController = controller == null;
        if (createController)
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        foreach (ClipData data in manifest.animaciones)
        {
            string clipPath = output + "/" + data.name + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip { name = data.name };
                AssetDatabase.CreateAsset(clip, clipPath);
            }
            clip.frameRate = manifest.timelineFps;
            var curve = new System.Collections.Generic.List<ObjectReferenceKeyframe>();
            for (int n = 0; n < data.timeline.Length; n++)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(root + "/" + data.timeline[n].sprite);
                if (sprite == null)
                    throw new InvalidOperationException("Falta el sprite " + data.timeline[n].sprite);
                curve.Add(new ObjectReferenceKeyframe
                {
                    time = data.timeline[n].tick / (float)manifest.timelineFps,
                    value = sprite
                });
            }
            // Unity incluye la duración del último cuadro: una clave en totalTicks añade un cuadro extra.
            float ultimoTick = (data.totalTicks - 1) / (float)manifest.timelineFps;
            if (curve[curve.Count - 1].time < ultimoTick)
                curve.Add(new ObjectReferenceKeyframe { time = ultimoTick, value = curve[curve.Count - 1].value });
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, curve.ToArray());
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = data.loop;
            settings.stopTime = data.totalTicks / (float)manifest.timelineFps;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);

            var machine = controller.layers[0].stateMachine;
            AnimatorState state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == data.name);
            if (state == null) state = machine.AddState(data.name);
            state.motion = clip;
            if (data.name == "01_Entrada_Agua") machine.defaultState = state;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = controller;
        Debug.Log("Jefe sapo preparado. Los siete clips estan en " + output);
    }

    private static void PrepareSprite(string file)
    {
        var importer = AssetImporter.GetAtPath(file) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("No se pudo importar " + file);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 400;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        // Ilustración de trazo suave, sin alterar los PNG ni reducir su resolución.
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 4096;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = file.Contains("/Sprites/") ? new Vector2(file.Contains("03_Ataque_Lengua") ? .75f : .5f, .0625f) : new Vector2(.5f, .5f);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }
}
