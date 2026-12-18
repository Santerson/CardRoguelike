using UnityEngine;

public class PlayerCardTarget : MonoBehaviour
{
    [SerializeField] Color MouseOverColor = Color.red;
    [SerializeField] CreatureType creatureType = CreatureType.Enemy;
    TargettableScriptableObj PlayerTargettableReference;
    Color BaseColor;
    SpriteRenderer refRenderer;

    [System.Serializable] public enum CreatureType
    {
        Enemy,
        Player
    }
    

    private void Start()
    {
        refRenderer = GetComponentInChildren<SpriteRenderer>();
        BaseColor = refRenderer.color;
        PlayerTargettableReference = FindFirstObjectByType<PlayerTargettableReference>();
        if ( PlayerTargettableReference == null )
        {
            Debug.LogError($"Could not find a reference for targetting the player on {gameObject.name}!");
        }
    }

    private void OnMouseOver()
    {
        if (CardInspectionScreen.ScreenEnabled) return;
        // stub
        // highlight on mouse over with activated card
        if (CardBehaviorBase.SelectedCard && CardBehaviorBase.ShouldBeAbleToBeTargettedBySelectedCard(creatureType))
        {
            // highlight enemy
            refRenderer.color = BaseColor + MouseOverColor;
        }
    }

    private void OnMouseExit()
    {
        // stub
        // remove highlight on mouse exit
        refRenderer.color = BaseColor;
    }

    private void OnMouseDown()
    {
        if (CardInspectionScreen.ScreenEnabled) return;
        // if a card is selected, use it on this enemy
        if (CardBehaviorBase.IsAnyCardSelected && CardBehaviorBase.ShouldBeAbleToBeTargettedBySelectedCard(creatureType))
        {
            TargettableScriptableObj refObj = GetComponent<TargettableScriptableObj>();
            if (refObj == null)
            {
                Debug.LogError("The enemy selected is not targettable. Attach the \"TargettableScriptableObj\" component to it.");
                return;
            }
            // The player will use this card on the enemy
            CardBehaviorBase.SelectedCard.GetComponent<CardBehaviorBase>().TryUseCard(PlayerTargettableReference, refObj);
        }
    }
}
