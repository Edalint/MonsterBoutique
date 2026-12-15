using UnityEngine;
using System.Collections.Generic;

// Un componente por Customer. No modifica las fichas ni los huesos.
[DisallowMultipleComponent]
public class OutfitVisuals : MonoBehaviour
{
    [System.Serializable]
    private class Link
    {
        public ClothingItem item;
        public Renderer target;
        [Tooltip("Vacío: usa los originales. Si cambias materiales, asigna todos en orden.")]
        public Material[] materials;
        [System.NonSerialized] public bool wasOn;
    }

    [SerializeField] private Link[] links = new Link[0];
    private readonly Dictionary<Renderer, Material[]> defaults = new Dictionary<Renderer, Material[]>();
    private readonly HashSet<Renderer> used = new HashSet<Renderer>();
    private bool dirty = true;

    private void Awake()
    {
        foreach (Link link in links)
        {
            if (link == null || !link.item || !link.item.Data || !link.target)
            {
                Debug.LogError("OutfitVisuals: falta Item, Data o Target.", this);
                continue;
            }
            if (!defaults.ContainsKey(link.target))
                defaults.Add(link.target, link.target.sharedMaterials);
            if (!ValidMaterials(link))
                Debug.LogError("Revisa la lista de materiales de " + link.item.name, this);
        }
    }

    private bool ValidMaterials(Link link)
    {
        return link.materials == null || link.materials.Length == 0 ||
            (link.materials.Length == defaults[link.target].Length &&
             System.Array.TrueForAll(link.materials, m => m != null));
    }

    private void OnEnable() { dirty = true; }

    private void LateUpdate()
    {
        // Esperar a que terminen los cambios de slot de este fotograma.
        foreach (Link link in links)
        {
            if (link == null || !link.item) continue;
            bool on = link.item.gameObject.activeInHierarchy;
            if (on != link.wasOn) dirty = true;
            link.wasOn = on;
        }
        if (!dirty) return;
        dirty = false;
        used.Clear();
        foreach (Renderer part in defaults.Keys)
            if (part != null) part.enabled = false;

        foreach (Link link in links)
        {
            if (link == null || !link.item || !link.item.Data || !link.wasOn ||
                !link.target || !defaults.ContainsKey(link.target)) continue;
            if (!used.Add(link.target))
            {
                Debug.LogWarning("Dos fichas activas comparten " + link.target.name, this);
                continue;
            }
            link.target.sharedMaterials = ValidMaterials(link) &&
                link.materials != null && link.materials.Length > 0
                ? link.materials : defaults[link.target];
            link.target.enabled = true;
        }
    }

    [ContextMenu("Revisar referencias de ropa")]
    private void Check()
    {
        int warnings = 0;
        var list = new HashSet<ClothingItem>();
        if (links == null || links.Length == 0) { Debug.LogWarning("Sin enlaces.",this); return; }
        foreach (Link link in links)
        {
            if (link == null || !link.item || !link.item.Data || !link.target)
            {
                Debug.LogError("Falta Item, Data o Target.",this);
                warnings++;
                continue;
            }
            list.Add(link.item);
            Renderer r = link.target;
            if (!r.transform.IsChildOf(transform) || !link.item.transform.IsChildOf(transform) ||
                r.transform.IsChildOf(link.item.transform) || !r.gameObject.activeSelf ||
                (link.materials != null && link.materials.Length > 0 &&
                 (link.materials.Length != r.sharedMaterials.Length ||
                  System.Array.Exists(link.materials, m => m == null))))
            {
                Debug.LogWarning("Revisa jerarquía, activación o materiales de " + r.name, r);
                warnings++;
            }
            if (r is SkinnedMeshRenderer skin && (!skin.sharedMesh ||
                skin.bones.Length == 0 || skin.bones.Length != skin.sharedMesh.bindposes.Length ||
                System.Array.Exists(skin.bones, b => b == null || !b.IsChildOf(transform))))
            {
                Debug.LogWarning("Revisa malla, huesos y bind poses de " + r.name, r);
                warnings++;
            }
        }
        foreach (ClothingItem item in GetComponentsInChildren<ClothingItem>(true))
            if (!list.Contains(item)) { warnings++; Debug.LogWarning("Sin enlace: " + item.name, item); }
        Debug.Log($"Ropa: {links.Length} enlaces, {list.Count} objetos y {warnings} avisos.", this);
    }
}
