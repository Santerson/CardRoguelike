using UnityEngine;

public class CardFusionRecipe : MonoBehaviour
{
    // This class represents a fusion recipe for cards in the game.

    // - The OTHER card needed for the fusion
    // - The resulting card from the fusion (inserting into the hand)

    [SerializeField] CardBase OtherCard; // The other card needed for the fusion
    [SerializeField] CardBase ResultingCard; // The resulting card from the fusion
    CardBase ThisCard; // Reference to the CardBase component of this card
    CardBehaviorBase RefCardBehaviorBase; // Reference to the CardBehaviorBase component of this card

    void Start()
    {
        RefCardBehaviorBase = GetComponent<CardBehaviorBase>();
        ThisCard = GetComponent<CardBase>();
    }

    private void Update()
    {
        CheckForFusion();
    }

    // Checks if the card can be fused with the other card
    void CheckForFusion()
    {
        // Check if the player has selected this card
        if (!RefCardBehaviorBase.IsThisCardSelected) return;
        // 
    }

    /// <summary>
    /// Attempts a fusion between this card and the specified other card.
    /// If successful, creates the fused card and adds it to the player's hand
    /// </summary>
    /// <param name="otherCard">The other card to fuse with this fusion recipe</param>
    /// <returns>true if the fustion was successful, false otherwise</returns>
    public bool AttemptFusion(CardBase otherCard)
    {
        // Check if the other card matches the required card for fusion
        if (otherCard.GetCardID() == OtherCard.GetCardID())
        {
            // Fusion successful, create the resulting card
            CreateResultingCard(otherCard);
            return true;
        }
        else
        {
            // Fusion failed, handle accordingly (e.g., show a message)
            Debug.Log("Fusion failed: The other card does not match the required card.");
            return false;
        }
    }

    void CreateResultingCard(CardBase otherCard)
    {
        HandManager refCardManager = FindFirstObjectByType<HandManager>();
        if (refCardManager == null)
        {
            Debug.LogError("CardManager not found in the scene. Please ensure there is a CardManager present.");
            return;
        }
        // Delete this card (from the hand)
        refCardManager.RemoveCardFromHand(ThisCard, false);
        // Delete other card (from the hand)
        refCardManager.RemoveCardFromHand(otherCard, false);
        // Create a new card following the fusion recipe
        refCardManager.AddCardToHand(ResultingCard);
    }

    public int GetOtherCardID()
    {
        if (OtherCard == null)
        {
            Debug.LogError("Other Card is not assigned! Assign it in the editor!");
            return -1; // Return an invalid ID
        }
        return OtherCard.GetCardID();
    }
}
