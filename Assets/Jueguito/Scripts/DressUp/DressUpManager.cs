
using UnityEngine;

public class DressUpManager : MonoBehaviour
{
    [SerializeField] private ClothingSlot[] slots;

    private void Start()
    {
        if (slots == null)
        {
            return;
        }

        foreach (ClothingSlot slot in slots)
        {
            if (slot != null)
            {
                RemoveSlot(slot.Category);
                if (slot.InitialIndex >= 0)
                    EquipSlot(slot.Category, slot.InitialIndex);
            }
        }
    }

    // Buscar una categoria
    private ClothingSlot FindSlot(ClothingCategory category)
    {
        if (slots == null)
        {
            return null;
        }

        foreach (ClothingSlot slot in slots)
        {
            if (slot != null && slot.Category == category)
            {
                return slot;
            }
        }

        return null;
    }

    // Equipar cualquier categoria de ropa
    public void EquipSlot(ClothingCategory category, int index)
    {
        ClothingSlot slot = FindSlot(category);

        if (slot == null)
        {
            Debug.LogWarning("No existe el slot: " + category);
            return;
        }

        GameObject[] items = slot.Items;

        if (items == null || index < -1 || index >= items.Length)
        {
            Debug.LogWarning("Indice de prenda no valido");
            return;
        }

        // El inventario pertenece exclusivamente al vestidor.
        if (index >= 0 && TryGetComponent(out BoutiqueStock stock))
        {
            GameObject target = items[index];
            ClothingItem item = target != null ? target.GetComponent<ClothingItem>() : null;
            if (item == null || !stock.CanEquip(item.Data) || item.Data.Category != category)
            {
                Debug.LogWarning($"Prenda agotada o sin configurar: {category} [{index}]", this);
                return;
            }
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
            {
                items[i].SetActive(i == index);
            }
        }
    }

    // Desequipar cualquier categoria
    public void RemoveSlot(ClothingCategory category)
    {
        EquipSlot(category, -1);
    }

    // Obtener los datos de cualquier prenda equipada
    public ClothingData GetEquippedData(ClothingCategory category)
    {
        ClothingSlot slot = FindSlot(category);

        if (slot == null || slot.Items == null)
        {
            return null;
        }

        foreach (GameObject clothing in slot.Items)
        {
            if (clothing != null && clothing.activeSelf)
            {
                ClothingItem item =
                    clothing.GetComponent<ClothingItem>();

                if (item != null && item.Data != null &&
                    item.Data.Category == category)
                {
                    return item.Data;
                }

                Debug.LogWarning("Datos incorrectos en: " + clothing.name);
                return null;
            }
        }

        return null;
    }

    // Guardar fichas de prendas, sin objetos de la escena.
    public ClothingData[] GetEquippedClothes()
    {
        var items = new System.Collections.Generic.List<ClothingData>();
        if (slots == null) return items.ToArray();
        foreach (ClothingSlot slot in slots)
        {
            if (slot == null) continue;
            ClothingData data = GetEquippedData(slot.Category);
            if (data != null) items.Add(data);
        }
        return items.ToArray();
    }

    // null indica ropa inicial. Un array vacío indica que se quitó todo.
    public void ShowOutfit(ClothingData[] outfit)
    {
        if (slots == null) return;
        foreach (ClothingSlot slot in slots)
        {
            if (slot == null || slot.Items == null) continue;
            if (outfit == null)
            {
                EquipSlot(slot.Category, slot.InitialIndex);
                continue;
            }
            int selected = -1;
            for (int i = 0; i < slot.Items.Length; i++)
            {
                GameObject obj = slot.Items[i];
                if (obj == null) continue;
                ClothingItem item = obj.GetComponent<ClothingItem>();
                if (item != null && item.Data != null &&
                    item.Data.Category == slot.Category &&
                    System.Array.IndexOf(outfit, item.Data) >= 0)
                {
                    selected = i;
                    break;
                }
            }
            EquipSlot(slot.Category, selected);
        }
    }

    // Compatibilidad con los botones anteriores
    public void EquipTop(int index)
    {
        EquipSlot(ClothingCategory.Top, index);
    }

    public void EquipBottom(int index)
    {
        EquipSlot(ClothingCategory.Bottom, index);
    }

    public void RemoveTop()
    {
        RemoveSlot(ClothingCategory.Top);
    }

    public void RemoveBottom()
    {
        RemoveSlot(ClothingCategory.Bottom);
    }

    public ClothingData CurrentTop =>
        GetEquippedData(ClothingCategory.Top);

    public ClothingData CurrentBottom =>
        GetEquippedData(ClothingCategory.Bottom);

    // Prueba del conjunto equipado
    [ContextMenu("Test - Show Outfit Data")]
    private void ShowOutfitData()
    {
        int total = 0;

        if (slots == null)
        {
            return;
        }

        foreach (ClothingSlot slot in slots)
        {
            if (slot == null)
            {
                continue;
            }

            ClothingData data = GetEquippedData(slot.Category);

            if (data != null)
            {
                Debug.Log($"{data.DisplayName} | {data.Style} | {data.Color}");

                total += data.SalePrice;
            }
        }

        Debug.Log($"Precio total del conjunto: {total} monedas");
    }
}
