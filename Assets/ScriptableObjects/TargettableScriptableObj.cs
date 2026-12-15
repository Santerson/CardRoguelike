using UnityEngine;

public abstract class TargettableScriptableObj : MonoBehaviour
{
    public abstract int CurrentStamina { get; } 
    public abstract int CurrentHealth { get; }

    public abstract void TakeDamage(int amount);
    public abstract void HealHealth(int amount);
    public abstract void UseStamina(int amount);
    public abstract void RecoverStamina(int amount);
}
