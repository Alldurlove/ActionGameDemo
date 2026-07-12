using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    public int attackDamage = 20;
    public float attackRange = 1.5f;

    [Header("Hit Detection")]
    [Tooltip("Empty object placed in front of the player. It is the center of the attack sphere.")]
    public Transform attackPoint;

    [Tooltip("Only colliders on these layers can be hit by the attack.")]
    public LayerMask enemyLayer;

    // PlayerAnimation listens to this event and plays the attack animation.
    public event System.Action OnAttack;

    public bool isAttacking = false;

    private bool NextCombo = false;

    public event System.Action OnCombo;
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking&& !NextCombo)
        {
            isAttacking = true;
            Debug.Log("[PlayerAttack] Attack input received.", this);
            OnAttack?.Invoke();
        }
        if (Input.GetMouseButtonDown(0) && NextCombo)
        {
            
            OnCombo?.Invoke();
        }
    }

    // Called by AnimationEventRelay when the weapon reaches the hit frame.
    public void PerformHitDetection()
    {
        if (attackPoint == null)
        {
            Debug.LogError("[PlayerAttack] AttackPoint is not assigned.", this);
            return;
        }

        Debug.Log("[PlayerAttack] Performing hit detection. Point: " + attackPoint.position + ", Range: " + attackRange + ", Mask: " + enemyLayer.value, this);

        Collider[] hits = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayer);
        Debug.Log("[PlayerAttack] Hit colliders count: " + hits.Length, this);

        if (hits.Length == 0)
        {
            Collider[] nearbyColliders = Physics.OverlapSphere(attackPoint.position, attackRange);
            Debug.Log("[PlayerAttack] Nearby colliders on all layers: " + nearbyColliders.Length, this);

            foreach (Collider nearby in nearbyColliders)
            {
                string layerName = LayerMask.LayerToName(nearby.gameObject.layer);
                Debug.Log("[PlayerAttack] Nearby: " + nearby.name + ", Layer: " + layerName, nearby);
            }
        }

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();

            if (health == null)
            {
                Debug.LogWarning("[PlayerAttack] Hit " + hit.name + ", but no Health component was found.", hit);
                continue;
            }

            Debug.Log("[PlayerAttack] Damaging " + health.gameObject.name + " for " + attackDamage + " HP.", health);
            health.TakeDamage(attackDamage);
        }
    }

    // Called by AnimationEventRelay near the end of the attack animation.
    public void NextComboOpen()
    {
        NextCombo = true;
        

    }
    public void OnAttackEnd()
    {
        isAttacking = false;
        NextCombo = false;
        Debug.Log("[PlayerAttack] Attack finished.", this);
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
