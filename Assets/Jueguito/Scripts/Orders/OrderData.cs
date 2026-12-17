using UnityEngine;

[CreateAssetMenu(
    fileName = "NewOrder",
    menuName = "Monster Boutique/Order"
)]
public class OrderData : ScriptableObject
{
    [Header("General Information")]
    [SerializeField] private string id;
    [SerializeField] private string orderName;
    [SerializeField] private CustomerData customer;

    [Header("Ayuda del vestidor")]
    [InspectorName("Mostrar ayuda al entrar")]
    [SerializeField] private bool showDressUpHelp;
    public bool ShowDressUpHelp => showDressUpHelp;

    [Header("Order Summary")]
    [SerializeField, TextArea(2, 4)]
    private string quote;

    [Header("Style Requirement")]
    [SerializeField] private bool requiresStyle = true;
    [SerializeField] private StyleData requestedStyle;
    [SerializeField, HideInInspector] private bool catalogConverted;
    [SerializeField, HideInInspector] private FashionStyle requiredStyle;

    [Header("Color Requirements")]
    [SerializeField] private ColorData[] requestedColors;
    [SerializeField, HideInInspector] private ClothingColor[] requiredColors;

    [Header("Required Categories")]
    [SerializeField] private ClothingCategory[] requiredCategories;

    public string Id => id;
    public string OrderName => orderName;
    public CustomerData Customer => customer;
    public string Quote => quote;

    public bool RequiresStyle => requiresStyle;
    public StyleData RequiredStyle => requestedStyle;

    public ColorData[] RequiredColors => requestedColors;
    public ClothingCategory[] RequiredCategories => requiredCategories;
}
