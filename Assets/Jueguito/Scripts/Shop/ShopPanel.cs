using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : MonoBehaviour
{
    public TMP_Text balance, title, description, message;
    public Button previous, next, buy, back;
    private List<ClothingData> products;
    private BoutiqueStock stock;
    private int index;

    private void Awake()
    {
        if (previous) previous.interactable = false;
        if (next) next.interactable = false;
        if (buy) buy.interactable = false;
        if (back) back.interactable = false;
        if (!ShopAccess.Busy)
        {
            if (message) message.text = "Abre la tienda desde el vestidor.";
            Debug.LogWarning("Acceso directo a Shop_Scene bloqueado.");
        }
    }

    public bool Bind(ShopAccess portal, BoutiqueStock inventory)
    {
        if (!portal || !inventory || !balance || !title || !description || !message ||
            !previous || !next || !buy || !back) return false;
        stock = inventory;
        products = stock.Products();
        previous.onClick.AddListener(() => Move(-1));
        next.onClick.AddListener(() => Move(1));
        buy.onClick.AddListener(Purchase);
        back.onClick.AddListener(portal.CloseShop);
        back.interactable = true;
        previous.interactable = next.interactable = products.Count > 1;
        Draw("");
        return true;
    }

    private void Move(int step)
    {
        if (products.Count == 0) return;
        index = (index + step + products.Count) % products.Count;
        Draw("");
    }

    private void Purchase()
    {
        if (products.Count == 0) return;
        ClothingData item = products[index];
        Draw(stock.BuyOne(item) ? $"Has comprado {item.DisplayName} por {item.PurchasePrice}." :
            "No se pudo completar la compra.");
    }

    private void Draw(string note)
    {
        balance.text = $"Caja: {BoutiqueStock.Cash}    |    Ventas: {BoutiqueStock.Revenue}    |    Margen: {BoutiqueStock.Margin}";
        if (products.Count == 0)
        {
            title.text = "Catálogo vacío";
            description.text = "Configura Rows en el vestidor.";
            message.text = "";
            buy.interactable = false;
            return;
        }
        ClothingData item = products[index];
        title.text = $"{item.DisplayName}    ({index + 1}/{products.Count})";
        description.text = $"En stock: {stock.GetQuantity(item)}\nCoste: {item.PurchasePrice}     Venta: {item.SalePrice}";
        buy.interactable = item.PurchasePrice >= 0 && BoutiqueStock.Cash >= item.PurchasePrice &&
            stock.GetQuantity(item) < int.MaxValue;
        message.text = note + (BoutiqueStock.Cash < item.PurchasePrice ? "\nSaldo insuficiente." : "");
    }
}
