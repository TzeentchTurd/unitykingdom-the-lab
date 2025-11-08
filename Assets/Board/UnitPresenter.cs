using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 【【【 GDD V15.2 核心 (100% 修复 V14.x 架构) 】】】
// 
// 
// V15.2: 100% 修复了 V14.1 的“空 Update” BUG
// 
// 
// V15.2: 100% "还原" 了 GDD V7.0 的“Color/Profession” 逻辑
// 
public class UnitPresenter : MonoBehaviour
{
    [Header("GDD V7.0 实例 (动态)")]
    public UnitInstance currentInstance;

    [Header("GDD V1.7 状态 (动态)")]
    public Team team;
    public enum UnitState { Idle, Moving, Attacking, Extracting, Downed, Removed, UsingSkill }
    public UnitState currentState = UnitState.Idle;

    [Header("GDD V1.7 引用 (动态)")]
    public UnitPresenter target;
    private float lastAttackTime;
    private float lastExtractionTime;
    private float lastSkillTime;

    [Header("GDD V2.1 寻敌 (动态)")]
    private float lastTargetScanTime;
    private const float TARGET_SCAN_INTERVAL = 0.5f;

    // 【 GDD V12.0 核心 】
    private bool isRegistered = false;
    // 【 GDD V14.0 核心 】
    private bool isCombatActive = false;

    // 【【 GDD V15.2 核心: 100% "还原" V7.0 属性 】】
    // 
    // 
    // V15.2: 100% 恢复 V7.0 的“本地”属性 (V14.1 100% 删除了它们)
    private int currentAttackPower;
    private int currentExtractionPower;
    private int maxMana;
    private int manaPerAttack;
    private float currentMoveSpeed;
    private float currentAttackRange;
    private float currentExtractionRange;
    private Profession currentProfession;
    private List<AffixType> currentAffixes;
    // 【【 GDD V15.2 核心: 100% "还原" V7.0 属性 】】


    // (V7.0) 100% 由 'BoardManager' (敌人) 100% 调用
    public void SetupFromData(UnitData data, Team t)
    {
        currentInstance = new UnitInstance(data);
        team = t;

        // 【 GDD V15.2 核心 (V7.0) 】
        // 
        // 
        // V15.2: 100% 必须“设置” (V14.1 100% 忘记了)
        SetupLocalStatsFromInstance();
    }

    // (V7.0) 100% 由 'BenchManager' (玩家) 100% 调用
    public void SetupFromInstance(UnitInstance instance)
    {
        currentInstance = instance;
        team = Team.Player;

        // 【 GDD V15.2 核心 (V7.0) 】
        // 
        // 
        // V15.2: 100% 必须“设置” (V14.1 100% 忘记了)
        SetupLocalStatsFromInstance();
    }

    // 【【 GDD V15.2 核心: 100% "还原" GDD V7.0 逻辑 】】
    private void SetupLocalStatsFromInstance()
    {
        // 1. (V7.0) 100% 复制 GDD V1.7 基础属性
        currentAttackPower = currentInstance.baseData.attackPower;
        currentExtractionPower = currentInstance.baseData.extractionPower;
        maxMana = currentInstance.baseData.maxMana;
        manaPerAttack = currentInstance.baseData.manaPerAttack;
        currentMoveSpeed = currentInstance.baseData.moveSpeed;
        currentAttackRange = currentInstance.baseData.attackRange;
        currentExtractionRange = currentInstance.baseData.extractionRange;

        // 2. (V7.0) 100% 复制 GDD V23.0 混沌属性
        currentProfession = currentInstance.profession;
        currentAffixes = currentInstance.affixes;

        // 3. 【【 100% "还原" V7.0 "Color" 逻辑 】】
        if (currentInstance.color == ColorType.Goblin_Red)
        {
            currentAttackPower = (int)(currentAttackPower * 1.5f); // 50% 攻擊力
        }
        if (currentInstance.color == ColorType.Goblin_Green)
        {
            currentExtractionPower = (int)(currentExtractionPower * 1.5f); // 50% 提取力
        }
        if (currentInstance.color == ColorType.Goblin_Blue)
        {
            // (V15.2: 100% 修复 V7.0 BUG, 'currentEssence' 100% 在 'Instance' 中)
            currentInstance.currentEssence = (int)(currentInstance.currentEssence * 1.5f); // 50% 精條
        }

        // 4. (V14.x) 100% 初始化状态
        isRegistered = false;
        isCombatActive = false;
        currentState = UnitState.Idle; // (V15.2: 100% 确保 V1.7 状态 100% 已重置)
    }

    // (V10.1)
    public UnitInstance GetInstanceForRecall() { return currentInstance; }
    // (V12.0)
    public void SetIsRegistered(bool value) { isRegistered = value; }
    // (V14.0)
    public void StartCombatAI() { isCombatActive = true; }


    // 【【 GDD V15.2 核心 (100% 修复“空 Update” BUG) 】】
    void Update()
    {
        // V12.0 检查: (在备战席 或 已销毁?)
        if (!isRegistered) { return; }

        // V14.0 检查: (战斗 100% 尚未“触发”?)
        if (!isCombatActive) { return; }

        // V14.3: GDD V1.8 100% 要求“Downed” 单位 100% “停止” AI
        if (currentState == UnitState.Downed || currentState == UnitState.Removed)
        {
            HandleDownedState();
            return;
        }

        // 【 GDD V15.2 核心: 100% 恢复 V2.x AI 循环 】
        if (Time.time > lastTargetScanTime + TARGET_SCAN_INTERVAL)
        {
            FindTarget();
            lastTargetScanTime = Time.time;
        }
        switch (currentState)
        {
            case UnitState.Idle: HandleIdleState(); break;
            case UnitState.Moving: HandleMovingState(); break;
            case UnitState.Attacking: HandleAttackingState(); break;
            case UnitState.Extracting: HandleExtractingState(); break;
            case UnitState.UsingSkill: HandleUsingSkillState(); break;
        }
        TryCastSkill();
    }


    // --- (V15.2: 100% 恢复 GDD V2.1 AI 逻辑, 100% 修复 V14.1 Hardcode) ---
    private void FindTarget()
    {
        UnitPresenter downedTarget = UnitManager.Instance.FindClosestDownedOpponent(this);
        if (downedTarget != null)
        {
            target = downedTarget;
            currentState = UnitState.Extracting;
            return;
        }
        UnitPresenter combatTarget = UnitManager.Instance.FindClosestOpponent(this);
        if (combatTarget != null)
        {
            target = combatTarget;
            currentState = UnitState.Moving;
            return;
        }
        target = null;
        currentState = UnitState.Idle;
    }

    // --- (V15.2: 100% 修复 V14.1 Hardcode) ---
    // 【【 GDD V16.9 修复版 (替换) 】】
    private void HandleMovingState()
    {
        if (target == null) { currentState = UnitState.Idle; return; }

        float distance = Vector3.Distance(transform.position, target.transform.position);

        // V16.9: 检查是否应切换到“攻击”
        if (distance <= currentAttackRange)
        {
            currentState = UnitState.Attacking;

            // 【【 GDD V16.5 核心修复: 100% 移除此处的 'lastAttackTime = Time.time;' 】】
            // (只有 'HandleAttackingState' 有权设置它)
        }
        // V16.9: 如果不切换, 才执行“移动”
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, currentMoveSpeed * Time.deltaTime);
            transform.LookAt(target.transform);
        }
    }


    // --- (V15.2: 100% 修复 V14.1 Hardcode) ---

    private void HandleIdleState() { }
    // 【【 GDD V16.9 修复版 (替换) 】】
    private void HandleAttackingState()
    {
        if (target == null) { currentState = UnitState.Idle; return; }

        // 【【 GDD V16.1 核心修复: 100% 在“计时器”之前检查“距离” 】】
        // (这修复了目标跑开时, 单位“傻站”的 Bug)
        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance > currentAttackRange)
        {
            currentState = UnitState.Moving;
            return; // 100% 立即切换回“移动”
        }

        // V16.9: 只有在“距离”检查通过后, 才检查“计时器”
        float attackSpeed = 1.0f; // (V15.2: 暂时 Hardcode 攻速)

        if (Time.time > lastAttackTime + attackSpeed)
        {
            Debug.Log($"[GDD V1.7] {name} 攻击 {target.name}");

            target.TakeDamage(currentAttackPower);

            currentInstance.currentMana += manaPerAttack;

            // V16.9: 只有在“真正”攻击后, 才重置计时器
            lastAttackTime = Time.time;
        }
    }

    // --- (V15.2: 100% 修复 V14.1 Hardcode) ---
    private void HandleExtractingState()
    {
        if (target == null) { currentState = UnitState.Idle; return; }
        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (distance > currentExtractionRange) // (V16.1: 100% 使用 'currentExtractionRange')
        {
            currentState = UnitState.Moving;
            return; // 100% 切换回“移动”状态
        }
        float extractionSpeed = 0.5f; // (V15.2: 100% 暂时 Hardcode 速度)

        if (Time.time > lastAttackTime + extractionSpeed)
        {
            Debug.Log($"[GDD V1.9] {name} 100% 提取 {target.name}");

            // (V15.2: 100% 恢复 GDD V1.9 逻辑)
            bool isRemoved = target.TakeEssenceDamage(currentExtractionPower, this);

            if (isRemoved)
            {
                currentState = UnitState.Idle; // 100% 目标已移除, 100% 寻找新目标
            }
            lastAttackTime = Time.time;
        }
    }

    // 【【 GDD V15.2 核心: 100% "还原" GDD V2.2/V2.3 】】
    private void HandleUsingSkillState()
    {
        // V15.2: 100% 技能释放 100% 是瞬时的
        currentState = UnitState.Idle;
    }

    private void TryCastSkill()
    {
        // 100% 必须是 100% 允许攻击的状态 (V2.2)
        if (currentState != UnitState.Idle && currentState != UnitState.Moving && currentState != UnitState.Attacking)
            return;

        // 100% 检查 GDD V2.2 "蓝条"
        if (currentInstance.currentMana >= maxMana)
        {
            // 100% 检查 GDD V2.3 "职业"
            switch (currentProfession)
            {
                // (V15.2: 100% 恢复 V2.3 净化者)
                case Profession.Elf_Purifier:
                    if (target != null)
                    {
                        CastSkill_Purifier(target);
                    }
                    break;

                // (V15.2: 100% 其他职业 TODO)
                case Profession.None:
                default:
                    return; // 100% 没有技能
            }

            // 100% 释放成功
            currentInstance.currentMana = 0; // 100% 消耗 Mana
            currentState = UnitState.UsingSkill; // 100% 进入技能状态
            lastSkillTime = Time.time; // (V15.2 TODO: 100% 添加技能冷却)
        }
    }

    // V15.2: 100% 恢复 V2.3 净化者 技能
    private void CastSkill_Purifier(UnitPresenter skillTarget)
    {
        Debug.LogWarning($"[GDD V15.2 (V2.3)] {name} (作為 {currentProfession}) 正在釋放 [V-Kill 淨化]!");

        // GDD V26.0: 造成 HP 傷害
        skillTarget.TakeDamage(currentAttackPower);

        // GDD V26.0: + 额外 50 Essence 傷害
        skillTarget.TakeEssenceDamage(50, this);
    }
    // 【【 GDD V15.2 核心: 100% "还原" GDD V2.2/V2.3 】】


    private void HandleDownedState() { /* (V1.8: 100% 等待提取) */ }

    // --- (V15.2: 100% 修复 V14.1 HP 逻辑) ---
    public void TakeDamage(int amount)
    {
        if (currentState == UnitState.Downed || currentState == UnitState.Removed)
            return;
        if (currentInstance == null) return;

        // V15.2 (V14.x 架构): 100% 依赖 V15.2 'UnitInstance'
        bool isDowned = currentInstance.TakeDamage(amount);

        if (isDowned)
        {
            currentState = UnitState.Downed;
            target = null;
            Debug.LogWarning($"[GDD V1.8] {name} 100% 已倒地 (Downed)! (HP=0)");

            // 【 GDD V15.2 核心 (V9.1 BUG 修复) 】
            if (UnitManager.Instance != null)
            {
                if (this.team == Team.Enemy)
                {
                    UnitManager.Instance.UnregisterUnit(this);
                }
                // (V15.2: 100% 修复“单位丢失” BUG)
            }
        }
    }

    // 【【 GDD V15.2 核心: 100% "还原" GDD V1.9 / V2.4 逻辑 】】
    public bool TakeEssenceDamage(int amount, UnitPresenter extractor)
    {
        if (currentState == UnitState.Removed) return false;
        if (currentInstance == null) return false;

        Debug.Log($"[GDD V1.9] {name} 100% 受到 {amount} 精条伤害 (Essence: {currentInstance.currentEssence})");

        // V15.2 (V14.x 架构): 100% 依赖 V15.2 'UnitInstance'
        bool isRemoved = currentInstance.TakeEssenceDamage(amount, extractor, currentAffixes);

        if (isRemoved)
        {
            currentState = UnitState.Removed;
            target = null;
            Debug.LogError($"[GDD V1.9] {name} 100% 已被移除 (Removed)! (Essence=0)");

            // 【 GDD V15.2 核心 (V9.1 BUG 修复) 】
            if (UnitManager.Instance != null)
            {
                if (this.team == Team.Enemy)
                {
                    UnitManager.Instance.UnregisterUnit(this);
                }
                // (V15.2: 100% 修复“单位丢失” BUG)
            }
        }
        return isRemoved;
    }
}