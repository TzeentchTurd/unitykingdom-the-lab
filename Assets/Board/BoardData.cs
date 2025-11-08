using UnityEngine;
using System.Collections.Generic;

// 【【 GDD V10.2 核心: “清理” 】】
// 
// 
// (GDD V10.1 错误的 'ExitDefinition', 'TileType', 'TileDefinition', 
// 
// 
// (和 'UnitSpawnDefinition' 的“重复定义” 已 100% 被移除)
// 
// 
// (它们 100% 位于 GDD_FrameworkEnums.cs)

// V16.0 GDD: 這就是 BoardData (ScriptableObject)
// (已升級 GDD V10.2: 100% 依赖 'GDD_FrameworkEnums.cs')
[CreateAssetMenu(fileName = "NewBoardData", menuName = "Board/New Board Data")]
public class BoardData : ScriptableObject
{
    [Header("智能生成設置 (V16.0 高效)")]
    public int width = 6;
    public int height = 6;
    public int obstacleCount = 3;

    [Header("GDD V16.0 核心數據 (自動生成)")]
    [Tooltip("關卡中的 '格子/地形' 列表")]
    public List<TileDefinition> tiles; // (V10.2: 來自 GDD_FrameworkEnums.cs)

    [Header("GDD V1.7 單位部署 (V16.0 敌人)")]
    [Tooltip("關卡中的 '單位' 列表 (100% 用於敵人)")]
    public List<UnitSpawnDefinition> unitSpawns; // (V10.2: 來自 GDD_FrameworkEnums.cs)

    [Header("GDD V9.0 線性棋盤流 (V15.0) [cite: 113-119, 120-123]")]
    [Tooltip("GDD V9.0: 此關卡“戰鬥勝利” 後 100% 生成的“出口” 列表")]
    public List<ExitDefinition> exits; // (V10.2: 來自 GDD_FrameworkEnums.cs)


    // ( “Generate Layout” 函數 100% 保持不變 )
    [ContextMenu("Generate Layout")]
    public void GenerateLayout()
    {
        if (tiles == null) { tiles = new List<TileDefinition>(); }
        tiles.Clear();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles.Add(new TileDefinition { position = new Vector2(x, y), type = TileType.Normal });
            }
        }
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < tiles.Count; i++) { availableIndices.Add(i); }
        for (int i = 0; i < obstacleCount; i++)
        {
            if (availableIndices.Count == 0) break;
            int randomIndex = Random.Range(0, availableIndices.Count);
            int tileIndexToSet = availableIndices[randomIndex];
            if (tileIndexToSet < tiles.Count)
            {
                tiles[tileIndexToSet].type = TileType.Obstacle;
            }
            availableIndices.RemoveAt(randomIndex);
        }
        Debug.Log($"成功生成棋盤: {width}x{height}, 包含 {obstacleCount} 個障礙物。");
    }
}