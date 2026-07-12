using UnityEngine;

/// <summary>
/// Third-person camera.
/// Normal mode: mouse controls camera rotation around the player.
/// Lock-on mode: press F to lock the camera onto the nearest enemy.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Follow Target")]
    [Tooltip("Player transform.")]
    public Transform target;

    [Header("Normal Camera")]
    [Tooltip("Camera offset in normal mode.")]
    public Vector3 offset = new Vector3(0f, 2f, -5f);

    [Header("Rotation")]
    public float rotationSpeed = 3f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    [Header("Smooth")]
    public float smoothTime = 0.1f;

    [Header("Lock On")]
    public KeyCode lockKey = KeyCode.F;
    public LayerMask lockTargetLayer = 1 << 3; // Enemy layer
    public float lockSearchRadius = 12f;
    public float lockCameraDistance = 5f;
    public float lockCameraHeight = 2f;
    public float lockLookHeight = 1.2f;

    private float yaw;
    private float pitch;
    private Vector3 velocity;
    private Transform lockedTarget;

    public bool HasLockedTarget => lockedTarget != null;
    public Transform LockedTarget => lockedTarget;

    void Start()
    {
        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleLockInput();

        if (lockedTarget != null && !lockedTarget.gameObject.activeInHierarchy)
        {
            ClearLockTarget();
        }

        if (lockedTarget != null)
        {
            UpdateLockCamera();
        }
        else
        {
            UpdateNormalCamera();
        }
    }

    private void HandleLockInput()
    {
        if (!Input.GetKeyDown(lockKey)) return;

        if (lockedTarget != null)
        {
            ClearLockTarget();
            return;
        }

        lockedTarget = FindNearestLockTarget();

        if (lockedTarget != null)
            Debug.Log("[ThirdPersonCamera] Locked target: " + lockedTarget.name, lockedTarget);
        else
            Debug.Log("[ThirdPersonCamera] No enemy found in lock range.", this);
    }

    private Transform FindNearestLockTarget()
    {
        Collider[] hits = Physics.OverlapSphere(target.position, lockSearchRadius, lockTargetLayer);

        Transform nearest = null;
        float nearestSqrDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Transform candidate = hit.GetComponentInParent<Health>()?.transform ?? hit.transform;
            float sqrDistance = (candidate.position - target.position).sqrMagnitude;

            if (sqrDistance < nearestSqrDistance)
            {
                nearest = candidate;
                nearestSqrDistance = sqrDistance;
            }
        }

        return nearest;
    }

    private void ClearLockTarget()
    {
        lockedTarget = null;
    }

    private void UpdateNormalCamera()
    {
        yaw += Input.GetAxis("Mouse X") * rotationSpeed;
        pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 targetPosition = target.position + rotation * offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    private void UpdateLockCamera()
    {
        Vector3 targetToEnemy = lockedTarget.position - target.position;
        targetToEnemy.y = 0f;

        if (targetToEnemy.sqrMagnitude < 0.01f)
            targetToEnemy = target.forward;

        Vector3 lockDirection = targetToEnemy.normalized;
        Vector3 targetPosition = target.position - lockDirection * lockCameraDistance + Vector3.up * lockCameraHeight;
        Vector3 lookPoint = lockedTarget.position + Vector3.up * lockLookHeight;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        transform.LookAt(lookPoint);

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x;
    }
}
