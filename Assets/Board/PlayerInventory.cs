using UnityEngine;
using System.Collections.Generic;

// 【【【 GDD V15.1 核心 (V14.x 召回 修复) 】】】
// 
// 
// V15.1: 100% 修复了 GDD V14.x “数据” 与“视觉” 100% 断开的 BUG
// 
public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }

    [Header("GDD V3.0 備戰席 (V7.0)")]

    [Tooltip("GDD V7.0: 備戰席  100% 儲存“單位實例” (Data Only)")]
    public List<UnitInstance> benchUnits;

    // ( ... GDD V5.0 经济 [cite: 139-147] 100% 保持不变 ...)
    [Header("GDD V5.0 玩家经济 (V1.7)")]
    public int playerEssence = 10;
    public int playerLegionLevel = 1;
    public int playerPopulationCap = 3;
    public int nextLevelCost = 5;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else
        {
            Instance = this;
            if (benchUnits == null) { benchUnits = new List<UnitInstance>(); }
        }
    }

    // ( ... GDD V5.0 升级 100% 保持不变 ...)
    [ContextMenu("Upgrade Legion Level (GDD V5.0)")]
    public void UpgradeLegionLevel()
    {
        if (playerEssence >= nextLevelCost)
        {
            playerEssence -= nextLevelCost;
            playerLegionLevel++;
            playerPopulationCap++;
            nextLevelCost += 5;
            Debug.Log($"[GDD V5.0] 軍團階級提升! ...");
        }
        else { Debug.LogWarning($"[GDD V5.0] 升級失敗! ..."); }
    }


    // (V10.2 核心: V10.2 'DraggableUnit' 100% 调用)
    public void AddUnitToBench_DATA_ONLY(UnitInstance unitInstance)
    {
        benchUnits.Add(unitInstance);
    }

    // (V10.2 核心: V10.2 'ShopManager' 100% 调用)
    public void AddUnitToBench_AND_SPAWN(UnitInstance unitInstance)
    {
        benchUnits.Add(unitInstance);
        if (BenchManager.Instance != null)
        {
            BenchManager.Instance.SpawnUnitToBench(unitInstance);
        }
    }

    // (V10.2 核心: V10.2 'DraggableUnit' 100% 调用)
    public void RemoveUnitFromBench_DATA_ONLY(UnitInstance unitInstance)
    {
        benchUnits.Remove(unitInstance);
    }

    // 【【【 GDD V15.1 核心 (V14.x 召回 修复) 】】】
    // 
    // 
    // V15.1: 100% 实现了 GDD V14.0 100% 缺失的 "RespawnAllBenchUnits_VISUAL_ONLY"
    public void RespawnAllBenchUnits_VISUAL_ONLY()
    {
        if (BenchManager.Instance == null)
        {
            Debug.LogError("[GDD V15.1 灾难] 'BenchManager' 100% 丢失!");
            return;
        }

        // V15.1: 100% 遍历“数据” (V7.0)
        foreach (UnitInstance instance in benchUnits)
        {
            // V15.1: 100%“重新生成” (V10.1)
            BenchManager.Instance.SpawnUnitToBench(instance);
        }
    }
}