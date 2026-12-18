using UnityEngine;

public class PlayerTargettableReference : TargettableScriptableObj
{
    [SerializeField] StaminaManager refPlayerStam;
    [SerializeField] HealthManager refPlayerHealth;
    [SerializeField] PlayerStatManager refStatManager;
    public override int CurrentStamina { get => refPlayerStam.CurrentStamina; }
    public override int CurrentHealth { get => refPlayerHealth.CurrentHealth; }

    public override void HealHealth(int amount)
    {
        refPlayerHealth.Heal(amount);
    }

    public override void RecoverStamina(int amount)
    {
        refPlayerStam.ForceRestoreStamina(amount);
    }

    public override void TakeDamage(int amount)
    {
        refPlayerHealth.TakeDamage(amount);
    }

    public override void UseStamina(int amount)
    {
        refPlayerStam.ReduceStamina(amount);
    }

    public override void ChangeFlatDamageAmount(int amount)
    {
        refStatManager.FlatDamage += amount;
    }

    public override int GetFlatDamage()
    {
        return refStatManager.FlatDamage;
    }

    public override void ResetFlatDamage()
    {
        refStatManager.FlatDamage = 0;
    }
}
