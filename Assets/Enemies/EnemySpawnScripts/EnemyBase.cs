using TMPro;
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
    [ReadOnly] int FlatDamage = 0;
    [ReadOnly] public int CurrentHealth { get; protected set; }
    [ReadOnly, SerializeField] public int CurrentStamina { get; protected set; }

    [Header("Enemy Visuals")]
    [SerializeField] Color enemyMouseOverColor = Color.red;
    [SerializeField] LineRenderer HPBar;
    [SerializeField] TextMeshProUGUI HealthText;
    [SerializeField] DamageNumber DamageNumberPrefab;
    [SerializeField] Color DamageNumberColor;
    [SerializeField] Vector2 DamageNumberSpawnLocation;
    Color BaseColor;
    SpriteRenderer refRenderer;
    EnemyDeckHolder ThisEnemyDeck;
    public EnemyTargettableReference ThisEnemyReference { get; private set; }
    public PlayerTargettableReference RefPlayer { get; private set; }

    bool initializedVariables = false;
    float HealthBarYInitialPos = 0f;
    [ReadOnly] public bool FinishedTurn = false;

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
        ThisEnemyDeck = GetComponent<EnemyDeckHolder>();
        if (ThisEnemyDeck == null)
        {
            Debug.LogWarning("EnemyDeckHolder component not found on " + gameObject.name);
        }
        RefPlayer = FindFirstObjectByType<PlayerTargettableReference>();
        if (RefPlayer == null)
        {
            Debug.LogWarning("PlayerTargettableReference component not found in the scene.");
        }
        ThisEnemyReference = GetComponent<EnemyTargettableReference>();
        if (ThisEnemyReference == null)
        {
            Debug.LogWarning("EnemyScriptableObject component not found on " + gameObject.name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + DamageNumberSpawnLocation, new(0.2f, 0.2f));
    }

    private void Start()
    {
        HealthBarYInitialPos = HPBar.GetPosition(1).y;
        UpdateHealthBar();
    }

    /// <summary>
    /// Deals the corresponding damage to the enemy and kills them if they run out of health
    /// </summary>
    /// <param name="damage">The damage dealt to the enemy</param>
    public void TakeDamage(float damage)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentHealth -= Mathf.FloorToInt(damage);
        UpdateHealthBar();
        if (CurrentHealth <= 0)
        {
            Die();
        }
        SpawnDamageNumber((int)damage);

    }

    /// <summary>
    /// Heals the enemy by the specified amount, ensuring that their health does not exceed the maximum health value.
    /// </summary>
    /// <param name="health"></param>
    public void HealHealth(float health)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentHealth += Mathf.FloorToInt(health);
        UpdateHealthBar();
        if (CurrentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
    }

    /// <summary>
    /// Recovers the stamina for the enemy up to their max
    /// </summary>
    public void RecoverStamina()
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentStamina = MaxStamina;
    }

    /// <summary>
    /// Forces the recovery of stamina for the enemy by a specified amount, even if it exceeds their maximum stamina.
    /// </summary>
    /// <param name="stamina">The amount of stamina to recover</param>
    public void ForceRecoverStamina(int stamina)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentStamina += stamina;
    }

    /// <summary>
    /// Uses the specified amount of stamina for the enemy, reducing their current stamina accordingly.
    /// </summary>
    /// <param name="stamina"></param>
    public void UseStamina(int stamina)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        CurrentStamina -= stamina;
    }

    /// <summary>
    /// Takes the complete turn of the enemy, including stamina regeneration
    /// and executing the enemy's actions based on their deck.
    /// </summary>
    public void TakeTurn(float timeBetweenTurns)
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        // Start by recovering stamina
        RecoverStamina();
        // Then draw cards to fill the enemy's hand
        ThisEnemyDeck.HandleDeckAndCardUsage(timeBetweenTurns);
    }

    public void MakeEnemyDrawMax()
    {
        ThisEnemyDeck.DrawCardsToMax();
    }

    public int GetFlatDamage() => FlatDamage;
    public void AddFlatDamage(int amount) { FlatDamage += amount; }
    public void SetFlatDamage(int amount) { FlatDamage = amount; }

    /// <summary>
    /// Kills the enemy
    /// </summary>
    void Die()
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        // stub
        TurnSystem.EnemiesAlive--;
        Destroy(gameObject);
    }

    private void UpdateHealthBar()
    {
        HPBar.SetPosition(1, new(0,Mathf.Lerp(0, HealthBarYInitialPos, (float)CurrentHealth / MaxHealth)));
        HealthText.text = CurrentHealth.ToString();
    }

    private void SpawnDamageNumber(int damage, bool isDamage = true)
    {
        DamageNumber d = Instantiate(DamageNumberPrefab, (Vector2)transform.position + DamageNumberSpawnLocation, Quaternion.identity);
        d.TextColor = DamageNumberColor;
        string addon = isDamage ? "-" : "";
        d.DamageNumberText = addon + damage.ToString();
    }

    private void OnMouseOver()
    {
        if (!initializedVariables) Debug.LogWarning("EnemyBase: Variables not initialized. You probably need to call base.awake()");
        if (CardInspectionScreen.ScreenEnabled) return;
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
        if (CardInspectionScreen.ScreenEnabled) return;
        // if a card is selected, use it on this enemy
        if (CardBehaviorBase.IsAnyCardSelected)
        {
            TargettableScriptableObj refObj = GetComponent<TargettableScriptableObj>();
            if (refObj == null)
            {
                Debug.LogError("The enemy selected is not targettable. Attach the \"TargettableScriptableObj\" component to it.");
                return;
            }
            // The player will use this card on the enemy
            CardBehaviorBase.SelectedCard.GetComponent<CardBehaviorBase>().TryUseCard(RefPlayer, refObj);
        }
    }

}
