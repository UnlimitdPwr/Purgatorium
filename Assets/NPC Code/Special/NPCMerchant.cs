
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class NPCMerchantItem
{
    [Header("Item Information")]
    [SerializeField] private string itemID;
    [SerializeField] private int price;
    [SerializeField] private int stockAmount = -1;

    public string ItemID => itemID;
    public int Price => price;
    public int StockAmount => stockAmount;

    public bool IsAvailable => stockAmount != 0;

    public bool PurchaseStock()
    {
        if (stockAmount == 0)
            return false;

        if (stockAmount > 0)
            stockAmount--;

        return true;
    }
}

[DisallowMultipleComponent]
public class NPCMerchant : MonoBehaviour
{
    [Header("Merchant Information")]
    [SerializeField] private string merchantID;
    [SerializeField] private string merchantName;

    [Header("Merchant Inventory")]
    [SerializeField]
    private List<NPCMerchantItem> inventory =
        new List<NPCMerchantItem>();

    [Header("Shop Events")]
    [SerializeField] private UnityEvent onShopOpened;
    [SerializeField] private UnityEvent onShopClosed;

    private bool isShopOpen;

    public string MerchantID => merchantID;
    public string MerchantName => merchantName;
    public bool IsShopOpen => isShopOpen;

    public IReadOnlyList<NPCMerchantItem> Inventory => inventory;

    public void OpenShop()
    {
        if (isShopOpen)
            return;

        isShopOpen = true;
        onShopOpened?.Invoke();

        Debug.Log($"{merchantName} opened their shop.", this);
    }

    public void CloseShop()
    {
        if (!isShopOpen)
            return;

        isShopOpen = false;
        onShopClosed?.Invoke();

        Debug.Log($"{merchantName} closed their shop.", this);
    }

    public NPCMerchantItem GetItem(string itemID)
    {
        return inventory.Find(item => item.ItemID == itemID);
    }

    public bool TryPurchaseStock(string itemID)
    {
        NPCMerchantItem item = GetItem(itemID);

        if (item == null)
            return false;

        return item.PurchaseStock();
    }

    [ContextMenu("Test: Open Shop")]
    private void TestOpenShop()
    {
        OpenShop();
    }

    [ContextMenu("Test: Close Shop")]
    private void TestCloseShop()
    {
        CloseShop();
    }
}
