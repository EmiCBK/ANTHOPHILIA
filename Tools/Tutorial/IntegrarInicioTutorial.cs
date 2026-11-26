using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UI = UnityEngine.UI;

// Ejecutar con Unity Pipeline fuera de Play. Conserva las lecciones existentes.
public static class IntegrarInicioTutorial
{
    public static string Ejecutar()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Salir de Play antes de editar.");
        var escena = SceneManager.GetSceneByPath("Assets/Scenes/Tutorial.unity");
        if (!escena.IsValid()) escena = EditorSceneManager.OpenScene("Assets/Scenes/Tutorial.unity", OpenSceneMode.Additive);
        var tutorial = escena.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<TutorialAnthophilia>(true)).Single();
        var ui = tutorial.numeroPaso.canvas.transform;
        if (!tutorial.repetir || !tutorial.poder) throw new InvalidOperationException("Faltan referencias del tutorial.");

        var origen = SceneManager.GetSceneByPath("Assets/Scenes/SampleScene.unity");
        bool cerrarOrigen = !origen.IsValid();
        var luces = cerrarOrigen
            ? UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None)
                .Where(l => l.enabled && l.lightType == Light2D.LightType.Global).ToArray()
            : Array.Empty<Light2D>();
        try
        {
            // URP registra luces incluso en escenas de previsualizacion.
            foreach (var luz in luces) luz.enabled = false;
            if (cerrarOrigen) origen = EditorSceneManager.OpenPreviewScene("Assets/Scenes/SampleScene.unity");
            var hudOrigen = origen.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<HUDAnthophilia>(true)).Single();
            var datosOrigen = new SerializedObject(hudOrigen);
            var barraOrigen = (UI.Image)datosOrigen.FindProperty("barra").objectReferenceValue;
            if (!barraOrigen || !barraOrigen.GetComponentInChildren<PolenHUD>(true))
                throw new InvalidOperationException("La barra del juego no tiene sus efectos asignados.");

            var barra = ui.Find("Barra de poder - juego");
            if (!barra)
            {
                barra = UnityEngine.Object.Instantiate(barraOrigen.transform, ui, false);
                barra.name = "Barra de poder - juego";
                Undo.RegisterCreatedObjectUndo(barra.gameObject, "Usar barra del juego en tutorial");
            }
            var rect = (RectTransform)barra;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(930, 636);
            rect.sizeDelta = new Vector2(310, 62);
            rect.localScale = Vector3.one;
            var hud = barra.GetComponent<HUDAnthophilia>();
            if (!hud) hud = Undo.AddComponent<HUDAnthophilia>(barra.gameObject);
            Undo.RecordObject(hud, "Conectar carga del tutorial");
            EditorUtility.CopySerialized(hudOrigen, hud);
            var datos = new SerializedObject(hud);
            datos.FindProperty("vida").objectReferenceValue = null;
            datos.FindProperty("corazones").arraySize = 0;
            datos.FindProperty("poder").objectReferenceValue = tutorial.poder;
            datos.FindProperty("barra").objectReferenceValue = barra.GetComponent<UI.Image>();
            datos.FindProperty("polen").objectReferenceValue = barra.GetComponentInChildren<PolenHUD>(true);
            datos.ApplyModifiedProperties();

            // El HUD compartido escucha la carga real; retirar los cinco indicadores anteriores.
            Undo.RecordObject(tutorial.poder, "Retirar indicadores antiguos");
            tutorial.poder.barrasPoder = new UI.Slider[0];
            tutorial.poder.textoPoder = null;
            foreach (string nombre in new[] { "Carga de miel", "Miel 1", "Miel 2", "Miel 3", "Miel 4", "Miel 5" })
            {
                var anterior = ui.Find(nombre);
                if (anterior) Undo.DestroyObjectImmediate(anterior.gameObject);
            }

            Undo.RecordObject(tutorial, "Conectar salto del tutorial");
            if (!tutorial.saltar)
            {
                tutorial.saltar = UnityEngine.Object.Instantiate(tutorial.repetir, ui, false);
                tutorial.saltar.name = "Saltar tutorial";
                Undo.RegisterCreatedObjectUndo(tutorial.saltar.gameObject, "Crear Saltar tutorial");
            }
            var boton = tutorial.saltar;
            boton.gameObject.SetActive(true);
            boton.onClick = new UI.Button.ButtonClickedEvent();
            // WASD y Espacio son controles de vuelo y disparo, no navegación del botón.
            boton.navigation = new UI.Navigation { mode = UI.Navigation.Mode.None };
            var rb = (RectTransform)boton.transform;
            rb.anchorMin = rb.anchorMax = rb.pivot = Vector2.zero;
            rb.anchoredPosition = new Vector2(477, 626);
            rb.sizeDelta = new Vector2(260, 42);
            AjustarHijo((RectTransform)boton.targetGraphic.transform, 2);
            var etiqueta = boton.GetComponentInChildren<TMP_Text>(true);
            etiqueta.text = "SALTAR TUTORIAL";
            etiqueta.fontSize = 16;
            AjustarHijo(etiqueta.rectTransform, 6);
            for (int i = 0; i < tutorial.indicadores.Length; i++)
            {
                var indicador = tutorial.indicadores[i].rectTransform;
                Undo.RecordObject(indicador, "Separar progreso del botón");
                indicador.anchoredPosition = new Vector2(indicador.anchoredPosition.x, 680);
            }
            tutorial.nivelPrincipal = "SampleScene";
            EditorUtility.SetDirty(tutorial);
            EditorUtility.SetDirty(tutorial.poder);
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            return "Tutorial guardado con Saltar tutorial y la barra, sprites, material y efectos del juego.";
        }
        finally
        {
            if (cerrarOrigen && origen.IsValid()) EditorSceneManager.ClosePreviewScene(origen);
            foreach (var luz in luces) if (luz) luz.enabled = true;
            EditorSceneManager.SaveScene(escena);
        }
    }

    static void AjustarHijo(RectTransform rect, float margen)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * margen;
        rect.offsetMax = Vector2.one * -margen;
    }
}
