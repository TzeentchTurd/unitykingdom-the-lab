using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

// 【【【 GDD V4.0 商店核心 (已升級 GDD V7.0) 】】】
// 
// 
// GDD V7.0 重構: 
// 
// 
// “購買” 邏輯現在 100% 創建“隨機”的 'UnitInstance' (V23.0) 
// 
public class ShopManager : MonoBehaviour
{
    // ( ... V4.0/V6.0 引用 保持不變 ...)
    [Header("GDD V4.0 UI 引用")]
    public GameObject shopPanel;
    [Header("GDD V6.0 商店框架 (V16.0)")]
    public ShopPoolData shopPool;
    public List<ShopSlotUI> shopSlots;

    // ( ... Start() / ToggleShopPanel() / RefreshShopItems() 100% 保持不變 ...)
    // 
    // 
    // (因為 V6.0 刷新 邏輯只關心 'UnitData' (模板), 
    // 
    // 
    // (而 V7.0 隨機化 是在“購買”時才發生的)

    void Start()
    {
        if (shopPanel != null) { shopPanel.SetActive(false); }
    }
    public void ToggleShopPanel()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
            if (shopPanel.activeSelf) { RefreshShopItems(); }
        }
    }
    private void RefreshShopItems()
    {
        if (shopPool == null || PlayerInventory.Instance == null) { return; }
        int currentLevel = PlayerInventory.Instance.playerLegionLevel;
        List<UnitData> availableUnits = shopPool.GetAvailableUnits(currentLevel);
        if (availableUnits.Count == 0) { return; }

        Debug.Log($"[GDD V6.0] 商店刷新! (等級 {currentLevel})...");

        foreach (ShopSlotUI slot in shopSlots)
        {
            UnitData randomUnit = availableUnits[Random.Range(0, availableUnits.Count)];
            slot.Setup(randomUnit); // V7.0: 槽位 UI 仍然只顯示“模板” (UnitData)
        }
    }


    // 【【【 GDD V7.0 核心重構: “購買” 】】】
    // 
    // 
    // GDD V6.0 是 'ShopSlotUI' 在調用我們
    public void BuyItem(UnitData unitToBuy, int itemCost)
    {
        // 1. 檢查“庫存” (PlayerInventory)
        if (PlayerInventory.Instance == null) { return; }
        if (PlayerInventory.Instance.playerEssence >= itemCost)
        {
            PlayerInventory.Instance.playerEssence -= itemCost;
            UnitInstance newInstance = new UnitInstance(unitToBuy);

            // 【【【 GDD V10.1 核心重構 】】】
            // 
            // 
            // V10.1 (新): 100% 通知“库存” (Inventory)
            PlayerInventory.Instance.AddUnitToBench_AND_SPAWN(newInstance);

            Debug.Log($"[GDD V7.0] 购买成功: 花费 {itemCost} Essence " +
                      $"購買了 {newInstance.baseData.name} " +
                      $"(顏色: {newInstance.color}, 職業: {newInstance.profession})!");
        }
        else
        {
            // 4. 【 购买失败 】
            Debug.LogWarning($"[GDD V7.0] 购买失败! ... (省略)");
        }
    }
}