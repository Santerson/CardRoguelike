using UnityEngine;

public abstract class TargettableScriptableObj : MonoBehaviour
{
    public abstract int CurrentStamina { get; } 
    public abstract int CurrentHealth { get; }

    public abstract void TakeDamage(int amount);
    public abstract void HealHealth(int amount);
    /// <summary>
    /// Either heals or hurts the creature based on the amount given.
    /// Positive number is healing, negative is damage
    /// </summary>
    /// <param name="amount"></param>
    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            TakeDamage(-amount);
        }
        else if (amount > 0)
        {
            HealHealth(amount);
        }
    }
    public abstract void UseStamina(int amount);
    public abstract void RecoverStamina(int amount);
    public abstract void ChangeFlatDamageAmount(int amount);
    public abstract int GetFlatDamage();
    public abstract void ResetFlatDamage();
}
