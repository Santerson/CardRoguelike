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
    [SerializeField] protected int MaxStamina = 1;
    [ReadOnly, SerializeField] protected int CurrentHealth;

    [Header("Enemy Visuals")]
    [SerializeField] Color enemyMouseOverColor = Color.red;
    Color BaseColor;
    SpriteRenderer refRenderer;

    bool initializedVariables = false;

    /// <summary>
    /// Initializes the enemy's health to the maximum health value
    /// </summary>
    protected void Awake()
    {
        initializedVariables = true;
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
    public void TakeDamage(float damage)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentHealth -= Mathf.FloorToInt(damage);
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
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        // stub
        Destroy(gameObject);
    }

    private void OnMouseOver()
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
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
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        // stub
        // remove highlight on mouse exit
        refRenderer.color = BaseColor;
    }

    private void OnMouseDown()
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        // if a card is selected, use it on this enemy
        if (CardBehaviorBase.IsAnyCardSelected)
        {
            TargettableScriptableObj refObj = GetComponent<TargettableScriptableObj>();
            if (refObj == null)
            {
                Debug.LogError("The enemy selected is not targettable. Attach the \"TargettableScriptableObj\" component to it.");
                return;
            }
            CardBehaviorBase.SelectedCard.GetComponent<CardBehaviorBase>().TryUseCard(refObj);
        }
    }
}
