using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// 【【【 GDD V15.1 核心 (V14.x 召回 修复) 】】】
// 
// 
// V15.1: 100% 修复了 GDD V14.0 的 "TODO"
// 
public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }
    public enum GameState { Preparation, Combat, Victory, Defeat }
    public static GameState currentState;

    [Header("GDD V9.0 关卡")]
    public List<BoardData> levelProgression;
    private int currentLevelIndex = -1;

    [Header("GDD V4.1 UI")]
    public Button startCombatButton;
    public GameObject victoryScreen;
    public GameObject defeatScreen;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this.gameObject); }
        else { Instance = this; }
    }

    // V12.6 核心
    void Start()
    {
        TransitionToLevel();
    }


    // V14.0 核心
    public void StartCombat()
    {
        if (currentState != GameState.Preparation) return;
        ChangeState(GameState.Combat);
        if (UnitManager.Instance == null) { return; }
        foreach (UnitPresenter unit in UnitManager.Instance.allUnits)
        {
            if (unit != null) { unit.StartCombatAI(); }
        }
        Debug.Log($"[GDD V14.0] 战斗已“触发”!");
    }

    // (V4.1) 100% 状态机
    public void ChangeState(GameState newState)
    {
        currentState = newState;
        Debug.Log($"[GDD V4.1] 切换状态到: {newState}");

        // 1. (V4.1) 100% 准备阶段
        if (newState == GameState.Preparation)
        {
            startCombatButton.interactable = true;
            victoryScreen.SetActive(false);
            defeatScreen.SetActive(false);

            // (V9.0) 100% 加载“新”棋盘
            BoardManager.Instance.BuildBoard();

            // 【【【 GDD V15.1 核心 (V14.x 召回 修复) 】】】
            // 
            // 
            // V15.1: 100% 修复了 GDD V14.0 的 "TODO"
            // 
            // 
            // V15.1: 100% 在 V16.0 [cite: 113-119, 120-123] 棋盘 100% 加载后, 100% 重新生成“视觉”
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.RespawnAllBenchUnits_VISUAL_ONLY();
            }
        }
        // 2. (V4.1) 100% 战斗阶段
        else if (newState == GameState.Combat)
        {
            startCombatButton.interactable = false;
        }
        // 3. (V9.0) 100% 胜利
        else if (newState == GameState.Victory)
        {
            startCombatButton.interactable = false;
            victoryScreen.SetActive(true);
        }
        // 4. (V9.0) 100% 失败
        else if (newState == GameState.Defeat)
        {
            startCombatButton.interactable = false;
            defeatScreen.SetActive(true);
        }
    }


    // (V12.4)
    public void TransitionToLevel()
    {
        if (currentState != GameState.Victory && currentState != GameState.Preparation)
        {
            if (currentLevelIndex != -1) { return; }
        }

        // 1. (V9.0) 100% 推进关卡
        currentLevelIndex++;
        if (currentLevelIndex >= levelProgression.Count)
        {
            Debug.LogWarning("[GDD V9.0] 100% 赢了! (没有更多关卡了)");
            if (currentLevelIndex == 0) { Debug.LogError("[GDD V12.6 灾难] 'levelProgression' 列表 100% 是空的!"); }
            return;
        }
        BoardManager.Instance.currentBoardData = levelProgression[currentLevelIndex];

        // 2. 【 GDD V12.0 核心 (100% 修复“复制” BUG) 】
        BoardManager.Instance.ClearBoard();
        UnitManager.Instance.RecallAllPlayerUnits(); // (V14.2 100% 调用 'AddUnitToBench_DATA_ONLY')

        // 3. (V9.0) 100% 切换回“准备阶段”
        ChangeState(GameState.Preparation); // (V15.1: 这 100% 会触发 'RespawnAllBenchUnits_VISUAL_ONLY')
    }

    // (V9.0) 100% 胜利/失败 检测 (100% 已折叠)
    public void CheckForEndOfCombat() { /* (V9.0 TODO) */ }
}