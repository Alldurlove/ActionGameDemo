using UnityEngine;

// This script receives Animation Events from the model/Animator object,
// then forwards them to PlayerAttack on the parent player object.
public class AnimationEventRelay : MonoBehaviour
{
    private PlayerAttack playerAttack;

    void Start()
    {
        // GetComponentInParent searches this object first, then its parents.
        // This is needed because Animator is often on the child model,
        // while PlayerAttack is usually on the player root object.
        playerAttack = GetComponentInParent<PlayerAttack>();

        if (playerAttack == null)
            Debug.LogError("[AnimationEventRelay] Parent PlayerAttack not found.", this);
    }

    // Called by an Animation Event at the hit frame of the attack animation.
    public void OnAttackHit()
    {
        if (playerAttack == null) return;

        Debug.Log("[AnimationEventRelay] Attack hit event fired.", this);
        playerAttack.PerformHitDetection();
    }

    // Called by an Animation Event near the end of the attack animation.
    public void OnAttackEnd()
    {
        if (playerAttack == null) return;

        Debug.Log("[AnimationEventRelay] Attack end event fired.", this);
        playerAttack.OnAttackEnd();
    }
}
