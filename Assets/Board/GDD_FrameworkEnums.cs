using System.Collections.Generic;
using UnityEngine;

// 【【【 GDD V16.0 核心 (V15.2 修复) 】】】
// 
// 
// V16.0: 100% "还原" GDD V14.1 100% 必需的 'UnitState'
// 

// --- GDD V7.0 (V23.0) 混沌生成  ---
[System.Serializable]
public enum AffixType
{
    None,
    [Tooltip("GDD V29.0 V-Kill: 被提取時, 提取者 立即 被移除")]
    Fallen_MutualProtocol // “同歸於盡”
}

[System.Serializable]
public enum Profession
{
    None,
    Goblin_Sapper,
    Goblin_Brawler,
    Elf_Guardian,
    Elf_Purifier
}

[System.Serializable]
public enum ColorType
{
    None,
    Goblin_Green,
    Goblin_Red,
    Goblin_Blue,
    Elf_White,
    Elf_Gold,
    Elf_Black
}

// --- GDD V1.8 / V4.1 战斗状态 ---

// (V10.2 100% 错误的 GDD V1.8 'UnitState' 100% 已被移除)
//public enum UnitState
//{
//    Alive,
//    Downed,
//    Extracting,
//    Removed
//}

// 【【 GDD V16.0 核心: 100% "还原" V14.1 'UnitState' 】】
// 
// 
// (这 100% 修复了 GDD V14.1 100% 编译失败的 BUG)
public enum UnitState
{
    Idle,
    Moving,
    Attacking,
    Extracting,
    Downed,
    Removed,
    UsingSkill
}


[System.Serializable]
public enum Team
{
    Player,
    Enemy
}

// --- GDD V1.7 / V16.0 棋盘定义 (V10.2) ---
[System.Serializable]
public enum TileType
{
    Normal,
    Obstacle
}

[System.Serializable]
public class TileDefinition
{
    public Vector2 position;
    public TileType type;
}

[System.Serializable]
public class UnitSpawnDefinition
{
    public UnitData unitData;
    public Vector2 position;
    public Team team;
}


// --- GDD V9.0 关卡过渡 (V10.2) ---
[System.Serializable]
public class ExitDefinition
{
    public Vector2 position;
    public BoardData targetLevel;
}