using UnityEngine;

public class EnemyTargettableReference : TargettableScriptableObj
{
    EnemyBase refEnemy;
    EnemyDeckHolder refEnemyDeckHolder;
    public override int CurrentStamina
    {
        get => refEnemy.CurrentStamina;
    }
    public override int CurrentHealth
    {
        get => refEnemy.CurrentHealth;
    }

    public EnemyDeckHolder GetEnemyDeckHolder()
    {
        return refEnemyDeckHolder;
    }

    public EnemyBase GetEnemyBase()
    {
        return refEnemy;
    }

    public override void HealHealth(int amount)
    {
        refEnemy.HealHealth(amount);
    }

    public override void RecoverStamina(int amount)
    {
        refEnemy.ForceRecoverStamina(amount);
    }

    public override void TakeDamage(int amount)
    {
        refEnemy.TakeDamage(amount);
    }

    public override void UseStamina(int amount)
    {
        refEnemy.UseStamina(amount);
    }

    public override void ChangeFlatDamageAmount(int amount)
    {
        refEnemy.AddFlatDamage(amount);
    }

    public override int GetFlatDamage()
    {
        return refEnemy.GetFlatDamage();
    }

    public override void ResetFlatDamage()
    {
        refEnemy.SetFlatDamage(0);
    }

    private void Start()
    {
        refEnemy = GetComponent<EnemyBase>();
        if (refEnemy == null)
        {
            Debug.LogError("EnemyScriptableObject: No EnemyBase component found on this GameObject.");
        }
        refEnemyDeckHolder = GetComponent<EnemyDeckHolder>();
        if (refEnemyDeckHolder == null)
        {
            Debug.LogError("EnemyScriptableObject: No EnemyDeckHolder component found on this GameObject.");
        }
    }
}
