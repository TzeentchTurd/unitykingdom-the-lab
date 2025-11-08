using UnityEngine;
using UnityEngine.EventSystems; // 【【 GDD V8.2 核心: 100% 需要 Event Systems! 】】

// 【【【 GDD V12.5 核心: 100% 修复“V8.0 vs V9.0”架构冲突 】】】
// 
// 
// V12.5: 100% 废弃了 GDD V8.0 的 "levelToLoad" 逻辑
// 
// 
// V12.5: 100% 统一到 GDD V9.0/V16.0 的“线性流程”, 100% 只调用 0 参数的 'TransitionToLevel()'
// 
// 
public class ExitTileLink : MonoBehaviour, IPointerClickHandler // <--- V8.2 核心
{
    // 【 GDD V12.5 核心: V8.0 "levelToLoad" 100% 已废弃 】
    // (V12.5: 'GameFlowManager' V9.0 100% 负责“线性列表”)
    [HideInInspector]
    public BoardData levelToLoad; // (V12.5: 100% 保留此字段以避免“其他”编译错误, 但 100% 不再使用它)


    // 【【【 GDD V8.2 核心: “点击逻辑” (已升級 V12.5) 】】】
    public void OnPointerClick(PointerEventData eventData)
    {
        // (V16.0: 100% 确保 GDD V4.1 阶段正确)
        // (V12.5 修正: 100% 必须是 'Victory' 状态, 'Preparation' 100% 是“旧”逻辑)
        if (GameFlowManager.currentState == GameFlowManager.GameState.Victory)
        {
            if (GameFlowManager.Instance != null)
            {
                Debug.LogWarning($"[GDD V12.5] 出口 (EventSystem) 被点击! " +
                                 $"100% 触发 GDD V9.0 'TransitionToLevel()' ...");

                // 【 V12.5 核心 (GDD V9.0 统一) 】
                // 
                // 
                // V12.5: 100% 只调用“0 参数”版本
                GameFlowManager.Instance.TransitionToLevel();
                // 
                // 
                // (V12.5: V8.0 错误代码 100% 已移除): GameFlowManager.Instance.TransitionToLevel(levelToLoad);
            }
            else
            {
                Debug.LogError("[GDD V8.2] 出口 错误: 缺少 'GameFlowManager' 实例!");
            }
        }
    }
}