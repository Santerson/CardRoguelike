using UnityEngine;

public class CardBasicDamage : CardBehaviorBase
{
    [Header("Card Stats")]
    [SerializeField] int damageAmount = 1;
    protected override void OnCardUse(TargettableScriptableObj C, TargettableScriptableObj T)
    {
        // Calculate damage
        int damage = damageAmount + C.GetFlatDamage();
        // inflict damage
        T.TakeDamage(damage);
        // reset flat damage for the caster
        C.ResetFlatDamage();

        /********************/
        OnCardFinishUse(C, T);
    }
}
