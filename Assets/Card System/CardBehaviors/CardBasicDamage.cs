using UnityEngine;

public class CardBasicDamage : CardBehaviorBase
{
    [Header("Card Stats")]
    [SerializeField] float damageAmount = 1f;
    protected override void OnCardUse(TargettableScriptableObj C, TargettableScriptableObj T)
    {
        // Implement the logic for dealing damage to the target T here
        EnemyBase enemy = T.GetComponent<EnemyBase>();
        if (enemy != null)
        {
            enemy.TakeDamage(damageAmount);
        }
        else
        {
            Debug.LogWarning("Attempted to use an attack card on an non-enemy.");
        }
        OnCardFinishUse();
    }
}
