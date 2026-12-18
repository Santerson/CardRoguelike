using TMPro;
using UnityEngine;

public class StaminaManager : MonoBehaviour
{
    [SerializeField] private int maxStamina = 2;
    public int StaminaRecoveryRate = 1;
    [SerializeField] TextMeshProUGUI StaminaText;
    [SerializeField] DamageNumber StaminaLossNumberPrefab;
    [SerializeField] Color StaminaNumberColor = Color.blue;
    [SerializeField] Vector2 StaminaLossSpawnPosition;
    public int CurrentStamina { get; private set; } = 0;
    TurnSystem RefTurnSystem;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = StaminaNumberColor;
        Gizmos.DrawWireCube((Vector2)transform.position + StaminaLossSpawnPosition, new(0.2f, 0.2f));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        RefTurnSystem = FindFirstObjectByType<TurnSystem>();
        if (RefTurnSystem == null)
        {
            Debug.LogError("StaminaManager: No TurnSystem found in the scene. Please ensure there is a TurnSystem in the scene.");
        }
    }

    public void RecoverStamina()
    {
        CurrentStamina += StaminaRecoveryRate;
        if (CurrentStamina > maxStamina)
        {
            CurrentStamina = maxStamina;
        }
        SpawnStaminaNumber(StaminaRecoveryRate);
        UpdateStaminaText();
    }

    /// <summary>
    /// Resets the amount of stamina to the maximum
    /// </summary>
    public void ResetStamina()
    {
        CurrentStamina = maxStamina;
    }

    /// <summary>
    /// Forcefully restores stamina to the player.
    /// This adds via a number to the parameter. 
    /// This is NOT for ending turns.
    /// Cannot exceed max
    /// </summary>
    /// <param name="amount">amount of stamina to recover</param>
    public void ForceRestoreStamina(int amount)
    {
        CurrentStamina += amount;
        if (CurrentStamina > maxStamina)
        {
            CurrentStamina = maxStamina;
        }
        SpawnStaminaNumber(amount);
        UpdateStaminaText();
    }

    public void ReduceStamina(int amount)
    {
        CurrentStamina -= amount;
        SpawnStaminaNumber(-amount);
        UpdateStaminaText();
    }

    private void UpdateStaminaText()
    {
        StaminaText.text = $"{CurrentStamina}/{maxStamina}";
        RefTurnSystem.UpdatePlayerTurnButtonColor();
    }

    private void SpawnStaminaNumber(int number)
    {
        if (number == 0) return;
        DamageNumber obj = Instantiate(StaminaLossNumberPrefab, (Vector2)transform.position + StaminaLossSpawnPosition, Quaternion.identity);
        obj.TextColor = StaminaNumberColor;
        obj.DamageNumberText = number > 0 ? "+" + number.ToString() : number.ToString();
        obj.TextSpeed = number > 0 ? obj.TextSpeed : -obj.TextSpeed;
    }
}
