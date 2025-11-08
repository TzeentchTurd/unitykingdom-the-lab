using UnityEngine;
using UnityEngine.UI;
using TMPro; // (V16.0: 推荐使用 TextMeshPro, 如果没有, 请使用 'public Text unitNameText;')

// 【【【 GDD V6.0 商店槽位 (Slot) UI 】】】
// 
// 
// 职责：
// 
// 
// 1. 接收 'Setup(UnitData)'
// 
// 
// 2. 显示 'unitData' 的信息 (名稱, 價格)
// 
// 
// 3. 当被点击时, 调用 'ShopManager.Instance.BuyItem()'
// 
public class ShopSlotUI : MonoBehaviour
{
    [Header("GDD V6.0 UI 引用")]
    public Image unitIcon; // (V6.0: 顯示頭像)
    public TextMeshProUGUI unitNameText; // (V6.0: 顯示名稱)
    public TextMeshProUGUI costText; // (V6.0: 顯示價格)

    // V6.0: 引用“商店总监”
    private ShopManager shopManager;

    // V6.0: 追踪此槽位“当前”正在出售的“蓝图”
    private UnitData currentUnitData;
    private int currentCost;

    // V16.0: 确保 100% 找到总监
    void Start()
    {
        // (V16.0: 我们的 ShopManager 挂在 Canvas 上)
        shopManager = GetComponentInParent<ShopManager>();

        // (V16.0: 确保按钮 100% 链接了 BuyThisItem)
        GetComponent<Button>().onClick.AddListener(BuyThisItem);
    }

    // GDD V6.0: 此函數被 'ShopManager.RefreshShopItems()' 調用
    public void Setup(UnitData unitData)
    {
        // 1. 存儲“藍圖”
        currentUnitData = unitData;

        // 2. (V16.0 範例: 暫定所有單位都賣 3 块钱)
        currentCost = 3;

        // 3. 刷新 UI 顯示
        if (unitNameText != null)
        {
            unitNameText.text = currentUnitData.unitName;
        }
        if (costText != null)
        {
            costText.text = $"Cost: {currentCost} E";
        }
        // (TODO V6.1: unitIcon.sprite = unitData.shopIcon;)
    }

    // GDD V6.0: 此函數被這個物體上的“Button”組件自動調用
    public void BuyThisItem()
    {
        // 1. 檢查框架是否有效
        if (shopManager == null || currentUnitData == null)
        {
            Debug.LogError("[GDD V6.0] 購買錯誤: 槽位未正確 Setup!");
            return;
        }

        // 2. 【【 GDD V6.0 核心 】】
        // 
        // 
        //    通知“商店总监” (ShopManager) 我们要“购买”这个单位
        shopManager.BuyItem(currentUnitData, currentCost);
    }
}