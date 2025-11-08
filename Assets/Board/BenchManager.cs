using UnityEngine;
using System.Collections.Generic;

// 【【【 GDD V15.2 核心 (V12.0 逻辑 100% 还原) 】】】
// 
// 
// V15.2: 100% 恢复 GDD V10.1 的 'RegisterUnit'
// 
// 
// (V12.0 100% 错误地删除了它)
// 
public class BenchManager : MonoBehaviour
{
    public static BenchManager Instance { get; private set; }

    [Header("GDD V10.1 引用")]
    public Transform playerUnitsContainer;
    public List<Transform> benchSlots;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else { Instance = this; }
    }

    // V10.1: GDD V7.0 商店 (PlayerInventory) 100% 调用此函数
    public void SpawnUnitToBench(UnitInstance instance)
    {
        Transform freeSlot = FindNextFreeBenchSlot();
        if (freeSlot == null)
        {
            Debug.LogWarning("[GDD V10.1] 备战席  100% 已满!");
            PlayerInventory.Instance.playerEssence += 3;
            PlayerInventory.Instance.RemoveUnitFromBench_DATA_ONLY(instance);
            return;
        }
        DeployUnit(instance, freeSlot.position);
    }

    // V10.5 寻找空位 100% 保持不变
    private Transform FindNextFreeBenchSlot()
    {
        foreach (Transform slot in benchSlots)
        {
            Collider[] hitColliders = Physics.OverlapSphere(slot.position, 0.3f);
            bool isOccupied = false;
            foreach (var hit in hitColliders)
            {
                if (hit.CompareTag("PlayerUnit"))
                {
                    isOccupied = true;
                    break;
                }
            }
            if (!isOccupied) { return slot; }
        }
        return null;
    }

    // 【【【 GDD V15.2 核心 (V12.0 逻辑 100% 还原) 】】】
    public GameObject DeployUnit(UnitInstance instance, Vector3 spawnPosition)
    {
        if (instance == null || instance.baseData == null) return null;
        spawnPosition.y = 0.5f;

        GameObject unitGO = Instantiate(instance.baseData.unitPresenterPrefab,
                                        spawnPosition,
                                        Quaternion.identity,
                                        playerUnitsContainer);
        unitGO.tag = "PlayerUnit";

        UnitPresenter presenter = unitGO.GetComponent<UnitPresenter>();
        if (presenter != null)
        {
            // 1. (V7.0) 100% Setup 实例
            presenter.SetupFromInstance(instance);

            // 2. 【 GDD V15.2 核心 (100% 恢复 V10.1) 】
            // 
            // 
            // V15.2: 100% 必须“注册” (Register) (V12.0 100% 错误地删除了它)
            // 
            // 
            // (V15.2: GDD V12.0 的 'isRegistered' 100% 修复了“备战席攻击” BUG)
            UnitManager.Instance.RegisterUnit(presenter);
        }
        return unitGO;
    }
}