using UnityEngine;
using System.Collections.Generic;

// V1.7 GDD: 這是“單位藍圖” (ScriptableObject)
// (已升級 GDD V7.2: 100% 依賴 'GDD_FrameworkEnums.cs')
[CreateAssetMenu(fileName = "NewUnitData", menuName = "Unit/New Unit Data")]
public class UnitData : ScriptableObject
{
    [Header("GDD V1.7 核心屬性")]
    public string unitName = "New Unit";

    [Header("GDD V2.3 职业 (V-Final 30.0)")]
    [Tooltip("GDD V2.3: 决定了单位在 GDD V2.2 释放“自动技能”时的效果")]
    public Profession profession; // (V7.2 修正: 來自 GDD_FrameworkEnums.cs)

    [Header("GDD V2.4 词条 (V-Final 30.0)")]

    [Tooltip("GDD V2.4: 附加到此單位的 GDD V5.0 '胡鬧' 詞條列表 [cite: 167-171]")]
    public List<AffixType> affixes; // (V7.2 修正: 來自 GDD_FrameworkEnums.cs)

    [Header("GDD V1.7 核心屬性")]
    [Tooltip("V1.7 核心屬性: HP (生命) ")]
    public int maxHP = 100;
    [Tooltip("V1.7 核心屬性: Essence (精條) ")]
    public int maxEssence = 100;
    [Tooltip("V1.7 戰鬥: 用於將 HP 打到 0 ")]
    public int attackPower = 10;
    [Tooltip("V1.7 戰鬥: 用於 '精條對抗' ")]
    public int extractionPower = 10;

    [Header("GDD V2.2 技能 (Mana) 屬性")]
    [Tooltip("V2.2 技能: '藍條' 上限")]
    public int maxMana = 100;
    [Tooltip("V2.2 技能: 每次 'GDD V1.8 攻擊' 命中時獲得的 '藍' (Mana)")]
    public int manaPerAttack = 25;
    [Tooltip("V2.2 技能: 戰鬥開始時的初始 '藍' (Mana)")]
    public int startingMana = 0;

    [Header("GDD V2.1 空間屬性")]
    [Tooltip("V2.1 AI: 單位每秒移動的 '米' (Units/Sec)")]
    public float moveSpeed = 2f;
    [Tooltip("V2.1 AI: 執行 'GDD V1.8 攻擊' 的最大範圍")]
    public float attackRange = 1.5f;
    [Tooltip("V2.1 AI: 執行 'GDD V1.9 提取' 的最大範圍")]
    public float extractionRange = 2f;

    [Header("GDD V-Final 16.0 視覺")]
    [Tooltip("V16.0 視覺 Prefab (先用 3D 膠囊體代替)")]
    public GameObject unitPresenterPrefab;
}