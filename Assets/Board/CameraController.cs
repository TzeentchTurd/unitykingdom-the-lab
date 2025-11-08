using UnityEngine;
using UnityEngine.InputSystem; // 1. 导入新的输入系统命名空间

// V-Final (GDD V16.0): 2.5D 摄像机控制器
// 职责:
// 1. 允许玩家在 XZ 平面上“平移” (Pan)
// 2. 允许玩家“缩放” (Zoom)
// 3. 100% 锁定摄像机角度 (Rotation)
// 4. 使用新的 Input System (InputSystem_Actions.inputactions)
public class CameraController : MonoBehaviour
{
    [Header("GDD V16.0 摄像机控制")]
    [Tooltip("平移速度 (使用 WASD)")]
    public float panSpeed = 10f;

    [Tooltip("缩放速度 (每次滚轮)")]
    public float zoomStep = 2f;

    [Header("GDD V16.0 边界限制")]
    [Tooltip("平移的 X 轴边界 (Min/Max)")]
    public Vector2 panLimitsX = new Vector2(-10f, 10f);

    [Tooltip("平移的 Z 轴边界 (Min/Max)")]
    public Vector2 panLimitsZ = new Vector2(-10f, 10f);

    [Tooltip("缩放的 Y 轴高度边界 (Min/Max 高度)")]
    public Vector2 zoomLimitsY = new Vector2(5f, 20f);


    [Header("GDD V16.0 输入系统引用")]
    [Tooltip("引用 'InputSystem_Actions' 中的 'Pan' Action")]
    public InputActionReference panAction; // 【【 引用 Action 1 】】

    [Tooltip("引用 'InputSystem_Actions' 中的 'Zoom' Action")]
    public InputActionReference zoomAction; // 【【 引用 Action 2 】】

    // 内部变量
    private Transform camTransform;
    private Vector2 panInput; // 存储 WASD 输入

    private void Awake()
    {
        camTransform = this.transform;

        // 【【 关键 (V16.0) 】】
        // 确保引用的 Action 100% 被启用了
        panAction.action.Enable();
        zoomAction.action.Enable();
    }

    private void OnEnable()
    {
        // 注册回调函数
        // 1. 平移 (Pan)
        panAction.action.performed += OnPan;   // 当按键按下时
        panAction.action.canceled += OnPanCancelled; // 当按键松开时

        // 2. 缩放 (Zoom)
        zoomAction.action.performed += OnZoom; // 当滚轮滚动时
    }

    private void OnDisable()
    {
        // 养成好习惯: 禁用时取消注册
        panAction.action.performed -= OnPan;
        panAction.action.canceled -= OnPanCancelled;
        zoomAction.action.performed -= OnZoom;
    }

    // GDD V16.0 核心: Update 循环只处理“持续”的平移动作
    private void Update()
    {
        // 如果没有平移输入, 则跳过
        if (panInput == Vector2.zero)
        {
            return;
        }

        // --- GDD V16.0 核心平移逻辑 ---

        // 1. 获取摄像机的“前”和“右”方向
        // (这是为了让 WASD 移动 100% 匹配摄像机角度, 而不是世界坐标)
        Vector3 forward = camTransform.forward;
        Vector3 right = camTransform.right;

        // 2. (关键!) 我们只在 XZ 平面上移动, 100% 忽略 Y 轴
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // 3. 计算最终的移动方向
        // (panInput.y 对应 W/S, panInput.x 对应 A/D)
        Vector3 moveDirection = (forward * panInput.y + right * panInput.x) * panSpeed * Time.deltaTime;

        // 4. 应用移动 (并立即应用边界限制)
        ApplyMovementWithClamping(moveDirection);
    }


    // 【【 回调函数 1: 平移 (Pan) 】】
    private void OnPan(InputAction.CallbackContext context)
    {
        // 从 Action 读取 Vector2 值 (来自 WASD)
        panInput = context.ReadValue<Vector2>();
    }

    private void OnPanCancelled(InputAction.CallbackContext context)
    {
        panInput = Vector2.zero;
    }

    // 【【 回调函数 2: 缩放 (Zoom) 】】
    private void OnZoom(InputAction.CallbackContext context)
    {
        // 1. 从 Action 读取 Vector2 值 (来自 Mouse Scroll)
        float scrollValue = context.ReadValue<Vector2>().y;
        if (scrollValue == 0) { return; }

        // 2. 将滚轮值转换为 -1 (缩小) 或 +1 (放大)
        scrollValue = Mathf.Sign(scrollValue);

        // 3. (关键!) 缩放 100% 沿着摄像机自己的“前向”轴 (transform.forward)
        // (scrollValue 是 -1, 所以我们用 减法 来“放大”)
        Vector3 zoomDirection = camTransform.forward * zoomStep * scrollValue * -1;

        // 4. 应用移动 (并立即应用边界限制)
        ApplyMovementWithClamping(zoomDirection);
    }


    // 辅助函数: 应用移动并施加边界限制
    private void ApplyMovementWithClamping(Vector3 movement)
    {
        // 1. 计算“新”位置
        Vector3 newPos = camTransform.position + movement;

        // 2. (关键!) 在应用新位置之前, 100% 强制施加边界
        newPos.x = Mathf.Clamp(newPos.x, panLimitsX.x, panLimitsX.y);
        newPos.z = Mathf.Clamp(newPos.z, panLimitsZ.x, panLimitsZ.y);
        newPos.y = Mathf.Clamp(newPos.y, zoomLimitsY.x, zoomLimitsY.y); // Y 轴用于缩放

        // 3. 设置最终位置
        camTransform.position = newPos;
    }
}