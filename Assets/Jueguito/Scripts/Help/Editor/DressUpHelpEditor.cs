using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

[CustomEditor(typeof(DressUpHelp))]
public class DressUpHelpEditor : Editor
{
    static readonly Color Ink = new Color32(45,28,64,255);
    static readonly Color Plum = new Color32(86,44,114,255);
    static readonly Color Paper = new Color32(255,247,241,255);

    static RectTransform Box(Transform parent, string label, float x,float y,float w,float h)
    {
        var g = new GameObject(label, typeof(RectTransform));
        g.layer = 5;
        var r = (RectTransform)g.transform;
        if (parent) r.SetParent(parent,false);
        r.anchorMin = new Vector2(x,y);
        r.anchorMax = new Vector2(x+w,y+h);
        r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    static TextMeshProUGUI Label(Transform p,string name,string text,float x,float y,float w,float h,
        float size, Color color, bool bold = false)
    {
        var t = Box(p,name,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.enableAutoSizing = true;
        t.fontSizeMin = 12;
        t.fontSizeMax = size;
        t.raycastTarget = false;
        return t;
    }

    static Button MakeButton(Transform p,string name,string text,float x,float y,float w,float h)
    {
        var r = Box(p,name,x,y,w,h);
        var img = r.gameObject.AddComponent<Image>();
        img.color = Plum;
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        Label(r,"Texto",text,.04f,.05f,.92f,.9f,31,Color.white,true);
        return b;
    }

    static void AddPage(Transform parent,string title,string body)
    {
        var r = Box(parent,"Pagina_"+(parent.childCount+1).ToString("00"),0,0,1,1);
        Label(r,"Titulo",title,.03f,.59f,.94f,.31f,64,Ink,true);
        Label(r,"Contenido",body,.05f,.05f,.9f,.52f,39,Plum);
        r.gameObject.SetActive(r.GetSiblingIndex()==0);
        Undo.RegisterCreatedObjectUndo(r.gameObject,"Crear página");
    }

    [MenuItem("Tools/Monster Boutique/Crear ayuda del vestidor")]
    static void Build()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        T Find<T>() where T:Component => scene.GetRootGameObjects()
            .SelectMany(g=>g.GetComponentsInChildren<T>(true)).FirstOrDefault();
        var canvas = scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Canvas>(true))
            .FirstOrDefault(c=>c.name=="DressUpCanvas");
        var orders = Find<OrderManager>();
        if (EditorApplication.isPlayingOrWillChangePlaymode || !canvas || !orders || !scene.isLoaded ||
            PrefabStageUtility.GetCurrentPrefabStage()!=null)
        {
            Debug.LogError("Abre el vestidor fuera de Play y del modo Prefab. Se necesitan DressUpCanvas y OrderManager.");
            return;
        }
        var old = Find<DressUpHelp>();
        if (old) { Selection.activeObject=old; Debug.Log("La ayuda ya existe. Se ha seleccionado el componente."); return; }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        var owner = canvas.gameObject;
        var h = Undo.AddComponent<DressUpHelp>(owner);
        h.wardrobe = owner.GetComponent<CanvasGroup>() ?? Undo.AddComponent<CanvasGroup>(owner);
        h.orders = orders;
        h.cameraControls = Find<DressUpCameraController>();
        h.rotationControls = Find<CharacterRotation>();
        h.openButton = MakeButton(canvas.transform,"Btn_Help","Ayuda",.025f,.045f,.115f,.066f);
        Undo.RegisterCreatedObjectUndo(h.openButton.gameObject,"Crear botón de ayuda");

        var root = Box(null,"HelpCanvas",0,0,1,1);
        h.helpCanvas = root.gameObject;
        var modal = h.helpCanvas.AddComponent<Canvas>();
        modal.renderMode = RenderMode.ScreenSpaceOverlay;
        modal.sortingOrder = Mathf.Clamp(Mathf.Max(100,canvas.sortingOrder+1),100,32767);
        var scaler = h.helpCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.matchWidthOrHeight = .5f;
        h.helpCanvas.AddComponent<GraphicRaycaster>();
        var shade = Box(root,"Fondo",0,0,1,1);
        shade.gameObject.AddComponent<Image>().color = new Color32(22,12,37,202);
        var panel = Box(shade,"Panel",.14f,.15f,.72f,.7f);
        panel.gameObject.AddComponent<Image>().color = Paper;
        Label(panel,"Cabecera","MONSTER BOUTIQUE   /   CONTROLES",.035f,.83f,.6f,.12f,28,Plum,true);
        h.closeButton = MakeButton(panel,"Btn_Close","Cerrar",.795f,.835f,.165f,.105f);
        h.previousButton = MakeButton(panel,"Btn_Previous","Anterior",.05f,.06f,.23f,.12f);
        h.nextButton = MakeButton(panel,"Btn_Next","Siguiente",.72f,.06f,.23f,.12f);
        h.counter = Label(panel,"Contador","1 / 3",.32f,.06f,.36f,.12f,32,Ink,true);
        h.pages = Box(panel,"Pages",.05f,.215f,.9f,.58f);
        AddPage(h.pages,"Gira a Dip","Mantén pulsado el botón derecho del ratón y arrastra hacia los lados fuera del catálogo.");
        AddPage(h.pages,"Ajusta la cámara","W, A, S y D desplazan la cámara. Usa la rueda del ratón fuera del catálogo para acercar o alejar la vista. Pulsa R para restablecer la vista y el giro.");
        AddPage(h.pages,"Prepara el conjunto","Elige las prendas que pide la clienta. Si falta alguna, abre la tienda para reponerla. Cuando acabes, confirma el conjunto.");
        h.helpCanvas.SetActive(false);
        Undo.RegisterCreatedObjectUndo(h.helpCanvas,"Crear ayuda");
        EditorUtility.SetDirty(h);
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        Selection.activeGameObject=owner;
        if (!h.cameraControls || !h.rotationControls) Debug.LogWarning("Revisa las referencias de cámara y giro.",h);
    }

    [MenuItem("Tools/Monster Boutique/Reparar ayuda existente")]
    static void Repair()
    {
        var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage()!=null || !sc.isLoaded) return;
        var root = sc.GetRootGameObjects();
        var c = root.SelectMany(g=>g.GetComponentsInChildren<Canvas>(true)).FirstOrDefault(x=>x.name=="DressUpCanvas");
        if (!c) { Debug.LogError("[Ayuda] Abre DressUp_Test y comprueba el nombre DressUpCanvas."); return; }
        var h = c.GetComponent<DressUpHelp>();
        if(!h) h = Undo.AddComponent<DressUpHelp>(c.gameObject);
        Undo.RecordObject(h,"Revisar ayuda");
        h.enabled = true;
        h.wardrobe = c.GetComponent<CanvasGroup>() ?? Undo.AddComponent<CanvasGroup>(c.gameObject);
        Selection.activeGameObject = c.gameObject;
        bool ok = h.RepairReferences();
        if (ok)
        {
            Undo.RecordObject(h.helpCanvas,"Ocultar vista previa");
            h.helpCanvas.SetActive(false);
            Undo.RecordObject(h.openButton.gameObject,"Activar botón de ayuda");
            h.openButton.gameObject.SetActive(true);
            Debug.Log("[Ayuda] Referencias revisadas. Guarda la escena con Ctrl+S y prueba desde la novela.",h);
        }
        EditorUtility.SetDirty(h);
        EditorSceneManager.MarkSceneDirty(sc);
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var h=(DressUpHelp)target;
        if (Application.isPlaying)
        {
            if (GUILayout.Button("Probar apertura en Play")) h.Open();
            if (GUILayout.Button("Cerrar en Play")) h.Close();
            return;
        }
        if (!h.pages || !h.helpCanvas || !h.previousButton || !h.nextButton || !h.counter) return;
        int n = Mathf.Max(1,h.pageCount);
        if (n>h.pages.childCount && GUILayout.Button("Crear las páginas que faltan"))
        {
            while (h.pages.childCount<n) AddPage(h.pages,"Título","Escribe aquí o sustituye estos textos por tu diseño.");
        }
        if (n<h.pages.childCount) EditorGUILayout.HelpBox("Las páginas sobrantes se conservan ocultas en partida. Puedes recuperarlas aumentando el número.",MessageType.Info);
        for (int i=0;i<Mathf.Min(n,h.pages.childCount);i++)
            if (GUILayout.Button("Editar "+h.pages.GetChild(i).name)) Preview(h,i);
        if (GUILayout.Button("Ocultar ayuda en el editor")) Preview(h,-1);
    }

    static void Preview(DressUpHelp h,int index)
    {
        void Toggle(GameObject g,bool value) {
            Undo.RecordObject(g,"Vista de ayuda");
            g.SetActive(value);
        }
        Toggle(h.helpCanvas,index>=0);
        if (index<0) return;
        for(int i=0;i<h.pages.childCount;i++) Toggle(h.pages.GetChild(i).gameObject,i==index);
        int n=Mathf.Min(h.pageCount,h.pages.childCount);
        Toggle(h.previousButton.gameObject,index>0);
        Toggle(h.nextButton.gameObject,index<n-1);
        Undo.RecordObject(h.counter,"Actualizar contador");
        h.counter.text = $"{index+1} / {n}";
        Selection.activeTransform=h.pages.GetChild(index);
        EditorGUIUtility.PingObject(Selection.activeObject);
    }
}
