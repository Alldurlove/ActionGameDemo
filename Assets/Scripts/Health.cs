using UnityEngine;

// Put Health on anything that can be damaged: enemies, player, breakable props, etc.
public class Health : MonoBehaviour
{
    [Header("Health")]
    public int maxHp = 100;

    private int currentHp;

    public event System.Action OnDamaged; // Event to notify when the object takes damage.

    void Start()
    {
        currentHp = maxHp;
    }

    // Public means other scripts can call this method.
    // PlayerAttack calls it after a successful hit detection.
    public void TakeDamage(int amount)
    {
        currentHp -= amount;
        OnDamaged?.Invoke(); // Notify subscribers that damage has been taken.

        Debug.Log(gameObject.name + " took " + amount + " damage. Current HP: " + currentHp, this);

        if (currentHp <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log(gameObject.name + " died.", this);
        Destroy(gameObject);
    }
}
