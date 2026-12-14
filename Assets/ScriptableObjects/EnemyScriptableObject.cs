using UnityEngine;

public class EnemyScriptableObject : TargettableScriptableObj
{
    EnemyBase refEnemy;
    public override int CurrentStamina { get => refEnemy.CurrentStamina; set => refEnemy.UseStamina(value); }

    private void Start()
    {
        refEnemy = GetComponent<EnemyBase>();
        if (refEnemy == null)
        {
            Debug.LogError("EnemyScriptableObject: No EnemyBase component found on this GameObject.");
        }
    }
}
