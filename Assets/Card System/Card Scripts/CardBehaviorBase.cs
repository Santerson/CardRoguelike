using UnityEngine;

public abstract class CardBehaviorBase : MonoBehaviour
{
    [Header("Card Selection State")]
    [SerializeField] Color SelectedColorTint = Color.gray;
    [SerializeField] CardTarget cardTarget = CardTarget.Enemy;
    
    public CardTarget GetCardTarget => cardTarget;

    /// <summary>
    /// Indicates whether or not THIS card is currently selected by the player
    /// </summary>
    public bool IsThisCardSelected { get; private set; }
    /// <summary>
    /// Indicates if ANY card is currently selected by the player
    /// </summary>
    public static bool IsAnyCardSelected;
    public static CardBase SelectedCard;
    public static CardTarget SelectedCardTarget => SelectedCard.RefCardBehaviorBase.cardTarget;
    CardBase thisCard;
    bool initializedVariables = false;
    StaminaManager refStaminaManager;

    [System.Serializable] public enum CardTarget
    {
        Enemy,
        Self,
        AOE,
        None
    }

    private void Awake()
    {
        initializedVariables = true;
        thisCard = GetComponent<CardBase>();
        refStaminaManager = FindFirstObjectByType<StaminaManager>();
    }

    public void DeselectSelectedCard()
    {
        SelectedCard.DeselectThisCard();
        IsThisCardSelected = false;
        IsAnyCardSelected = false;
        SelectedCard = null;
    }

    public void SelectCard()
    {
        if (!initializedVariables) Debug.LogWarning("CardBehaviorBase: Variables not initialized. You probably need to call base.awake()");
        // Check if any OTHER card is selected
        if (IsAnyCardSelected && SelectedCard != thisCard)
        {
            CheckFusionRecipies();
        }

        // Deselect the card if it's already selected
        if (IsAnyCardSelected && SelectedCard == thisCard)
        {
            DeselectSelectedCard();
            return;
        }

        // Deselect the currently active card if there is one
        if (SelectedCard != null)
        {
            SelectedCard.DeselectThisCard();
        }

        IsThisCardSelected = true;
        IsAnyCardSelected = true;
        SelectedCard = thisCard;
        // Additional logic for when the card is selected can be added here

    }

    public static void DeselectAllCards()
    {
        if (SelectedCard != null)
        {
            SelectedCard.DeselectThisCard();
            SelectedCard = null;
        }
        IsAnyCardSelected = false;
    }

    public void TryUseCard(TargettableScriptableObj Caster, TargettableScriptableObj Target)
    {
        if (!initializedVariables) Debug.LogWarning("CardBehaviorBase: Variables not initialized. You probably need to call base.awake()");
        if (thisCard.StaminaCost > Caster.CurrentStamina)
        {
            Debug.Log("Not enough stamina to use this card.");
            return;
        }
        Caster.UseStamina(thisCard.StaminaCost);
        OnCardUse(Caster, Target);
    }

    /// <summary>
    /// Whether or not a specific creature can be targetted by the selected card
    /// </summary>
    /// <returns></returns>
    public static bool ShouldBeAbleToBeTargettedBySelectedCard(PlayerCardTarget.CreatureType creature)
    {
        switch (SelectedCard.RefCardBehaviorBase.cardTarget)
        {
            case CardTarget.Enemy:
                return creature == PlayerCardTarget.CreatureType.Enemy;
            case CardTarget.Self:
                return creature == PlayerCardTarget.CreatureType.Player;
            case CardTarget.AOE:
                return creature == PlayerCardTarget.CreatureType.Enemy;
            default:
                return false;
        }
    }

    /// <summary>
    /// This function runs when the card is used on a target.
    /// It must be implemented in the derived class to define the specific behavior of the card when used.
    /// Insure to call OnCardFinishUse() at the end of the implementation to reset the card selection state.
    /// </summary>
    /// <param name="Target">The targettableobject script of this gameobject</param>
    protected abstract void OnCardUse(TargettableScriptableObj Caster, TargettableScriptableObj Target);

    /// <summary>
    /// Remember to call this function at the end of your OnCardUse implementation to reset the card selection state.
    /// </summary>
    protected void OnCardFinishUse(TargettableScriptableObj Caster, TargettableScriptableObj Target)
    {
        if (!initializedVariables) Debug.LogWarning("CardBehaviorBase: Variables not initialized. You probably need to call base.awake()");
        if (Caster is PlayerTargettableReference)
        {
            // untarget this card
            IsAnyCardSelected = false;
            SelectedCard = null;
            // remove this card from the hand
            HandManager refCardManager = FindFirstObjectByType<HandManager>();
            if (refCardManager == null)
            {
                Debug.LogError("HandManager not found in the scene. Ensure there is a HandManager in the scene.");
                return;
            }
            refCardManager.RemoveCardFromHand(thisCard);
        }
        if (Caster is EnemyTargettableReference)
        {
            // remove this card from the enemy's hand
            EnemyTargettableReference enemyTargettableReference = (EnemyTargettableReference)Caster;
            enemyTargettableReference.GetEnemyDeckHolder().RemoveCardFromHand(thisCard);
        }
    }

    /// <summary>
    /// Will check for any fusion recipes that can be performed with this card and any other selected card
    /// </summary>
    void CheckFusionRecipies()
    {
        if (!initializedVariables) Debug.LogWarning("CardBehaviorBase: Variables not initialized. You probably need to call base.awake()");
        // Get all CardFusionRecipe components attached to this card
        CardFusionRecipe[] cardFusionRecipes = GetComponents<CardFusionRecipe>();

        // Check if the other selected card matches any of the fusion recipes
        foreach (CardFusionRecipe recipe in cardFusionRecipes)
        {
            if (SelectedCard.GetCardID() == recipe.GetOtherCardID())
            {
                // If a match is found, perform the fusion and create the resulting card
                if (recipe.AttemptFusion(SelectedCard))
                {
                    // Deselect the other card
                    IsAnyCardSelected = false; 
                    SelectedCard = null;
                    // Exit the loop after finding a match
                    break; 
                }
            }
        }
    }


}
