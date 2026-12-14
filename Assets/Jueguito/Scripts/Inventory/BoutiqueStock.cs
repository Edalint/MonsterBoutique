using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(DressUpManager))]
[DisallowMultipleComponent]
public class BoutiqueStock : MonoBehaviour
{
    [System.Serializable]
    private class Row
    {
        public ClothingData item;
        [Min(0)] public int initialQuantity = 1;
        public Button button;
    }

    [SerializeField] private Row[] rows = new Row[0];
    [Header("Prueba en Play")]
    [SerializeField] private ClothingData testItem;

    // Solo existen durante la partida. No conservamos los botones entre escenas.
    private static readonly Dictionary<ClothingData, int> quantities =
        new Dictionary<ClothingData, int>();
    private readonly Dictionary<ClothingData, Row> catalog =
        new Dictionary<ClothingData, Row>();
    private readonly Dictionary<Button, string> labels = new Dictionary<Button, string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        quantities.Clear();
        initialized = false;
        Cash = Revenue = CostOfSales = Restocking = 0;
        Receipt = "";
    }

    private void Awake()
    {
        if (!initialized)
        {
            Cash = Mathf.Max(0, startingCash);
            initialized = true;
        }
        var buttons = new HashSet<Button>();
        foreach (Row row in rows)
        {
            if (row == null || row.item == null || catalog.ContainsKey(row.item))
            {
                Debug.LogError("Fila de stock sin prenda o repetida.", this);
                continue;
            }

            catalog.Add(row.item, row);
            if (!quantities.ContainsKey(row.item))
                quantities.Add(row.item, Mathf.Max(0, row.initialQuantity));

            if (row.button == null || !buttons.Add(row.button))
            {
                Debug.LogError("Falta un botón o está repetido: " + row.item.name, this);
                continue;
            }
            TMP_Text label = row.button.GetComponentInChildren<TMP_Text>(true);
            if (label != null) labels.Add(row.button, label.text.Trim());
            else Debug.LogWarning("Falta el texto TMP en " + row.button.name, row.button);
            Refresh(row);
        }
    }

    public int GetQuantity(ClothingData item)
    {
        return item != null && catalog.ContainsKey(item) &&
            quantities.TryGetValue(item, out int amount) ? amount : 0;
    }

    public bool CanEquip(ClothingData item)
    {
        return GetQuantity(item) > 0;
    }

    private void Refresh(Row row)
    {
        if (row.button == null) return;
        int n = GetQuantity(row.item);
        row.button.interactable = n > 0;
        if (!labels.TryGetValue(row.button, out string title)) return;
        TMP_Text label = row.button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.text = n > 0 ? $"{title} (x{n})" : $"{title} · Agotada";
    }

    [Header("Economía de la partida")]
    [SerializeField, Min(0)] private int startingCash = 100;
    [SerializeField, Range(0, 100)] private int minimumScore = 75;
    public static long Cash { get; private set; }
    public static long Revenue { get; private set; }
    public static long CostOfSales { get; private set; }
    public static long Restocking { get; private set; }
    public static long Margin => Revenue - CostOfSales;
    public static string Receipt { get; private set; }
    private static bool initialized;

    public List<ClothingData> Products()
    {
        var result = new List<ClothingData>();
        foreach (Row row in rows)
            if (row != null && row.item != null && catalog.TryGetValue(row.item, out Row first)
                && first == row) result.Add(row.item);
        return result;
    }

    public bool BuyOne(ClothingData item)
    {
        if (!ShopAccess.Allows(this) || item == null ||
            item.PurchasePrice < 0 || Cash < item.PurchasePrice) return false;
        if (!TryChange(item, 1)) return false;
        Cash -= item.PurchasePrice;
        Restocking += item.PurchasePrice;
        return true;
    }

    public bool ResolveSale(OrderData order, OrderResult result, ClothingData[] outfit)
    {
        VisitSession visit = VisitSession.Instance;
        if (ShopAccess.Busy || visit == null || !visit.IsInProgress ||
            visit.CurrentOrder != order || result == null || outfit == null) return false;

        if (!result.IsComplete || result.TotalPercent < minimumScore)
        {
            Receipt = $"Sin venta · Caja: {Cash}";
            return true;
        }

        // Una unidad por categoría solicitada. Validar todas antes de modificar el stock.
        var basket = new List<ClothingData>();
        long price = 0, cost = 0;
        foreach (ClothingCategory category in new HashSet<ClothingCategory>(order.RequiredCategories))
        {
            ClothingData item = System.Array.Find(outfit, x => x != null && x.Category == category);
            if (!CanEquip(item) || item.SalePrice < 0 || item.PurchasePrice < 0) return false;
            basket.Add(item);
            price += item.SalePrice;
            cost += item.PurchasePrice;
        }
        if (basket.Count == 0) return false;
        foreach (ClothingData item in basket)
        {
            quantities[item]--;
            Refresh(catalog[item]);
        }
        Cash += price;
        Revenue += price;
        CostOfSales += cost;
        Receipt = $"Venta: {price} · Margen: {price - cost} · Caja: {Cash}";
        return true;
    }

    public bool TryChange(ClothingData item, int delta)
    {
        if (item == null || !catalog.TryGetValue(item, out Row row)) return false;
        long next = (long)GetQuantity(item) + delta;
        if (next < 0 || next > int.MaxValue) return false;
        quantities[item] = (int)next;
        Refresh(row);
        if (next == 0)
        {
            DressUpManager wardrobe = GetComponent<DressUpManager>();
            if (wardrobe.GetEquippedData(item.Category) == item)
            {
                wardrobe.RemoveSlot(item.Category);
                OrderManager manager = FindFirstObjectByType<OrderManager>();
                if (manager != null) manager.ClearResult();
            }
        }
        return true;
    }

    private void Test(int delta)
    {
        if (!Application.isPlaying) return;
        if (!TryChange(testItem, delta))
            Debug.LogWarning("Revisa Test Item y las unidades disponibles.", this);
    }

    [ContextMenu("Prueba - Retirar una unidad")]
    private void RemoveOne() => Test(-1);

    [ContextMenu("Prueba - Reponer una unidad")]
    private void AddOne() => Test(1);
}
