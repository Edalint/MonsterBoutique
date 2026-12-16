using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent, RequireComponent(typeof(Canvas))]
public sealed class BoutiqueUI : MonoBehaviour
{
    [Range(0,1)] public float intensidadUI = 0.16f;
    [Range(0,1)] public float pixeladoUI = 0.25f;
    private readonly List<Graphic> lista = new List<Graphic>();
    private readonly HashSet<Graphic> aplicados = new HashSet<Graphic>();
    private Material efecto;
    private float siguiente, anterior = -1, pixelAnterior = -1;

    void OnEnable()
    {
        Shader shader = Resources.Load<Shader>("BoutiqueG1UI");
        if (!shader || !shader.isSupported)
        {
            Debug.LogError("Comprueba la carpeta Resources y el shader BoutiqueG1UI.", this);
            return;
        }
        efecto = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        anterior = pixelAnterior = -1;
        siguiente = 0;
        LateUpdate();
    }

    void LateUpdate()
    {
        if (!efecto) return;
        if (anterior != intensidadUI || pixelAnterior != pixeladoUI)
        {
            efecto.SetFloat("_UIAmount", intensidadUI);
            efecto.SetFloat("_UIPixel", pixeladoUI);
            anterior = intensidadUI;
            pixelAnterior = pixeladoUI;
            foreach (var g in aplicados)
                if (g && g.material == efecto)
                {
                    var variante = g.materialForRendering;
                    if (variante && variante.shader == efecto.shader)
                    {
                        variante.SetFloat("_UIAmount", intensidadUI);
                        variante.SetFloat("_UIPixel", pixeladoUI);
                    }
                }
        }
        if (Time.unscaledTime < siguiente) return;
        siguiente = Time.unscaledTime + 0.3f;
        aplicados.RemoveWhere(Fuera);
        GetComponentsInChildren<Graphic>(true, lista);
        foreach (var g in lista)
        {
            if (!(g is Image || g is RawImage) || g.material != g.defaultMaterial) continue;
            if (g is Image img) { var sprite = img.overrideSprite ? img.overrideSprite : img.sprite; if (sprite && sprite.associatedAlphaSplitTexture) continue; }
            if (g.GetComponentInParent<BoutiqueUI>(true) != this) continue;
            g.material = efecto;
            aplicados.Add(g);
        }
    }

    bool Fuera(Graphic g)
    {
        if (!g || g.material != efecto) return true;
        if (g.transform.IsChildOf(transform)) return false;
        g.material = null;
        return true;
    }

    void OnDisable()
    {
        foreach (var g in aplicados)
            if (g && g.material == efecto) g.material = null;
        aplicados.Clear();
        lista.Clear();
        if (efecto) Destroy(efecto);
        efecto = null;
    }
}
