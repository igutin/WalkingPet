using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ShopItem
{
    public string id;
    public string displayName;
    public int cost;
    public bool oneTimePurchase;
}

[Serializable]
public class ShopState
{
    public List<string> purchasedIds = new List<string>();
}

public class ShopManager : MonoBehaviour
{
    [Header("Catalog")]
    [SerializeField] private List<ShopItem> catalog = new List<ShopItem>();

    [Header("Debug")]
    [SerializeField] private bool logPurchases = true;

    public event Action<ShopItem> OnItemPurchased;

    private ShopState state = new ShopState();

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "shop.json");

    private void Awake() => Load();

    public IReadOnlyList<ShopItem> Catalog => catalog;

    public bool IsPurchased(string itemId) =>
        state.purchasedIds.Contains(itemId);

    public ShopItem GetItem(string id) =>
        catalog.Find(i => i.id == id);

    public bool TryPurchase(string itemId)
    {
        ShopItem item = GetItem(itemId);
        if (item == null)
        {
            Debug.LogWarning($"[Shop] Unknown item: {itemId}");
            return false;
        }

        if (item.oneTimePurchase && IsPurchased(itemId))
        {
            Debug.LogWarning($"[Shop] Already owned: {item.displayName}");
            return false;
        }

        if (PointManager.Instance == null ||
            !PointManager.Instance.TrySpendPoints(item.cost))
            return false;

        if (item.oneTimePurchase && !state.purchasedIds.Contains(itemId))
            state.purchasedIds.Add(itemId);

        Save();

        if (logPurchases)
            Debug.Log($"[Shop] Purchased {item.displayName} for {item.cost} pts.");

        OnItemPurchased?.Invoke(item);
        return true;
    }

    private void Load()
    {
        if (!File.Exists(SavePath)) return;
        try
        {
            state = JsonUtility.FromJson<ShopState>(File.ReadAllText(SavePath))
                    ?? new ShopState();
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load shop: {e.Message}");
            state = new ShopState();
        }
    }

    private void Save()
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(state, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save shop: {e.Message}");
        }
    }
}