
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
