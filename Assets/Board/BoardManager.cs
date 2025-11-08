using UnityEngine;
using System.Collections.Generic;

// V16.0 GDD: 這就是 BoardManager (工頭)
// (已升級 GDD V10.1: 100% 只管理“动态”  的“战场” 和“敌人”)
public class BoardManager : MonoBehaviour
{
    // (V3.1 Singleton 100% 保持不变)
    public static BoardManager Instance { get; private set; }

    [Header("GDD V16.0 框架 (动态)")]
    [Tooltip("要加載的 '棋盤藍圖' (ScriptableObject)")]
    public BoardData currentBoardData;
    [Tooltip("存放所有生成 '格子' 的父物件")]
    public Transform boardContainer; // V16.0 GDD: 存放格子的容器
    [Header("GDD V1.7 框架 (动态)")]
    [Tooltip("存放所有生成 '單位' (敌人) 的父物件")]
    public Transform unitsContainer; // V1.7 GDD: 存放單位的容器

    // 【 GDD V10.1 核心: GDD V10.0 錯誤的 'benchContainer' 100% 已移除 】

    [Header("GDD V16.0 Prefabs")]
    [Tooltip("V16.0: TilePresenter (Prefab) - '普通'格子的視覺 Prefab")]
    public GameObject normalTilePrefab;
    [Tooltip("V16.0: TilePresenter (Prefab) - '障礙'格子的視覺 Prefab")]
    public GameObject obstacleTilePrefab;

    // (V3.1 Singleton Awake() 100% 保持不变)
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else { Instance = this; }
    }

    [ContextMenu("Build Board")]
    public void BuildBoard()
    {
        // 1. (V16.0 ) 清理舊棋盤 (V3.2 修正版)
        ClearBoard();
        if (currentBoardData == null)
        {
            Debug.LogError("BoardManager 缺少 BoardData '藍圖'!");
            return;
        }

        // 2. (V16.0 ) 實例化 (Instantiate) 所有“格子” (动态战场)
        foreach (TileDefinition tileData in currentBoardData.tiles)
        {
            GameObject prefabToInstantiate = null;
            switch (tileData.type)
            {
                case TileType.Normal: prefabToInstantiate = normalTilePrefab; break;
                case TileType.Obstacle: prefabToInstantiate = obstacleTilePrefab; break;
            }
            if (prefabToInstantiate != null)
            {
                Vector3 position = new Vector3(tileData.position.x, 0, tileData.position.y);
                Instantiate(prefabToInstantiate, position, Quaternion.identity, boardContainer);
            }
        }

        // 3. (V1.7) 實例化 (Instantiate) 所有“單位” (V16.0 敌人)
        if (unitsContainer == null)
        {
            Debug.LogError("BoardManager 缺少 'Units Container' 的引用!");
            return;
        }
        foreach (UnitSpawnDefinition spawnInfo in currentBoardData.unitSpawns)
        {
            if (spawnInfo.unitData == null || spawnInfo.unitData.unitPresenterPrefab == null) { continue; }
            GameObject unitPrefab = spawnInfo.unitData.unitPresenterPrefab;
            Vector3 spawnPosition = new Vector3(spawnInfo.position.x, 0.5f, spawnInfo.position.y);
            GameObject unitGO = Instantiate(unitPrefab, spawnPosition, Quaternion.identity, unitsContainer);

            // (V7.0 核心: 敌人 100% 使用 'SetupFromData')
            UnitPresenter presenter = unitGO.GetComponent<UnitPresenter>();
            if (presenter != null)
            {
                presenter.SetupFromData(spawnInfo.unitData, spawnInfo.team);
                UnitManager.Instance.RegisterUnit(presenter);
            }
            else
            {
                Debug.LogError($"單位 Prefab {unitPrefab.name} 缺少 'UnitPresenter.cs' 腳本!");
            }
        }

        // 【 GDD V10.1 核心: GDD V10.0 錯誤的“生成 3D 备战席”  邏輯 100% 已移除 】
    }

    [ContextMenu("Clear Board")]
    public void ClearBoard()
    {
        // (V16.0  动态格子)
        if (boardContainer != null) { foreach (Transform child in boardContainer) { Destroy(child.gameObject); } }
        // (V16.0  动态敌人)
        if (unitsContainer != null) { foreach (Transform child in unitsContainer) { Destroy(child.gameObject); } }

        // 【 GDD V10.1 核心: GDD V10.0 錯誤的 'benchContainer' 清理邏輯 100% 已移除 】

        // (V1.7 逻辑)
        if (UnitManager.Instance != null)
        {
            // (V10.1: 100% 只清理“敌人”)
            // (V10.1 TODO: 'ClearAllUnits' 100% 需要重构)
            UnitManager.Instance.ClearAllUnits();
        }
    }

    // 【 GDD V10.1 核心: GDD V10.0 錯誤的 'DeployUnitToBench' 100% 已移除 】

    // (V7.0 部署到“战场” (DeployableTile) 的逻辑 100% 保持不变)
    public void DeployUnit(UnitInstance instance, Vector3 spawnPosition)
    {
        if (instance == null || instance.baseData == null || instance.baseData.unitPresenterPrefab == null)
        {
            Debug.LogWarning($"[GDD V7.0] 跳過部署: (缺少 UnitInstance 或 BaseData)");
            return;
        }

        spawnPosition.y = 0.5f;

        // 1. (V10.1 修正): 
        // 
        // 
        // (V10.1 TODO: 玩家单位 100% 不应该生成在 'unitsContainer' (敌人容器) 中!)
        // 
        // 
        // (V10.1: 我们 100% 需要在 V10.1 'BenchManager.DeployUnit' 中处理这个问题)

        // V7.0 部署:
        GameObject unitGO = Instantiate(instance.baseData.unitPresenterPrefab, spawnPosition, Quaternion.identity, unitsContainer);
        UnitPresenter presenter = unitGO.GetComponent<UnitPresenter>();
        if (presenter != null)
        {
            presenter.SetupFromInstance(instance);
            UnitManager.Instance.RegisterUnit(presenter);
        }
    }
}