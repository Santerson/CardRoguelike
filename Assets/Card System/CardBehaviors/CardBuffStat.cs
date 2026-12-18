using UnityEngine;
using System.Collections.Generic;

public class CardBuffStat : CardBehaviorBase
{
    [SerializeField] List<BuffingStat> BuffingStats = new();

    [System.Serializable] struct BuffingStat
    {
        public Stats stat;
        public int amount;
    }

    [System.Serializable] enum Stats
    {
        [Tooltip("Increases the user's stamina by this much")]
        Stamina,
        [Tooltip("Increases the damage of the next attack by this much")]
        FlatDamage,
        [Tooltip("Increases (or decreases) health by this amount.\nPositive number = health, Negative number = damage")]
        Health
    }
    protected override void OnCardUse(TargettableScriptableObj Caster, TargettableScriptableObj Target)
    {
        foreach (BuffingStat stat in BuffingStats)
        {
            switch (stat.stat)
            {
                case Stats.Stamina:
                    Caster.RecoverStamina(stat.amount);
                    break;
                case Stats.FlatDamage:
                    Caster.ChangeFlatDamageAmount(stat.amount);
                    break;
                case Stats.Health:
                    Caster.ChangeHealth(stat.amount);
                    break;
                default:
                    Debug.LogWarning("Tried to buff a stat that doesn't exist! This should never happen!");
                    break;
            }
        }
        /*****************************/
        OnCardFinishUse(Caster,Target);
    }
}
