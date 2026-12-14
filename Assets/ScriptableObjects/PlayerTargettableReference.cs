using UnityEngine;

public class PlayerTargettableReference : TargettableScriptableObj
{
    [SerializeField] StaminaManager refPlayerStam;
    public override int CurrentStamina { get => refPlayerStam.CurrentStamina; set => refPlayerStam.ReduceStamina(value); }
}
