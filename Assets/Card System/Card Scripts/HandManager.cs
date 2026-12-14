using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR;

public class HandManager : MonoBehaviour
{
    [Header("Hand Options")]
    [Tooltip("Holds all the cards in the player's deck")]
    // Holds all the cards in the player's deck
    // Note: these are references to the card scripts, not the objects 
    [SerializeField] List<CardBase> Deck = new();
    [Tooltip("The maximum number of cards the player can hold in their hand")]
    // The maximum number of cards the player can hold in their hand
    [SerializeField] uint MaxHandSize = 5;

    [Header("Card Spawn Options")]
    [SerializeField] Vector2 CardSpawnPosition = new(0, 0);
    [SerializeField] Vector2 CardSpawnSpacing = new(1, 0);

    // Holds all the cards in the player's current hand
    public List<CardBase> Hand { get; private set; } = new();
    // Holds all the spawned card instances in the scene. These should be deleted whenever
    // new cards are spawned
    private List<GameObject> SpawnedCardInstances = new();
    // Holds the assets of the cards being instantiated
    private List<CardBase> HandAssets = new();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DrawCardsToMax();
        SpawnPlayerHand();
    }

    private void Update()
    {
        // For testing purposes, draw a card when the space key is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DrawCardsToMax();
            SpawnPlayerHand();
        }
    }

    void DrawCardsToMax()
    {
        while (HandAssets.Count < MaxHandSize && Deck.Count > 0)
        {
            DrawCard();
        }
    }

    /// <summary>
    /// Draws a card from the deck and adds it to the player's hand
    /// <return>The drawn card or NULL if the deck is empty</return>
    /// </summary>
    CardBase DrawCard()
    {
        if (Deck.Count > 0)
        {
            // Draw the top card from the deck
            CardBase drawnCard = Deck[0];
            Deck.RemoveAt(0);
            HandAssets.Add(drawnCard);
            return drawnCard;
        }
        return null;
    }

    /// <summary>
    /// Updates the player's hand by spawning cards from the hand into the scene
    /// </summary>
    void SpawnPlayerHand()
    {
        // delete all spawned cards
        foreach (GameObject spawnedCard in SpawnedCardInstances)
        {
            Destroy(spawnedCard);
        }
        SpawnedCardInstances.Clear();
        Hand.Clear();

        Vector2 spawnPosition = CardSpawnPosition - (CardSpawnSpacing * (HandAssets.Count - 1) / 2.0f);
        // for every card in the hand
        for (int i = 0; i < HandAssets.Count; i++)
        {
            // spawn the current card
            GameObject spawnedCard = Instantiate(HandAssets[i].gameObject, spawnPosition, Quaternion.identity);
            SpawnedCardInstances.Add(spawnedCard);
            Hand.Add(spawnedCard.GetComponent<CardBase>());
            spawnPosition += CardSpawnSpacing;
        }
    }

    /// <summary>
    /// Removes a card from the player's hand and optionally refreshes the player's hand display.
    /// </summary>
    /// <param name="cardToRemove"></param>
    /// <param name="refreshPlayerHand"></param>
    public void RemoveCardFromHand(CardBase cardToRemove, bool refreshPlayerHand = true)
    {
        for (int i = 0; i < Hand.Count; i++)
        {
            if (Hand[i] == cardToRemove)
            {
                Hand.RemoveAt(i);
                // Remove the card from the hand assets list as well
                HandAssets.RemoveAt(i);
                Destroy(cardToRemove.gameObject);
                if (refreshPlayerHand) SpawnPlayerHand();
                return;
            }
        }
        Debug.LogWarning("Attempted to remove a card that is not in the hand.");
    }

    /// <summary>
    /// Adds a card to the player's hand if the hand is not already at maximum size, or if bypassMaxCards is true.
    /// Optionally refreshes the player's hand display after adding the card.
    /// </summary>
    /// <param name="cardToAdd"></param>
    /// <param name="bypassMaxCards">WARNING: use this with care as it can easily cause problems if set to true</param>
    /// <param name="refreshPlayerHand"></param>
    public void AddCardToHand(CardBase cardToAdd, bool bypassMaxCards = false, bool refreshPlayerHand = true)
    {
        if (HandAssets.Count < MaxHandSize || bypassMaxCards)
        {
            HandAssets.Add(cardToAdd);
            if (refreshPlayerHand) SpawnPlayerHand();
        }
        else
        {
            Debug.LogWarning("Cannot add card to hand: Hand is already at maximum size.");
        }
    }
}
