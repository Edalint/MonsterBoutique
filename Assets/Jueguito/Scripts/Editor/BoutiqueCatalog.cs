using UnityEditor;
using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;

public static class BoutiqueCatalog
{
    const string Root = "Assets/Jueguito/ScriptableObjects";
    const string Folder = Root + "/Catalog";
    static readonly string[] styles = { "Cute", "Gótico", "Casual" };
    static readonly string[] colors = { "Rosa", "Negro", "Morado", "Azul" };
    static readonly string[] hex = { "#EE9BC7", "#201F26", "#926BC5", "#527CCB" };

    static IEnumerable<T> Find<T>() where T : ScriptableObject
    {
        return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { Root })
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(item => item != null).ToArray();
    }

    static T Get<T>(string file, string label = null, string tint = null) where T : ScriptableObject
    {
        string path = Folder + "/" + file + ".asset";
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        if (System.IO.File.Exists(path) || AssetDatabase.LoadMainAssetAtPath(path) != null)
            throw new InvalidOperationException("Revisa el archivo existente " + path);
        asset = ScriptableObject.CreateInstance<T>();
        if (label != null)
        {
            var so = new SerializedObject(asset);
            so.FindProperty("displayName").stringValue = label;
            if (tint != null && ColorUtility.TryParseHtmlString(tint, out Color sample))
                so.FindProperty("swatch").colorValue = sample;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    [MenuItem("Tools/Monster Boutique/1 - Preparar catálogo y reacciones")]
    public static void Convert()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !AssetDatabase.IsValidFolder(Root))
        {
            Debug.LogError("Sal de Play y revisa " + Root);
            return;
        }
        if (!EditorUtility.DisplayDialog("Monster Boutique",
            "Crea las fichas iniciales y convierte las prendas y pedidos antiguos. " +
            "Asigna las reacciones de Dip a sus diálogos sin respuesta. Guarda una copia antes.",
            "Preparar", "Cancelar")) return;

        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder(Root, "Catalog");
        var styleAssets = styles.Select((label, i) => Get<StyleData>("ST_" + label, label)).ToArray();
        var colorAssets = colors.Select((label, i) => Get<ColorData>("COL_" + label, label, hex[i])).ToArray();
        var reactions = Get<ReactionSet>("REA_Dip");
        int converted = 0, linked = 0, skipped = 0;
        var all = Find<ClothingData>().Cast<ScriptableObject>().Concat(Find<OrderData>()).ToList();
        foreach (var asset in all)
        {
            var so = new SerializedObject(asset);
            var done = so.FindProperty("catalogConverted");
            if (done.boolValue) continue;
            bool cloth = asset is ClothingData;
            var targetStyle = so.FindProperty(cloth ? "styleAsset" : "requestedStyle");
            var targetArray = so.FindProperty(cloth ? "extraColors" : "requestedColors");
            var main = cloth ? so.FindProperty("mainColor") : null;
            if (targetStyle.objectReferenceValue != null || targetArray.arraySize > 0 ||
                (cloth && main.objectReferenceValue != null))
            {
                skipped++;
                Debug.LogWarning("Ficha ya editada. Se conserva: " + asset.name, asset);
                continue;
            }
            int style = so.FindProperty(cloth ? "style" : "requiredStyle").intValue;
            int color = cloth ? so.FindProperty("color").intValue : 0;
            var old = so.FindProperty(cloth ? "additionalColors" : "requiredColors");
            int[] ids = Enumerable.Range(0, old.arraySize)
                .Select(i => old.GetArrayElementAtIndex(i).intValue).ToArray();
            if (style < 0 || style >= styles.Length || color < 0 || color >= colors.Length ||
                ids.Any(i => i < 0 || i >= colors.Length))
            {
                skipped++;
                Debug.LogError("Índice antiguo desconocido. Revisa " + asset.name, asset);
                continue;
            }
            targetStyle.objectReferenceValue = styleAssets[style];
            if (cloth) main.objectReferenceValue = colorAssets[color];
            targetArray.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
                targetArray.GetArrayElementAtIndex(i).objectReferenceValue = colorAssets[ids[i]];
            done.boolValue = true;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssetIfDirty(asset);
            converted++;
        }
        foreach (var d in Find<DialogueData>())
        {
            if (d.Reactions != null || d.Order == null || d.Order.Customer == null ||
                d.Order.Customer.Id != "CUS_Dip") continue;
            var so = new SerializedObject(d);
            so.FindProperty("reactions").objectReferenceValue = reactions;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssetIfDirty(d);
            linked++;
        }
        Debug.Log($"Catálogo: {converted} fichas convertidas, {skipped} omitidas, {linked} diálogos enlazados.");
        Selection.activeObject = reactions;
    }

    [MenuItem("Tools/Monster Boutique/2 - Comprobar fichas y reacciones")]
    public static void Check()
    {
        int errors = 0;
        void Require(bool ok, UnityEngine.Object asset, string message)
        {
            if (ok) return;
            errors++;
            Debug.LogError(message, asset);
        }
        var items = Find<ClothingData>().ToArray();
        var orders = Find<OrderData>().ToArray();
        var dialogues = Find<DialogueData>().ToArray();
        Require(items.Length > 0 && orders.Length > 0 && dialogues.Length > 0, null,
            "Se necesita al menos una prenda, un pedido y un diálogo.");
        foreach (var item in items)
        {
            Require(item.Style != null && item.Color != null, item, "Falta estilo o color en " + item.name);
            var serializedItem = new SerializedObject(item);
            var extras = serializedItem.FindProperty("extraColors");
            for (int i = 0; i < extras.arraySize; i++)
                Require(extras.GetArrayElementAtIndex(i).objectReferenceValue != null, item,
                    "Color adicional vacío en " + item.name);
        }
        foreach (var order in orders)
            Require(order.Customer != null && order.RequiredCategories != null &&
                order.RequiredCategories.Length > 0 && (!order.RequiresStyle || order.RequiredStyle != null) &&
                (order.RequiredColors == null || order.RequiredColors.All(c => c != null)),
                order, "Falta una referencia en " + order.name);
        foreach (var d in dialogues)
        {
            Require(d.Order != null && d.Reactions != null && d.Lines != null && d.Lines.Length > 0 &&
                d.Lines.All(l => l != null && !string.IsNullOrWhiteSpace(l.text)), d,
                "Revisa frases, pedido y reacciones de " + d.name);
            if (d.Reactions == null) continue;
            foreach (var test in new[] {
                (0f,100f,"Unhappy"), (49.9f,100f,"Unhappy"), (50f,100f,"Unsure"),
                (74.9f,100f,"Unsure"), (75f,100f,"Happy"), (99.9f,100f,"Happy"),
                (100f,100f,"Perfect"), (50f,50f,"Incomplete"), (0f,0f,"Incomplete") })
            {
                var result = new OrderResult { TotalPercent = test.Item1, CategoryPercent = test.Item2 };
                var lines = d.Reactions.SelectLines(result);
                Require(ReactionSet.Tier(result) == test.Item3 && lines != null && lines.Length > 0 &&
                    lines.All(l => l != null && !string.IsNullOrWhiteSpace(l.text)), d,
                    "Revisa la reacción " + test.Item3 + " en " + d.name);
            }
        }
        Debug.Log($"Revisión: {items.Length} prendas, {orders.Length} pedidos, " +
            $"{dialogues.Length} diálogos y {errors} errores.");
    }
}
