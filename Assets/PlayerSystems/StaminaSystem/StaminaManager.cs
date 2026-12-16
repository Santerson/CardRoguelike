using TMPro;
using UnityEngine;

public class StaminaManager : MonoBehaviour
{
    [SerializeField] private int maxStamina = 2;
    public int StaminaRecoveryRate = 1;
    [SerializeField] TextMeshProUGUI StaminaText;
    public int CurrentStamina { get; private set; } = 0;
    TurnSystem RefTurnSystem;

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
        UpdateStaminaText();
    }

    public void ReduceStamina(int amount)
    {
        CurrentStamina -= amount;
        UpdateStaminaText();
    }

    private void UpdateStaminaText()
    {
        StaminaText.text = $"{CurrentStamina}/{maxStamina}";
        RefTurnSystem.UpdatePlayerTurnButtonColor();
    }
}
