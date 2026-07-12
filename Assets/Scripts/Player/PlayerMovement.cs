using UnityEngine;

/// <summary>
/// 玩家移动脚本（相机相对版）。
/// WASD 移动方向以相机朝向为基准，角色自动转向移动方向。
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("移动")]
    [Tooltip("移动速度（单位/秒）")]
    public float moveSpeed = 5f;
    
    [Header("奔跑")]
    [Tooltip("奔跑速度（单位/秒）")]
    public float runSpeed = 10f;
    
    
    [Header("旋转")]
    [Tooltip("角色转身的平滑度，越小越慢")]
    public float rotationSmoothTime = 0.1f;

    [Header("跳跃")]
    [Tooltip("跳跃高度（米）")]
    public float jumpHeight = 1.5f;

    [Header("重力")]
    [Tooltip("重力加速度，负值表示向下")]
    public float gravity = -9.81f;

    // ===== 内部变量 =====
    public float currentSpeed;
    public event System.Action IsJumping; // 跳跃事件，供动画脚本监听


    private CharacterController controller;
    private Vector3 velocity;           // 重力积攒的速度
    private float turnSmoothVelocity;   // SmoothDampAngle 用到的角度缓存
    private float jumpVelocity;         // 跳跃初速度（根据 jumpHeight 自动计算）

    private PlayerAttack playerAttack;
    private ThirdPersonCamera thirdPersonCamera;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerAttack = GetComponent<PlayerAttack>();
        if (Camera.main != null)
        {
            thirdPersonCamera = Camera.main.GetComponent<ThirdPersonCamera>();
        }
        // 根据期望高度计算跳跃初速度
        // 公式: v = √(2gh)  — 源自物理：上升高度 = v²/(2g)，变形得到 v
        // Mathf.Abs 把重力取绝对值（9.81），因为根号里不能是负数
        jumpVelocity = Mathf.Sqrt(jumpHeight * 2f * Mathf.Abs(gravity));
    }

    void Update()
    {
        bool grounded = controller.isGrounded; // 第一行缓存，后面统一用这个

        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        // -------- 1. 读取输入 --------
        float horizontal = Input.GetAxis("Horizontal");
        float vertical   = Input.GetAxis("Vertical");
        Vector3 input = new Vector3(horizontal, 0f, vertical).normalized;
        // .normalized 保证斜向移动（同时按 W+D）不会比正前方更快

        // -------- 2. 用相机的 XZ 方向做基准 --------
        // 取相机的前方和右方，但把 Y 分量丢掉（只在地面上移动）
        Transform cam = Camera.main.transform;              // 获取主相机
        Vector3 camForward = cam.forward;
        Vector3 camRight   = cam.right;
        camForward.y = 0f;  // 投射到水平面
        camRight.y   = 0f;
        camForward.Normalize();  // 重新归一化（因为丢掉了 Y）
        camRight.Normalize();

        // 输入方向 = 相机前 × W/S + 相机右 × A/D
        Vector3 moveDirection = camForward * input.z + camRight * input.x;

        if (Input.GetButtonDown("Jump") && grounded)
        {
            velocity.y = jumpVelocity;
            IsJumping?.Invoke();
        }
   



        currentSpeed = moveDirection.magnitude * moveSpeed;

        // -------- 3. 移动 --------
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
        if (Input.GetKey(KeyCode.LeftShift))
        {
            controller.Move(moveDirection * runSpeed * Time.deltaTime);
            currentSpeed = moveDirection.magnitude * runSpeed;
        }
        // -------- 4. 旋转角色朝向移动方向 --------
        if (thirdPersonCamera != null && thirdPersonCamera.HasLockedTarget)
        {
            RotateTowards(thirdPersonCamera.LockedTarget.position);
        }
        else if (input.magnitude >= 0.1f && !playerAttack.isAttacking)  // 有按键输入时才旋转
        {
            RotateTowards(transform.position + moveDirection);
        }

        // -------- 5. 跳跃 --------
        // GetButtonDown("Jump") 检测空格键按下（只在按下的那一帧返回 true）
        // controller.isGrounded 确保只有站在地面上才能跳（防止空中二段跳）

        // 调试：检测空格是否被按下

 

        // -------- 6. 重力 --------
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void RotateTowards(Vector3 worldPosition)
    {
        Vector3 direction = worldPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        // 计算目标朝向的角度
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        // SmoothDampAngle 让旋转丝滑，不会瞬间转过去
        float currentAngle = transform.eulerAngles.y;
        float smoothAngle = Mathf.SmoothDampAngle(
            currentAngle,
            targetAngle,
            ref turnSmoothVelocity,
            rotationSmoothTime
        );

        transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
    }
}
