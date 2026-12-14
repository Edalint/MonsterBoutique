
using UnityEngine;

public enum ClothingCategory
{
    Top = 0,
    Bottom = 1,
    Shoes = 2,
    Hat = 3,
    Accessory = 4
}

public enum FashionStyle
{
    Cute,
    Gothic,
    Casual
}

public enum ClothingColor
{
    Pink = 0,
    Black = 1,
    Purple = 2,
    Blue = 3
    
}

[CreateAssetMenu(
    fileName = "NewClothing",
    menuName = "Monster Boutique/Clothing"
)]
public class ClothingData : ScriptableObject
{
    [Header("General Information")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private ClothingCategory category;

    [Header("Fashion")]
    [SerializeField] private FashionStyle style;
    [SerializeField] private ClothingColor color;
    [SerializeField] private ClothingColor[] additionalColors;

    [Header("Economy")]
    [SerializeField, Min(0)] private int purchasePrice;
    [SerializeField, Min(0)] private int salePrice;

    public string Id => id;
    public string DisplayName => displayName;
    public ClothingCategory Category => category;
    public FashionStyle Style => style;
    public ClothingColor Color => color;
    public int PurchasePrice => purchasePrice;
    public int SalePrice => salePrice;

    public bool HasColor(ClothingColor requestedColor)
    {
        if (color == requestedColor)
        {
            return true;
        }

        if (additionalColors != null)
        {
            foreach (ClothingColor extraColor in additionalColors)
            {
                if (extraColor == requestedColor)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
