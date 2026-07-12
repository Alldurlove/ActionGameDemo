using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator       animator;
    private PlayerMovement movement;

    private PlayerAttack attack;
   
    void Start()
    {
        // GetComponent：在当前节点找
        // GetComponentInChildren：在当前节点和所有子节点里找
        // Animator 在子节点（模型上），所以用 InChildren
        animator = GetComponentInChildren<Animator>();
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        movement.IsJumping += () => animator.SetTrigger("IsJumping");
        attack.OnAttack    += () => animator.SetTrigger("IsAttacking");
        attack.OnCombo += () => animator.SetTrigger("OnCombo");
    }

    void LateUpdate()
    {
        animator.SetFloat("speed", movement.currentSpeed, 0.1f, Time.deltaTime);
    }
}
