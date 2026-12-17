using UnityEngine;
using System.Collections.Generic;

public class CardFusionRecipe : MonoBehaviour
{
    // This class represents a fusion recipe for cards in the game.

    // - The OTHER card needed for the fusion
    // - The resulting card from the fusion (inserting into the hand)

    [SerializeField] CardBase OtherCard; // The other card needed for the fusion
    [SerializeField] CardBase ResultingCard; // The resulting card from the fusion
    public CardBase ThisCard { get; private set; } // Reference to the CardBase component of this card
    public CardBase ThisPrefab => ThisCard.OriginalPrefab;
    public CardBase GetOtherCard => OtherCard;
    public CardBase GetResultingCard => ResultingCard;


    void Awake()
    {
        ThisCard = GetComponent<CardBase>();
    }

    /// <summary>
    /// Checks if fusions exist in the player's hand/deck
    /// </summary>
    /// <param name="hand"></param>
    /// <param name="deck"></param>
    public void CheckForFusion(List<CardBase> hand, List<CardBase> deck)
    {
        foreach (CardBase card in hand)
        {
            if (ThisCard.GetCardID() == card.GetCardID())
            {
                continue;
            }
            CardFusionRecipe[] fusions = card.GetComponents<CardFusionRecipe>();
            foreach (CardFusionRecipe fusion in fusions)
            {
                if (fusion.OtherCard.GetCardID() == ThisCard.GetCardID())
                {
                    // fusion in hand
                    HighlightThisInHand();
                    return;
                }
            }
        }

        foreach (CardBase card in deck)
        {
            if (ThisCard.GetCardID() == card.GetCardID())
            {
                continue;
            }
            CardFusionRecipe[] fusions = card.GetComponents<CardFusionRecipe>();
            foreach (CardFusionRecipe fusion in fusions)
            {
                if (fusion.OtherCard.GetCardID() == ThisCard.GetCardID())
                {
                    // fusion in deck
                    HighlightThisInDeck();
                    return;
                }
            }
        }
        DisableAllHighlightEffects();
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
        // Get the index of the other card
        int index = refCardManager.Hand.IndexOf(ThisCard);
        // Delete this card (from the hand)
        refCardManager.RemoveCardFromHand(ThisCard, false);
        // Delete other card (from the hand)
        refCardManager.RemoveCardFromHand(otherCard, false);
        // Create a new card following the fusion recipe
        refCardManager.AddCardToHand(ResultingCard, index);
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

    private void HighlightThisInHand()
    {
        ThisCard.FusionInHandEffect.SetActive(true);
    }

    private void HighlightThisInDeck()
    {
        ThisCard.FusionInDeckEffect.SetActive(true);
    }

    private void DisableAllHighlightEffects()
    {
        ThisCard.FusionInHandEffect.SetActive(false);
        ThisCard.FusionInDeckEffect.SetActive(false);
    }
}
