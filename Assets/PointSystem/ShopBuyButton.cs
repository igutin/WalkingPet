using UnityEngine;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ShopBuyButton : MonoBehaviour
{
    [SerializeField] private ShopUI shopUI;
    [SerializeField] private string itemId;

    private void Awake()
    {
        GetComponent<UnityEngine.UI.Button>()
            .onClick.AddListener(() => shopUI.Buy(itemId));
    }
}