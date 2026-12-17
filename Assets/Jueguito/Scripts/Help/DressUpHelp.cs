using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// OrderManager elige el pedido en Start con la prioridad normal.
[DefaultExecutionOrder(200), DisallowMultipleComponent]
public sealed class DressUpHelp : MonoBehaviour
{
    [InspectorName("Número de páginas"), Min(1)] public int pageCount = 3;
    public Transform pages;
    public GameObject helpCanvas;
    public Button openButton, previousButton, nextButton, closeButton;
    public TMP_Text counter;
    public OrderManager orders;
    public CanvasGroup wardrobe;
    public DressUpCameraController cameraControls;
    public CharacterRotation rotationControls;

    int current;
    bool opened, cameraOn, rotationOn, interactive, raycasts;

    // También encuentra objetos inactivos. Solo busca dentro de esta escena.
    public bool RepairReferences()
    {
        var roots = gameObject.scene.GetRootGameObjects();
        T Find<T>(string id = null) where T : Component
        {
            foreach (var root in roots)
                foreach (var c in root.GetComponentsInChildren<T>(true))
                    if (id == null || c.name == id) return c;
            return null;
        }
        if (!orders || !orders.isActiveAndEnabled) orders = Find<OrderManager>();
        if (!cameraControls) cameraControls = Find<DressUpCameraController>();
        if (!rotationControls) rotationControls = Find<CharacterRotation>();
        if (!wardrobe) wardrobe = GetComponent<CanvasGroup>();
        if (!openButton) openButton = Find<Button>("Btn_Help");
        if (!helpCanvas) helpCanvas = Find<Canvas>("HelpCanvas")?.gameObject;
        if (!helpCanvas || transform.IsChildOf(helpCanvas.transform) ||
            helpCanvas.transform.IsChildOf(transform))
        {
            Debug.LogError("[Ayuda] HelpCanvas debe ser una raíz independiente de DressUpCanvas.",this);
            return false;
        }
        T InHelp<T>(string id) where T : Component
        {
            foreach(var c in helpCanvas.GetComponentsInChildren<T>(true))
                if(c.name == id) return c;
            return null;
        }
        if (!pages) pages = InHelp<Transform>("Pages");
        if (!previousButton) previousButton = InHelp<Button>("Btn_Previous");
        if (!nextButton) nextButton = InHelp<Button>("Btn_Next");
        if (!closeButton) closeButton = InHelp<Button>("Btn_Close");
        if (!counter) counter = InHelp<TMP_Text>("Contador");
        if (!pages || pages.childCount == 0 ||
            !pages.IsChildOf(helpCanvas.transform) || !helpCanvas.GetComponent<Canvas>())
        {
            Debug.LogError("[Ayuda] Revisa HelpCanvas, Pages y sus páginas.",this);
            return false;
        }
        if (!openButton || !closeButton || (pages.childCount > 1 && (!previousButton || !nextButton)))
        {
            Debug.LogError($"[Ayuda] Revisa los botones. Abrir={openButton}, cerrar={closeButton}, anterior={previousButton}, siguiente={nextButton}",this);
            return false;
        }
        return true;
    }

    bool ready, autoPending = true;
    void OnEnable()
    {
        if (!wardrobe) wardrobe = GetComponent<CanvasGroup>();
        if (!wardrobe) wardrobe = gameObject.AddComponent<CanvasGroup>();
        ready = RepairReferences();
        if (!ready) return;
        helpCanvas.SetActive(false);
        var canvas = helpCanvas.GetComponent<Canvas>();
        canvas.enabled = true;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var source = GetComponent<Canvas>();
        if (source) canvas.targetDisplay = source.targetDisplay;
        canvas.sortingOrder = Mathf.Clamp(Mathf.Max(100, source ? source.sortingOrder + 1 : 100),100,32767);
        var caster = helpCanvas.GetComponent<GraphicRaycaster>();
        if (!caster) caster = helpCanvas.AddComponent<GraphicRaycaster>();
        caster.enabled = true;
        openButton.transform.SetAsLastSibling();
        openButton.enabled = openButton.interactable = true;
        if (openButton.targetGraphic) openButton.targetGraphic.raycastTarget = true;
        openButton.onClick.AddListener(Open);
        if (previousButton) previousButton.onClick.AddListener(Previous);
        if (nextButton) nextButton.onClick.AddListener(Next);
        closeButton.onClick.AddListener(Close);
        Debug.Log("[Ayuda] Botones conectados en " + gameObject.scene.name,this);
    }

    float waiting;
    void LateUpdate()
    {
        if (!ready || !autoPending) return;
        OrderData order = orders ? orders.CurrentOrder : null;
        var session = VisitSession.Instance;
        if (session != null && session.IsInProgress && session.CurrentOrder)
            order = session.CurrentOrder;
        if (!order)
        {
            waiting += Time.unscaledDeltaTime;
            if (waiting >= 4f)
            {
                autoPending = false;
                Debug.LogWarning("[Ayuda] Sin pedido activo tras 4 s. Usa el botón manual y revisa OrderManager.",this);
            }
            return;
        }
        if (ShopAccess.Busy) return;
        autoPending = false;
        Debug.Log($"[Ayuda] Pedido {order.name}, automática={order.ShowDressUpHelp}",order);
        if (order.ShowDressUpHelp) Open();
    }

    void OnDisable()
    {
        if (openButton) openButton.onClick.RemoveListener(Open);
        if (previousButton) previousButton.onClick.RemoveListener(Previous);
        if (nextButton) nextButton.onClick.RemoveListener(Next);
        if (closeButton) closeButton.onClick.RemoveListener(Close);
        Close();
        ready = false;
    }

    public void Open()
    {
        if (!isActiveAndEnabled || !ready || opened) return;
        if (ShopAccess.Busy) { Debug.LogWarning("[Ayuda] Tienda activa.",this); return; }
        autoPending = false;
        if (pages.childCount == 0)
        {
            Debug.LogWarning("Añade al menos una página de ayuda.", this);
            return;
        }
        opened = true;
        interactive = wardrobe.interactable;
        raycasts = wardrobe.blocksRaycasts;
        wardrobe.interactable = wardrobe.blocksRaycasts = false;
        if (cameraControls) { cameraOn = cameraControls.enabled; cameraControls.enabled = false; }
        if (rotationControls) { rotationOn = rotationControls.enabled; rotationControls.enabled = false; }
        for (Transform t = pages; t && t != helpCanvas.transform; t = t.parent)
            t.gameObject.SetActive(true);
        closeButton.gameObject.SetActive(true);
        closeButton.interactable = true;
        Show(0);
        helpCanvas.SetActive(true);
        Debug.Log($"[Ayuda] Panel activo={helpCanvas.activeInHierarchy}, página={pages.GetChild(0).name}", this);
        Focus();
    }

    void Focus()
    {
        if (!EventSystem.current) return;
        (nextButton && nextButton.gameObject.activeSelf ? nextButton : closeButton).Select();
    }

    public void Next() => Show(current + 1);
    public void Previous() => Show(current - 1);

    void Show(int index)
    {
        if (!opened) return;
        int n = Mathf.Min(Mathf.Max(1, pageCount), pages.childCount);
        if (n == 0) { Close(); return; }
        current = Mathf.Clamp(index, 0, n - 1);
        for (int i = 0; i < pages.childCount; i++)
            pages.GetChild(i).gameObject.SetActive(i == current);
        if (previousButton) previousButton.gameObject.SetActive(current > 0);
        if (nextButton) nextButton.gameObject.SetActive(current < n - 1);
        if (counter) counter.text = $"{current + 1} / {n}";
        if (helpCanvas.activeInHierarchy && EventSystem.current &&
            (!EventSystem.current.currentSelectedGameObject || !EventSystem.current.currentSelectedGameObject.activeInHierarchy))
            Focus();
    }

    public void Close()
    {
        if (!opened) return;
        opened = false;
        if (helpCanvas) helpCanvas.SetActive(false);
        if (wardrobe) { wardrobe.interactable = interactive; wardrobe.blocksRaycasts = raycasts; }
        if (cameraControls) cameraControls.enabled = cameraOn;
        if (rotationControls) rotationControls.enabled = rotationOn;
        if (isActiveAndEnabled && openButton && EventSystem.current) openButton.Select();
    }


}
