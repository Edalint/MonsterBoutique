using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public sealed class BoutiqueMainMenu : MonoBehaviour
{
    [Header("Créditos")]
    [HideInInspector] public string textoCreditos;
    public const string Plantilla = "Monster Boutique\n\nDiseño y programación\n[Nombre]\n\nArte y animación\n[Nombre]";
    public bool UsarAnterior => contenido && contenido.text == Plantilla &&
        textoCreditos != null && textoCreditos != Plantilla;
    public bool HayDosVersiones => contenido && textoCreditos != null &&
        textoCreditos != Plantilla && textoCreditos != contenido.text && !UsarAnterior;
    [Header("Paneles y botones")]
    public GameObject inicio, creditos;
    public Button empezar, verCreditos, salir, volver;
    public TMP_Text contenido;
    bool cargando;
    ScrollRect scroll;
    string ultimoTexto;

    void Awake()
    {
        if (!inicio || !creditos || !empezar || !verCreditos || !salir || !volver || !contenido)
        {
            Debug.LogError("Faltan referencias en BoutiqueMainMenu.",this);
            enabled = false;
            return;
        }
        if (UsarAnterior) contenido.text = textoCreditos;
        else if (HayDosVersiones)
            Debug.LogWarning("Hay dos textos de créditos. Se muestra TextMeshPro. Revisa MenuPrincipal fuera de Play.",this);
        inicio.SetActive(true);
        creditos.SetActive(false);
        empezar.onClick.AddListener(Empezar);
        verCreditos.onClick.AddListener(AbrirCreditos);
        salir.onClick.AddListener(Salir);
        volver.onClick.AddListener(Volver);
    }

    void Start() => empezar.Select();

    public void Empezar()
    {
        if (cargando || creditos.activeSelf) return;
        if (!Application.CanStreamedLevelBeLoaded(VisitSession.Novel))
        {
            Debug.LogError("Activa VisualNovel_Scene en la lista de escenas del perfil de compilación.",this);
            return;
        }
        cargando = true;
        SceneManager.LoadScene(VisitSession.Novel,LoadSceneMode.Single);
    }

    public void AbrirCreditos()
    {
        if (cargando) return;
        inicio.SetActive(false);
        creditos.SetActive(true);
        if (!scroll)
        {
            var area = (RectTransform)contenido.transform.parent;
            if (!area.GetComponent<RectMask2D>()) area.gameObject.AddComponent<RectMask2D>();
            scroll = area.GetComponent<ScrollRect>() ?? area.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 38;
            scroll.content = contenido.rectTransform;
        }
        Canvas.ForceUpdateCanvases();
        Actualizar();
        volver.Select();
    }

    void Actualizar()
    {
        ultimoTexto = contenido.text;
        var r = contenido.rectTransform;
        var area = (RectTransform)r.parent;
        float alto = contenido.GetPreferredValues(contenido.text,area.rect.width,Mathf.Infinity).y;
        r.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Mathf.Max(area.rect.height,alto+12));
        scroll.StopMovement();
        r.anchoredPosition = Vector2.zero;
    }

    public void Volver()
    {
        creditos.SetActive(false);
        inicio.SetActive(true);
        verCreditos.Select();
    }

    void Update()
    {
        if (!creditos.activeSelf) return;
        if (ultimoTexto != contenido.text) Actualizar();
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Volver();
    }

    public void Salir()
    {
        if (cargando || creditos.activeSelf) return;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
