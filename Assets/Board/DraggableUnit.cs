using UnityEngine;
using UnityEngine.EventSystems;

// 【【【 GDD V11.2 核心 (修复 BUG: "图层断开") 】】】
// 
// 
// V11.2: 100% 修复了“拖放”射线 100% 忽略“棋盘图层”的 BUG
// V11.1: 100% 修复了“拖放” 无法检测“已被占用”格子的 BUG
// 
public class DraggableUnit : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    // 【【 GDD V11.2 核心 (100% 修复“断开”的 BUG) 】】
    [Header("GDD V11.2 射线设置")]
    [Tooltip("V11.2: 100% 设置哪些图层 (Layer) 包含“可部署”的格子 (例如 'BoardTiles' 图层)")]
    public LayerMask tileLayerMask;
    // 【【 GDD V11.2 核心 (100% 修复“断开”的 BUG) 】】


    private UnitPresenter unitPresenter;
    private Vector3 dragOffset;
    private bool isDragging = false;
    private Transform placeholder = null;
    private UnitInstance myInstance;
    private bool isFromBench = false;

    // 【【 GDD V11.0 核心 (修复 BUG A: "四处乱飞") 】】
    private Plane dragPlane;
    private Camera mainCamera;


    void Awake()
    {
        unitPresenter = GetComponent<UnitPresenter>();
        mainCamera = Camera.main;

        // 【 GDD V11.2 核心: 100% 检查配置 】
        if (tileLayerMask.value == 0)
        {
            Debug.LogError($"[GDD V11.2 灾难] {name} 上的 'Tile Layer Mask' 100% 没有设置! " +
                             "请 100% 将其设置为您的“棋盘图层” (例如 'BoardTiles')!", this.gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 1. (V4.1) 100% 检查: 只有“准备阶段” 才能拖动
        if (GameFlowManager.currentState != GameFlowManager.GameState.Preparation) { isDragging = false; return; }
        if (unitPresenter == null || unitPresenter.team != Team.Player) { isDragging = false; return; }

        // 2. (V10.1) 100% 获取 GDD V7.0 实例
        myInstance = unitPresenter.GetInstanceForRecall();
        if (myInstance == null) { isDragging = false; return; }

        // 3. (V10.1) 100% 射线检测“脚下”的格子, 100% 判断“来源”
        isFromBench = false;
        RaycastHit hit;
        // (V11.2 修正: 100% 使用“图层蒙版”来检测“脚下”)
        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out hit, 5f, tileLayerMask))
        {
            if (hit.collider.CompareTag("BenchTile")) { isFromBench = true; }
        }

        // 4. (V10.0) 100% 创建“占位符”
        placeholder = new GameObject("Drag Placeholder").transform;
        placeholder.position = transform.position;
        isDragging = true;

        // 5. 【【 GDD V11.0 (V10.2) 核心: 100% 只移除“数据” 】】
        if (isFromBench)
        {
            PlayerInventory.Instance.RemoveUnitFromBench_DATA_ONLY(myInstance);
        }
        else
        {
            UnitManager.Instance.UnregisterUnit(unitPresenter);
        }

        // 6. 【【 GDD V11.0 核心 (修复 BUG A: "四处乱飞") 】】
        dragPlane = new Plane(Vector3.up, placeholder.position + Vector3.up * 0.5f);
    }

    // 【【【 GDD V11.0 核心 (修复 BUG A: "四处乱飞") 】】】
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        Ray ray = mainCamera.ScreenPointToRay(eventData.position);
        float distance;

        if (dragPlane.Raycast(ray, out distance))
        {
            Vector3 worldPosition = ray.GetPoint(distance);
            transform.position = worldPosition;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        Ray ray = mainCamera.ScreenPointToRay(eventData.position);
        RaycastHit hit;

        // 【【【 GDD V11.2 核心 BUG 修复: 100% 使用“图层蒙版” 】】】
        // 
        // 
        // V11.2: 100% 只在“您指定”的“棋盘图层”上进行 100% 检测
        // (V11.2 100% 移除了硬编码的 'LayerMask.GetMask("Default")')
        // 
        // 
        if (Physics.Raycast(ray, out hit, 100f, tileLayerMask))
        {
            // 【【 GDD V11.1 核心 BUG 修复: 100% 检查“空闲” 】】
            Vector3 targetDropPosition = hit.point + Vector3.up * 0.5f;

            // V11.1: 100% 检查目标格子是否“已被占用”?
            if (IsPositionOccupied(targetDropPosition))
            {
                // 100% 目标格子“已被占用”! 
                Debug.LogWarning($"[GDD V11.1] 拖放失败! 目标格子 {targetDropPosition} 100% 已被占用!");
            }
            else
            {
                // 100% 目标格子 100%“空闲”!

                // 1. 【 V10.1 目标: “战场” 】
                if (hit.collider.CompareTag("DeployableTile"))
                {
                    // (V10.1) 100% TODO: 检查 V5.0 人口上限

                    Debug.Log($"[GDD V11.2] 拖放成功: {name} 100% 部署到“战场”");
                    transform.position = targetDropPosition;
                    UnitManager.Instance.RegisterUnit(unitPresenter);
                    Destroy(placeholder.gameObject);
                    return;
                }

                // 2. 【 V10.1 目标: “备战席”  】
                if (hit.collider.CompareTag("BenchTile"))
                {
                    Debug.Log($"[GDD V11.2] 拖放成功: {name} 100% 部署到“备战席” ");
                    transform.position = targetDropPosition;
                    PlayerInventory.Instance.AddUnitToBench_DATA_ONLY(myInstance);
                    Destroy(placeholder.gameObject);
                    return;
                }
            }
        }

        // 3. 【【 拖放失败! (V11.0 修正) 】】
        // (原因: 1. 拖到无效区域; 2. V11.1: 目标格子已被占用; 3. V11.2: 射线未命中 'TileLayerMask')
        Debug.LogWarning($"[GDD V11.2] 拖放失败! (射线未命中 'TileLayerMask' 上的有效格子). {name} 100% 弹回“旧位置”。");

        transform.position = placeholder.position;

        // 【【 GDD V11.0 核心 (修复 BUG B: "弹回复制") 】】
        if (isFromBench)
        {
            PlayerInventory.Instance.AddUnitToBench_DATA_ONLY(myInstance);
        }
        else
        {
            UnitManager.Instance.RegisterUnit(unitPresenter);
        }

        Destroy(placeholder.gameObject);
    }

    // 【【【 GDD V11.1 核心 (修复 BUG: "无法正常拖放") 】】】
    private bool IsPositionOccupied(Vector3 targetPosition)
    {
        Collider[] hitColliders = Physics.OverlapSphere(targetPosition, 0.3f);
        foreach (var hit in hitColliders)
        {
            if (hit.CompareTag("PlayerUnit"))
            {
                if (hit.gameObject == this.gameObject)
                {
                    continue; // 100% 忽略自己
                }
                return true; // 100% 是另一个单位
            }
        }
        return false; // 100% 空闲
    }
}