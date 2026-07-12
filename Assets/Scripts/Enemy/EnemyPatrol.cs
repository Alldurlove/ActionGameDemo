// ============================================================
// 文件：EnemyPatrol.cs
// 挂载对象：敌人 GameObject
// 依赖组件：NavMeshAgent（需要在同一个 GameObject 上）
// 功能：巡逻 + 发现玩家后追击，脱离范围后返回巡逻
// ============================================================

using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    // ─────────────────────────────────────────────
    //  enum（枚举）：定义敌人的"状态"
    //
    //  enum 是一种特殊的类型，用来列出"有限的几种可能值"
    //  比用数字（0=巡逻、1=追击）更可读，也不容易写错
    //  声明在类的内部、方法的外部，整个类都能访问
    // ─────────────────────────────────────────────
    private enum State
    {
        Patrolling, // 巡逻中
        Chasing     // 追击中
    }

    // ─────────────────────────────────────────────
    //  Inspector 字段
    // ─────────────────────────────────────────────

    [Header("巡逻路点")]
    public Transform[] waypoints;

    [Header("移动速度")]
    public float patrolSpeed = 2f;   // 巡逻速度（慢，像在漫步）
    public float chaseSpeed  = 5f;   // 追击速度（快，像在冲刺）

    [Header("检测范围")]
    // 以敌人为圆心，这个半径内的玩家会被发现，触发追击
    public float detectionRange = 8f;
    // 玩家跑出这个范围后，敌人放弃追击（比 detectionRange 大一点，
    // 避免玩家站在边界上时敌人反复切换状态）
    public float loseRange = 12f;

    [Header("巡逻参数")]
    public float stopDistance = 0.5f;

    // ─────────────────────────────────────────────
    //  私有字段
    // ─────────────────────────────────────────────

    private NavMeshAgent agent;
    private int          currentIndex = 0;

    // 当前所处的状态，初始值为巡逻
    // 声明变量时可以直接赋初始值，不一定非得在 Start() 里赋
    private State currentState = State.Patrolling;

    // 玩家的 Transform，在 Start() 里通过 Tag 自动查找
    // 不需要在 Inspector 里手动拖，更方便
    private Transform player;


    // ─────────────────────────────────────────────
    //  Start()
    // ─────────────────────────────────────────────
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        SetLayerRecursively(gameObject, LayerMask.NameToLayer("Enemy"));

        // GameObject.FindWithTag() 在整个场景里搜索 Tag 为指定值的物体
        // 前提：玩家 GameObject 顶部的 Tag 下拉框设置为 "Player"
        // （Inspector 最顶部，Component 列表上方）
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            // 找到玩家物体后，取它的 Transform 存起来备用
            // 后续用 player.position 就能随时获取玩家的世界坐标
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("[EnemyPatrol] 找不到 Tag 为 Player 的物体，追击功能不可用！");
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("[EnemyPatrol] 没有设置路点！");
            return;
        }

        // 进入初始状态：巡逻
        EnterPatrolState();
    }


    // ─────────────────────────────────────────────
    //  Update()：状态机主循环
    //
    //  结构分两步：
    //    第一步 → 判断要不要"切换状态"
    //    第二步 → 执行"当前状态的行为"
    //
    //  这种写法叫"状态机（State Machine）"，是游戏 AI 最基础的设计模式。
    //  好处：每种状态的逻辑互不干扰，加新状态只需新增分支
    // ─────────────────────────────────────────────
    void Update()
    {
        if (player == null || waypoints == null || waypoints.Length == 0) return;

        // Vector3.Distance() 计算两个三维坐标之间的直线距离
        // transform.position 是敌人自身的位置，player.position 是玩家位置
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // ── 第一步：判断是否需要切换状态 ──────────
        if (currentState == State.Patrolling && distToPlayer <= detectionRange)
        {
            // 正在巡逻，且玩家进入检测范围 → 切换到追击
            EnterChaseState();
        }
        else if (currentState == State.Chasing && distToPlayer > loseRange)
        {
            // 正在追击，且玩家跑出丢失范围 → 切换回巡逻
            EnterPatrolState();
        }

        // ── 第二步：执行当前状态的每帧行为 ────────
        if (currentState == State.Patrolling)
        {
            UpdatePatrol();
        }
        else if (currentState == State.Chasing)
        {
            UpdateChase();
        }
    }


    // ─────────────────────────────────────────────
    //  状态切换函数（只在切换瞬间执行一次）
    //
    //  "进入某状态时做一次性初始化"的逻辑放这里
    //  和 Update 里"每帧持续执行"的逻辑分开，职责清晰
    // ─────────────────────────────────────────────

    private void EnterPatrolState()
    {
        currentState = State.Patrolling;
        agent.speed  = patrolSpeed;     // 切回慢速
        MoveToCurrentWaypoint();        // 继续走向当前路点（不从头重来）
    }

    private void EnterChaseState()
    {
        currentState = State.Chasing;
        agent.speed  = chaseSpeed;      // 切到快速
        // 不在这里设目标，UpdateChase() 每帧都会刷新玩家位置
    }


    // ─────────────────────────────────────────────
    //  状态行为函数（每帧由 Update 调用）
    // ─────────────────────────────────────────────

    private void UpdatePatrol()
    {
        // 到达当前路点后，走向下一个
        bool hasArrived = !agent.pathPending
                          && agent.remainingDistance <= stopDistance;
        if (hasArrived)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            MoveToCurrentWaypoint();
        }
    }

    private void UpdateChase()
    {
        // 每帧把目标更新为玩家当前位置
        // 玩家在移动，所以必须每帧刷新，不能只设一次
        agent.SetDestination(player.position);
    }


    // ─────────────────────────────────────────────
    //  工具方法
    // ─────────────────────────────────────────────

    private void MoveToCurrentWaypoint()
    {
        agent.SetDestination(waypoints[currentIndex].position);
    }

    private void SetLayerRecursively(GameObject targetObject, int layer)
    {
        if (layer < 0) return;

        targetObject.layer = layer;

        foreach (Transform child in targetObject.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }


    // ─────────────────────────────────────────────
    //  OnDrawGizmos()：Scene 视图可视化（Editor 专用）
    // ─────────────────────────────────────────────
    private void OnDrawGizmos()
    {
        // 画巡逻路径（青色连线）
        if (waypoints != null && waypoints.Length >= 2)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawSphere(waypoints[i].position, 0.2f);
                int next = (i + 1) % waypoints.Length;
                if (waypoints[next] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[next].position);
            }
        }

        // DrawWireSphere：画一个空心球的轮廓线，常用来表示"范围"
        // 黄色 = 检测范围（进入就开始追）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // 红色 = 丢失范围（跑出去才停止追）
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}
