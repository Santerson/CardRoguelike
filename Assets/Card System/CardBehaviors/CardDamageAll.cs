using System.Linq;
using UnityEngine;

public class CardDamageAll : CardBehaviorBase
{
    [SerializeField] int DamageAmount;
    protected override void OnCardUse(TargettableScriptableObj Caster, TargettableScriptableObj Target)
    {
        // Get all objects of type Target
        var objs = FindObjectsByType<TargettableScriptableObj>(FindObjectsSortMode.None)
            .Where(obj => obj.GetType() == Target.GetType()).ToArray();

        // Calculate damage
        int damage = DamageAmount + Caster.GetFlatDamage();

        // hit all of them
        foreach (var obj in objs)
        {
            obj.TakeDamage(damage);
        }
        // reset flat damage
        Caster.ResetFlatDamage();

        /*****************************/
        OnCardFinishUse(Caster, Target);
    }
}
