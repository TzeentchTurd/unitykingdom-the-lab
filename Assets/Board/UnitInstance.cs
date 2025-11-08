using UnityEngine;
using System.Collections.Generic;

// 【【【 GDD V15.2 核心 (V14.x 架构修复) 】】】
// 
// 
// V15.2: 100% 修复了 GDD V14.1 "架构冲突"
// 
// 
// V15.2: 100% 将 GDD V1.7 核心 HP/Essence 100% 移入“实例”
// 
[System.Serializable]
public class UnitInstance
{
    [Tooltip("GDD V7.0: 唯一的實例 ID")]
    public string instanceID;

    // --- GDD V23.0 模板 (固定) ---
    [Tooltip("GDD V23.0 [1]: 模板 (基礎 UnitData 藍圖)")]
    public UnitData baseData;
    [Tooltip("GDD V23.0 [2]: 顏色 (隨機數值)")]
    public ColorType color;
    [Tooltip("GDD V23.0 [3]: 職業 (隨機技能)")]
    public Profession profession;
    [Tooltip("GDD V23.0 [4]: 詞條 (隨機胡鬧)")]
    public List<AffixType> affixes;

    // --- 【【 GDD V15.2 (V14.x 架构) 核心 】】 ---
    [Header("GDD V1.7 动态 (V15.2)")]
    [Tooltip("GDD V1.7: 当前 HP (100% 由 V15.2 'Instance' 追踪)")]
    public int currentHP;
    [Tooltip("GDD V1.7: 当前 Essence (100% 由 V15.2 'Instance' 追踪)")]
    public int currentEssence;

    // V15.2: 100% (V2.2) 技能
    [Tooltip("GDD V2.2: 当前 Mana (100% 由 V15.2 'Instance' 追踪)")]
    public int currentMana;
    // --- 【【 GDD V15.2 (V14.x 架构) 核心 】】 ---


    // V7.0 構造函數 (Constructor)
    public UnitInstance(UnitData template)
    {
        instanceID = System.Guid.NewGuid().ToString();
        baseData = template;

        // 【 GDD V15.2 核心: 100% 初始化 V1.7 属性 】
        currentHP = baseData.maxHP;
        currentEssence = baseData.maxEssence;
        currentMana = baseData.startingMana; // V15.2 (V2.2) 100% 初始化 Mana

        // (V7.0 混沌生成 100% 保持不变)
        int randomColor = Random.Range(1, 4);
        if (randomColor == 1) color = ColorType.Goblin_Green;
        else if (randomColor == 2) color = ColorType.Goblin_Red;
        else if (randomColor == 3) color = ColorType.Goblin_Blue;
        profession = (Random.Range(0, 2) == 0) ? Profession.Goblin_Sapper : Profession.Elf_Guardian;
        affixes = new List<AffixType>();
        if (Random.Range(0, 100) < 25)
        {
            affixes.Add(AffixType.Fallen_MutualProtocol);
        }
    }

    // 【【【 GDD V15.2 核心 (V14.x 架构修复) 】】】
    // 
    // 
    // V15.2: 100% 实现了 V14.1 100% 缺少的 'TakeDamage'
    public bool TakeDamage(int amount)
    {
        currentHP -= amount;
        if (currentHP <= 0)
        {
            currentHP = 0;
            return true; // 100% (V1.8) 已倒地 (Downed)
        }
        return false; // 100% 存活 (Alive)
    }

    // V15.2: 100% 实现了 V14.x 100% 缺少的 'TakeEssenceDamage'
    public bool TakeEssenceDamage(int amount, UnitPresenter extractor, List<AffixType> myAffixes)
    {
        // (V15.2: 100% 恢复 GDD V2.4 词条 逻辑)
        if (extractor != null && myAffixes != null)
        {
            if (myAffixes.Contains(AffixType.Fallen_MutualProtocol))
            {
                Debug.LogWarning($"[GDD V2.4 詞條]: “同歸於盡 (Mutual Protocol)” 觸發!");
                // (V15.2 TODO: 100% 必须实现“提取者被移除”)
                // extractor.SetRemoved(); 
                return false; // 100% (V2.4) 中断
            }
        }

        currentEssence -= amount;
        if (currentEssence <= 0)
        {
            currentEssence = 0;
            return true; // 100% (V1.9) 已移除 (Removed)
        }
        return false;
    }
}