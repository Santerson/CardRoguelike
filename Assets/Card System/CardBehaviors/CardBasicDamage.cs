using UnityEngine;

public class CardBasicDamage : CardBehaviorBase
{
    [Header("Card Stats")]
    [SerializeField] int damageAmount = 1;
    protected override void OnCardUse(TargettableScriptableObj C, TargettableScriptableObj T)
    {
        T.TakeDamage(damageAmount);
        OnCardFinishUse(C, T);
    }
}
