using UnityEngine;
using TMPro;
using System.Linq;

public class OrderManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DressUpManager dressUpManager;

    [Header("Test Orders")]
    [SerializeField] private OrderData[] orders;

    [Header("UI")]
    [SerializeField] private TMP_Text requestText;
    [SerializeField] private TMP_Text resultText;

    private int currentOrderIndex = 0;
    private OrderData currentOrder;

    public OrderData CurrentOrder => currentOrder;

    public OrderResult LastResult { get; private set; }

    private void Start()
    {
        if (dressUpManager == null ||
            requestText == null ||
            resultText == null)
        {
            Debug.LogError("Faltan referencias en OrderManager");
            enabled = false;
            return;
        }

        VisitSession session = VisitSession.Instance;
        if (session != null && session.IsInProgress)
        {
            SetOrder(session.CurrentOrder);
            return;
        }

        // Pedido provisional para probar la escena
        if (currentOrder == null &&
            orders != null && orders.Length > 0)
        {
            SetOrder(orders[0]);
        }
    }

    // Recibir un pedido
    public void SetOrder(OrderData order)
    {
        if (order == null ||
            order.Customer == null ||
            order.RequiredCategories == null ||
            order.RequiredCategories.Length == 0 ||
            (order.RequiresStyle && order.RequiredStyle == null) ||
            (order.RequiredColors != null && order.RequiredColors.Any(c => c == null)))
        {
            currentOrder = null;
            LastResult = null;

            requestText.text = "Pedido no disponible";
            resultText.text = "";

            Debug.LogWarning("Revisa la migración, la clienta, las categorías y las fichas del pedido");
            return;
        }

        currentOrder = order;

        ShowOrderDetails();
        ClearResult();
    }

    // Mostrar exclusivamente los detalles
    private void ShowOrderDetails()
    {
        string style = currentOrder.RequiresStyle
            ? currentOrder.RequiredStyle.DisplayName
            : "Libre";

        string colors = "Libres";

        if (currentOrder.RequiredColors != null &&
            currentOrder.RequiredColors.Length > 0)
        {
            colors = string.Join(", ",
                currentOrder.RequiredColors
                    .Distinct()
                    .Select(color => color.DisplayName));
        }

        string categories = string.Join(", ",
            currentOrder.RequiredCategories
                .Distinct()
                .Select(CategoryLabel));

        requestText.text =
            $"Estilo: {style}\n" +
            $"Colores: {colors}\n" +
            $"Prendas: {categories}\n" +
            $"«{currentOrder.Quote}»";
    }

    // Evaluar el conjunto
    public void ConfirmOutfit()
    {
        if (ShopAccess.Busy || !isActiveAndEnabled || currentOrder == null)
        {
            return;
        }

        VisitSession session = VisitSession.Instance;
        if (session != null && session.Result != null) return;

        LastResult = OutfitEvaluator.Evaluate(
            currentOrder,
            dressUpManager
        );

        if (LastResult == null)
        {
            return;
        }

        if (session != null && session.IsInProgress &&
            session.CurrentOrder == currentOrder)
        {
            ClothingData[] outfit = dressUpManager.GetEquippedClothes();
            BoutiqueStock stock = dressUpManager.GetComponent<BoutiqueStock>();
            if (stock == null || !stock.ResolveSale(currentOrder, LastResult, outfit))
            {
                resultText.text = "Revisa las existencias y el componente Boutique Stock.";
                LastResult = null;
                return;
            }
            session.CompleteVisit(LastResult, outfit);
            return;
        }

        string styleResult = LastResult.HasStyleRequirement
            ? $"{LastResult.StylePercent:0.#}%"
            : "No solicitado";

        string colorResult = LastResult.HasColorRequirement
            ? $"{LastResult.ColorPercent:0.#}%"
            : "No solicitado";

        resultText.text =
            $"Estilo: {styleResult} | Color: {colorResult}\n" +
            $"Categorias: {LastResult.CategoryPercent:0.#}%\n" +
            $"Satisfaccion: {LastResult.TotalPercent:0.#}%";

        Debug.Log(
            $"Resultado del pedido: {LastResult.TotalPercent:0.#}%"
        );
    }

    public void ClearResult()
    {
        LastResult = null;

        if (resultText != null)
        {
            resultText.text = "Confirma tu conjunto.";
        }
    }

    // Cambiar pedido durante las pruebas
    [ContextMenu("Test - Next Order")]
    public void NextOrder()
    {
        if (VisitSession.Instance != null && VisitSession.Instance.IsInProgress)
            return;

        if (!Application.isPlaying ||
            !isActiveAndEnabled ||
            orders == null ||
            orders.Length == 0)
        {
            return;
        }

        currentOrderIndex++;

        if (currentOrderIndex >= orders.Length)
        {
            currentOrderIndex = 0;
        }

        SetOrder(orders[currentOrderIndex]);
    }

    // Nombres visibles en la interfaz
    private static string CategoryLabel(ClothingCategory category)
    {
        switch (category)
        {
            case ClothingCategory.Top: return "Superior";
            case ClothingCategory.Bottom: return "Inferior";
            case ClothingCategory.Shoes: return "Zapatos";
            case ClothingCategory.Hat: return "Gorro";
            case ClothingCategory.Accessory: return "Accesorios";
            default: return category.ToString();
        }
    }

}
