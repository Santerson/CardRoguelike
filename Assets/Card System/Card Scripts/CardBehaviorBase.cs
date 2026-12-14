using UnityEngine;

public abstract class CardBehaviorBase : MonoBehaviour
{
    /// <summary>
    /// Indicates whether or not THIS card is currently selected by the player
    /// </summary>
    public bool IsThisCardSelected { get; private set; }
    /// <summary>
    /// Indicates if ANY card is currently selected by the player
    /// </summary>
    public static bool IsAnyCardSelected;
    public static CardBase SelectedCard;
    CardBase thisCard;

    private void Start()
    {
        thisCard = GetComponent<CardBase>();
    }

    /// <summary>
    /// This function runs when the card is used on a target.
    /// It must be implemented in the derived class to define the specific behavior of the card when used.
    /// Insure to call OnCardFinishUse() at the end of the implementation to reset the card selection state.
    /// </summary>
    /// <param name="Target">The targettableobject script of this gameobject</param>
    public abstract void OnCardUse(TargettableScriptableObj Target);

    /// <summary>
    /// Remember to call this function at the end of your OnCardUse implementation to reset the card selection state.
    /// </summary>
    protected void OnCardFinishUse()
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

    public void SelectCard()
    {
        // Check if any OTHER card is selected
        if (IsAnyCardSelected && SelectedCard != thisCard)
        {
            CheckFusionRecipies();
        }

        IsThisCardSelected = true;
        IsAnyCardSelected = true;
        SelectedCard = thisCard;
        // Additional logic for when the card is selected can be added here
    }

    /// <summary>
    /// Will check for any fusion recipes that can be performed with this card and any other selected card
    /// </summary>
    void CheckFusionRecipies()
    {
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
