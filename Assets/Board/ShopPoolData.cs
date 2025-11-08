using UnityEngine;
using System.Collections.Generic;

// 【【【 GDD V6.0 核心: 商店商品池 (V16.0) 】】】
// 
// 
// 這是一個 ScriptableObject 藍圖
// 
// 
// 它定義了“商店”在“不同軍團階級”  时可以刷新出哪些“單位藍圖”
// 
[CreateAssetMenu(fileName = "NewShopPool", menuName = "GDD/New Shop Pool Data")]
public class ShopPoolData : ScriptableObject
{
    // GDD V6.0: 我們需要一個“池” (Pool)
    [System.Serializable]
    public class UnitPool
    {
        [Tooltip("GDD V5.0: 這個“池”對應的“軍團階級” (Legion Level)")]
        public int legionLevel;

        [Tooltip("GDD V6.0: 屬於這個“池”的所有“單位藍圖” (UnitData)")]
        public List<UnitData> unitsInPool;
    }

    [Header("GDD V23.0 混沌生成 ")]
    [Tooltip("GDD V6.0: 所有的“單位刷新池”列表")]
    public List<UnitPool> unitPools;


    // GDD V6.0 核心邏輯: 
    // 
    // 
    // 根據 V5.0 的“軍團階級”, 獲取當前所有“可刷新”的單位
    // 
    public List<UnitData> GetAvailableUnits(int currentLegionLevel)
    {
        List<UnitData> availableUnits = new List<UnitData>();

        // 遍歷所有“池”
        foreach (UnitPool pool in unitPools)
        {
            // 如果我們的“階級” (Level) 大於等於“池”的“階級”
            if (currentLegionLevel >= pool.legionLevel)
            {
                // (V16.0) 就把這個“池”裡的所有單位都“解鎖”
                availableUnits.AddRange(pool.unitsInPool);
            }
        }

        // 返回一個包含所有“已解鎖”單位的“大池”
        return availableUnits;
    }
}