using UnityEngine;

public class TurnSystem : MonoBehaviour
{
    [Header("Turn Button Colors")]
    [SerializeField] Color MouseOverTint = Color.gray;
    [SerializeField] Color OutOfStaminaColor = Color.green;
    [SerializeField] Color EnemyTurncolor = Color.red;

    [Header("References")]
    [SerializeField] GameObject StageClearScreenPrefab;
    
    [Header("Debug Settings")]
    [SerializeField] bool EnableLogs = false;

    private Color CurrentPlayerTurnButtonColor => refStaminaManager.CurrentStamina > 0 ? BaseButtonColor : OutOfStaminaColor;
    private Color BaseButtonColor;
    SpriteRenderer RefRenderer;
    HandManager RefHandManager;
    EnemyTurnManager RefEnemyTurnManager;

    public static TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;
    public enum TurnState
    {
        PlayerTurn,
        EnemyTurn
    }

    StaminaManager refStaminaManager;

    /// <summary>
    /// initializes variables
    /// </summary>
    private void Start()
    {
        refStaminaManager = FindFirstObjectByType<StaminaManager>();
        if (refStaminaManager == null)
        {
            Debug.LogError("TurnSystem: No StaminaManager found in the scene. Please ensure there is a StaminaManager in the scene.");
        }
        RefRenderer = GetComponentInChildren<SpriteRenderer>();
        if (RefRenderer == null)
        {
            Debug.LogError("TurnSystem: No SpriteRenderer found in the children of this GameObject. Please ensure there is a SpriteRenderer in the children.");
        }
        else
        {
            BaseButtonColor = RefRenderer.color;
        }
        RefHandManager = FindFirstObjectByType<HandManager>();
        if (RefHandManager == null)
        {
            Debug.LogError("TurnSystem: No HandManager found in the scene. Please ensure there is a HandManager in the scene.");
        }
        RefEnemyTurnManager = FindFirstObjectByType<EnemyTurnManager>();
        if (RefEnemyTurnManager == null)
        {
            Debug.LogError("TurnSystem: No EnemyTurnManager found in the scene. Please ensure there is an EnemyTurnManager in the scene.");
        }
        StartNewCombat();
    }

    public void UpdatePlayerTurnButtonColor()
    {
        RefRenderer.color = CurrentPlayerTurnButtonColor;
    }

    /// <summary>
    /// Swaps the turn between player and enemy
    /// </summary>
    public void EndCurrentTurn()
    {
        // Override here if no enemies are left alive
        if (FindObjectsByType<EnemyBase>(FindObjectsSortMode.InstanceID).Length == 0)
        {
            if (EnableLogs) Debug.Log("win");
            Instantiate(StageClearScreenPrefab, Vector2.zero, Quaternion.identity);
            return;
        }
        // Swap the turn state
        if (CurrentTurn == TurnState.PlayerTurn)
        {
            StartEnemyTurn();
        }
        else
        {
            StartPlayerTurn();
        }
    }

    public void StartNewCombat()
    {
        if (EnableLogs) Debug.Log("TurnSystem: New Combat Started");
        RefHandManager.NewBattleHandInstance();
        refStaminaManager.ResetStamina();
        StartPlayerTurn();
    }

    private void StartEnemyTurn()
    {
        if (EnableLogs) Debug.Log("TurnSystem: Enemy Turn Started");
        CardBehaviorBase.DeselectAllCards();
        CurrentTurn = TurnState.EnemyTurn;
        RefRenderer.color = EnemyTurncolor;
        // Handle the logic for enemy turns
        StartCoroutine(RefEnemyTurnManager.HandleEnemyTurn());
    }

    private void StartPlayerTurn()
    {
        if (EnableLogs) Debug.Log("TurnSystem: Player Turn Started");
        refStaminaManager.RecoverStamina();
        CurrentTurn = TurnState.PlayerTurn;
        // All entities draw cards
        RefHandManager.DrawCardsToMax();
        RefEnemyTurnManager.MakeEnemiesDraw();
        // Player turn
        RefRenderer.color = CurrentPlayerTurnButtonColor;
    }

    private void OnMouseEnter()
    {
        if (RefRenderer != null)
        {
            RefRenderer.color *= MouseOverTint;
        }
    }

    private void OnMouseDown()
    {
        if (CurrentTurn == TurnState.PlayerTurn) EndCurrentTurn();
    }

    private void OnMouseExit()
    {
        if (RefRenderer != null && CurrentTurn == TurnState.PlayerTurn)
        {
            RefRenderer.color = CurrentPlayerTurnButtonColor;
        }
    }
}
