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
    [SerializeField] private StyleData styleAsset;
    [SerializeField] private ColorData mainColor;
    [SerializeField] private ColorData[] extraColors;

    // Copia de los valores antiguos para la migración del editor.
    [SerializeField, HideInInspector] private bool catalogConverted;
    [SerializeField, HideInInspector] private FashionStyle style;
    [SerializeField, HideInInspector] private ClothingColor color;
    [SerializeField, HideInInspector] private ClothingColor[] additionalColors;

    [Header("Economy")]
    [SerializeField, Min(0)] private int purchasePrice;
    [SerializeField, Min(0)] private int salePrice;

    public string Id => id;
    public string DisplayName => displayName;
    public ClothingCategory Category => category;
    public StyleData Style => styleAsset;
    public ColorData Color => mainColor;
    public int PurchasePrice => purchasePrice;
    public int SalePrice => salePrice;

    public bool HasColor(ColorData requestedColor)
    {
        return requestedColor != null &&
            (mainColor == requestedColor ||
             (extraColors != null && System.Array.IndexOf(extraColors, requestedColor) >= 0));
    }
}
