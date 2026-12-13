using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    // The base class for all enemies
    // - Health System
    // - Enemy deck system
    //   - Enemy attacking system
    // - Return to player turn system

    [Header("Enemy Stats")]
    [SerializeField] protected int MaxHealth = 10;
    protected int CurrentHealth;

    [Header("Enemy Visuals")]
    [SerializeField] Color enemyMouseOverColor = Color.red;
    Color BaseColor;
    SpriteRenderer refRenderer;

    /// <summary>
    /// Initializes the enemy's health to the maximum health value
    /// </summary>
    protected void Awake()
    {
        CurrentHealth = MaxHealth;
        refRenderer = GetComponentInChildren<SpriteRenderer>();
        if (refRenderer != null)
        {
            BaseColor = refRenderer.color;
        }
        else
        {
            Debug.LogWarning("SpriteRenderer component not found on " + gameObject.name);
        } 
    }

    /// <summary>
    /// Deals the corresponding damage to the enemy and kills them if they run out of health
    /// </summary>
    /// <param name="damage">The damage dealt to the enemy</param>
    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Kills the enemy
    /// </summary>
    void Die()
    {
        // stub
        Destroy(gameObject);
    }

    private void OnMouseOver()
    {
        // stub
        // highlight on mouse over with activated card
        if (CardBehaviorBase.IsAnyCardSelected)
        {
            // highlight enemy
            refRenderer.color = BaseColor + enemyMouseOverColor;
        }
    }

    private void OnMouseExit()
    {
        // stub
        // remove highlight on mouse exit
        refRenderer.color = BaseColor;
    }
}
