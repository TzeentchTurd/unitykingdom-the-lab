using UnityEngine;
using System.Collections.Generic;

// 【【【 GDD V14.2 核心 (V12.0 "骨架"灾难 100% 最终修复) 】】】
// 
// 
// V14.2: 100% 修复了 V12.0 100% 删除了 GDD V2.1“索敌” AI 的灾难
// V14.2: 100% 恢复了 'FindClosestOpponent' 和 'FindClosestDownedOpponent'
// 
// 
// (V12.0 修复了 "复制" BUG 和 "V12.0 架构" BUG)
// 
public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance { get; private set; }

    [Header("GDD V1.7 动态 (总表)")]
    // (V1.7: 100% 包含“所有” 激活的 (V12.0 已注册) 单位, 100% 包含玩家和敌人)
    public List<UnitPresenter> allUnits = new List<UnitPresenter>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else { Instance = this; }
    }

    // 【 GDD V12.0 核心 (修复 BUG 2 和 3) 】
    public void RegisterUnit(UnitPresenter unitPresenter)
    {
        if (unitPresenter != null && !allUnits.Contains(unitPresenter))
        {
            allUnits.Add(unitPresenter);
            // V12.0: 100% "激活" 'Update' (设置为 'isRegistered = true')
            unitPresenter.SetIsRegistered(true);
        }
    }

    // 【 GDD V12.0 核心 (修复 BUG 2 和 3) 】
    public void UnregisterUnit(UnitPresenter unitPresenter)
    {
        if (unitPresenter != null)
        {
            // V12.0: 100% "关闭" 'Update' (100% 修复 'MissingRef')
            unitPresenter.SetIsRegistered(false);
            allUnits.Remove(unitPresenter);
        }
    }


    // (V1.7) 100% 清理“所有”单位 (V10.1 TODO: 100% 需要重构)
    public void ClearAllUnits()
    {
        // 【【【 GDD V10.1 核心: 100% 只清理“敌人” 】】】
        List<UnitPresenter> enemiesToClear = new List<UnitPresenter>();
        foreach (UnitPresenter unit in allUnits)
        {
            if (unit != null && unit.team != Team.Player)
            {
                enemiesToClear.Add(unit);
            }
        }

        foreach (UnitPresenter enemy in enemiesToClear)
        {
            // V12.0: 100% 先“关闭 Update”, 再“销毁”
            UnregisterUnit(enemy);
            if (enemy != null) { Destroy(enemy.gameObject); }
        }
    }

    // 【 GDD V12.0 核心 (100% 修复“复制” BUG) 】
    // 
    // 
    // V12.0: 100% 在“关卡过渡” (V9.0) 时 100% 被 'GameFlowManager' 调用
    public void RecallAllPlayerUnits()
    {
        List<UnitPresenter> playerUnitsToRecall = new List<UnitPresenter>();
        foreach (UnitPresenter unit in allUnits)
        {
            if (unit != null && unit.team == Team.Player)
            {
                playerUnitsToRecall.Add(unit);
            }
        }

        foreach (UnitPresenter playerUnit in playerUnitsToRecall)
        {
            // V12.0: 100% 先“关闭 Update”, 再“销毁”
            UnregisterUnit(playerUnit);

            // V12.0 (GDD V10.1 TODO): 100% 在这里“召回” (Recall) “数据”
            UnitInstance instanceToRecall = playerUnit.GetInstanceForRecall();
            if (instanceToRecall != null)
            {
                // 100% 归还“数据” (V12.3 TODO: 100% 确保 'PlayerInventory' 100% 存在)
                if (PlayerInventory.Instance != null)
                {
                    PlayerInventory.Instance.AddUnitToBench_DATA_ONLY(instanceToRecall);
                }
            }

            // 100% 销毁“视觉”
            if (playerUnit != null) { Destroy(playerUnit.gameObject); }
        }
    }


    // 【【【 GDD V14.2 核心 (100% 恢复 GDD V2.1 AI 逻辑) 】】】
    // 
    // 
    // V14.2: 100% 修复了 V12.0 100% 删除了 V2.1 'FindClosestOpponent' 的灾难
    // 
    // 
    public UnitPresenter FindClosestOpponent(UnitPresenter self)
    {
        UnitPresenter closestTarget = null;
        float minDistance = float.MaxValue;

        // V2.1: 100% 遍历“所有”已注册的单位
        foreach (UnitPresenter unit in allUnits)
        {
            if (unit == null || unit == self || unit.team == self.team)
                continue;

            // V2.1: 100% 必须是“可攻击”的目标 (100% 不是 'Downed' 或 'Removed')
            if (unit.currentState == UnitPresenter.UnitState.Downed ||
                unit.currentState == UnitPresenter.UnitState.Removed)
                continue;

            float distance = Vector3.Distance(self.transform.position, unit.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTarget = unit;
            }
        }
        return closestTarget; // 100% 返回 (或 100% 'null')
    }
    // 【【【 GDD V14.2 核心 (100% 恢复 GDD V2.1 AI 逻辑) 】】】


    // 【【【 GDD V14.2 核心 (100% 恢复 GDD V2.1 AI 逻辑) 】】】
    // 
    // 
    // V14.2: 100% 修复了 V12.0 100% 删除了 V2.1 'FindClosestDownedOpponent' 的灾难
    // 
    // 
    public UnitPresenter FindClosestDownedOpponent(UnitPresenter self)
    {
        UnitPresenter closestDownedTarget = null;
        float minDistance = float.MaxValue;

        // V2.1: 100% 遍历“所有”已注册的单位
        foreach (UnitPresenter unit in allUnits)
        {
            if (unit == null || unit == self || unit.team == self.team)
                continue;

            // V2.1: 100% 必须是“GDD V1.8 倒地”的目标
            if (unit.currentState != UnitPresenter.UnitState.Downed)
                continue;

            float distance = Vector3.Distance(self.transform.position, unit.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestDownedTarget = unit;
            }
        }
        return closestDownedTarget; // 100% 返回 (或 100% 'null')
    }
    // 【【【 GDD V14.2 核心 (100% 恢复 GDD V2.1 AI 逻辑) 】】】
}