using UnityEngine;

public class WardrobeChoice : MonoBehaviour
{
    [SerializeField] private DressUpManager wardrobe;
    [SerializeField] private OrderManager orders;
    [SerializeField] private ClothingCategory category = ClothingCategory.Shoes;
    [SerializeField, Min(-1)] private int index = 0;

    // Asigna este método al On Click del botón nuevo una sola vez.
    public void SelectItem()
    {
        if (!wardrobe || !orders || index < -1)
        {
            Debug.LogError("Revisa Wardrobe, Orders e Index.", this);
            return;
        }
        wardrobe.EquipSlot(category, index);
        orders.ClearResult();
    }
}
