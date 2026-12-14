using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class ShopSceneBuilder
{
    const string Path = "Assets/Jueguito/Scenes/Shop_Scene.unity";

    [MenuItem("Tools/Monster Boutique/3 - Crear escena de tienda")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (System.IO.File.Exists(Path) || !AssetDatabase.IsValidFolder("Assets/Jueguito/Scenes"))
        {
            Debug.LogWarning("La tienda ya existe o falta la carpeta Scenes. No se ha sobrescrito nada.");
            return;
        }
        if (TMP_Settings.defaultFontAsset == null)
        {
            Debug.LogError("Comprueba los recursos esenciales de TextMesh Pro.");
            return;
        }
        Scene original = SceneManager.GetActiveScene();
        Scene shop = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(shop);
            var go = new GameObject("ShopCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(ShopPanel));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 1;
            var panel = go.GetComponent<ShopPanel>();
            RectTransform wall = Rect(go.transform, "Fondo", 0, 0, 0, 0);
            wall.anchorMin = Vector2.zero;
            wall.anchorMax = Vector2.one;
            wall.offsetMin = wall.offsetMax = Vector2.zero;
            wall.gameObject.AddComponent<Image>().color = new Color32(48, 34, 58, 255);
            Label(wall, "Heading", "Reposición de la boutique", 335, 54);
            panel.balance = Label(wall, "Balance", "Caja", 242, 32);
            panel.title = Label(wall, "Product", "Prenda", 123, 44);
            panel.description = Label(wall, "Details", "", 16, 33);
            panel.message = Label(wall, "Feedback", "", -195, 26);
            panel.previous = MakeButton(wall, "Previous", "Anterior", -300, -92);
            panel.buy = MakeButton(wall, "Buy", "Comprar 1", 0, -92);
            panel.next = MakeButton(wall, "Next", "Siguiente", 300, -92);
            panel.back = MakeButton(wall, "Back", "Volver al vestidor", 0, -321);
            if (!EditorSceneManager.SaveScene(shop, Path))
                Debug.LogError("No se pudo guardar la tienda.");
            else Debug.Log("Tienda creada. Añade Shop_Scene a Scene List y conecta ShopAccess.");
        }
        finally
        {
            SceneManager.SetActiveScene(original);
            EditorSceneManager.CloseScene(shop, true);
        }
    }

    private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        RectTransform r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f);
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(w, h);
        return r;
    }

    private static TMP_Text Label(Transform parent, string name, string text, float y, float size)
    {
        var t = Rect(parent, name, 0, y, 1000, 96).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = TMP_Settings.defaultFontAsset;
        t.text = text;
        t.alignment = TextAlignmentOptions.Center;
        t.fontSize = size;
        t.raycastTarget = false;
        t.color = new Color32(255, 242, 221, 255);
        return t;
    }

    private static Button MakeButton(Transform parent, string name, string label, float x, float y)
    {
        var r = Rect(parent, name, x, y, 272, 72);
        var bg = r.gameObject.AddComponent<Image>();
        bg.color = new Color32(240, 216, 240, 255);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = bg;
        TMP_Text t = Label(r, "Text (TMP)", label, 0, 27);
        t.rectTransform.sizeDelta = new Vector2(266, 70);
        t.color = new Color32(49, 29, 66, 255);
        return b;
    }
}
