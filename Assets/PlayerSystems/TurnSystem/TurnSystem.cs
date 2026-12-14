using UnityEngine;

public class TurnSystem : MonoBehaviour
{
    [SerializeField] bool EnableLogs = false;
    public static TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;
    public enum TurnState
    {
        PlayerTurn,
        EnemyTurn
    }

    StaminaManager refStaminaManager;

    private void Start()
    {
        refStaminaManager = FindFirstObjectByType<StaminaManager>();
        if (refStaminaManager == null)
        {
            Debug.LogError("TurnSystem: No StaminaManager found in the scene. Please ensure there is a StaminaManager in the scene.");
        }
    }

    private void Update()
    {
        // For testing purposes, you can use keyboard input to end the turn
        if (Input.GetKeyDown(KeyCode.Space))
        {
            EndCurrentTurn();
        }
    }

    /// <summary>
    /// Swaps the turn between player and enemy
    /// </summary>
    public void EndCurrentTurn()
    {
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

    private void StartEnemyTurn()
    {
        refStaminaManager.RecoverStamina();
        CurrentTurn = TurnState.EnemyTurn;
        if (EnableLogs) Debug.Log("TurnSystem: Enemy Turn Started");
    }

    private void StartPlayerTurn()
    {
        CurrentTurn = TurnState.PlayerTurn;
        if (EnableLogs) Debug.Log("TurnSystem: Player Turn Started");
    }
    
}
