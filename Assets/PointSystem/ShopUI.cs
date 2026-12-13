using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text feedbackText;

    [Header("Test Item")]
    [Tooltip("ID of the test item to buy when the Test Buy button is clicked.")]
    [SerializeField] private string testItemId = "test_item";

    private void Start()
    {
        if (PointManager.Instance != null)
            PointManager.Instance.OnPointsChanged += UpdateBalance;

        if (shopManager != null)
            shopManager.OnItemPurchased += OnItemPurchased;

        UpdateBalance(PointManager.Instance != null
            ? PointManager.Instance.TotalPoints : 0);

        if (feedbackText != null)
            feedbackText.text = "";

        // Start with the shop closed.
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    // Hook to the "Shop" button.
    public void OpenShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(true);

        if (feedbackText != null)
            feedbackText.text = "";

        UpdateBalance(PointManager.Instance != null
            ? PointManager.Instance.TotalPoints : 0);
    }

    // Hook to the "Close" button.
    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    // Hook to the test buy button (or any generic buy button).
    public void BuyTestItem()
    {
        Buy(testItemId);
    }

    // Generic buy.
    public void Buy(string itemId)
    {
        if (shopManager == null) return;

        bool ok = shopManager.TryPurchase(itemId);

        if (feedbackText != null)
            feedbackText.text = ok
                ? "Purchased!"
                : "Not enough points (need 1).";
    }

    private void UpdateBalance(int total)
    {
        if (balanceText != null)
            balanceText.text = $"{total} pts";
    }

    private void OnItemPurchased(ShopItem item)
    {
        Debug.Log($"[ShopUI] Item purchased: {item.displayName}");
    }

    private void OnDestroy()
    {
        if (PointManager.Instance != null)
            PointManager.Instance.OnPointsChanged -= UpdateBalance;

        if (shopManager != null)
            shopManager.OnItemPurchased -= OnItemPurchased;
    }
}