using UnityEngine;

public class PlayerTargettableReference : TargettableScriptableObj
{
    [SerializeField] StaminaManager refPlayerStam;
    [SerializeField] HealthManager refPlayerHealth;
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
        throw new System.NotImplementedException();
    }
}
