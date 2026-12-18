using UnityEngine;
using System.Collections.Generic;
using TMPro;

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
    [SerializeField] TextMeshProUGUI DeckLeftText;

    [Header("Card Spawn Options")]
    [SerializeField] Vector2 CardSpawnPosition = new(0, 0);
    [SerializeField] Vector2 CardSpawnSpacing = new(1, 0);

    public static HandManager Instance;

    // Holds all the cards in the player's current hand
    public List<CardBase> Hand { get; private set; } = new();
    // Holds all the spawned card instances in the scene. These should be deleted whenever
    // new cards are spawned
    private List<GameObject> SpawnedCardInstances = new();
    // Holds the assets of the cards being instantiated
    private List<CardBase> HandAssets = new();

    [SerializeField, ReadOnly] List<CardBase> DeckInstance = new();

    private void Start()
    {
        Instance = this;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    /// <summary>
    /// Draws cards from the deck until the player's hand is at maximum size or the deck is empty.
    /// Then refreshes the player's hand display by spawning the cards in the scene.
    /// Typically, this should be what you call when you want to draw cards to the player's hand.
    /// </summary>
    public void DrawCardsToMax()
    {
        bool[] shouldRotateCards = new bool[5];
        while (HandAssets.Count < MaxHandSize && DeckInstance.Count > 0)
        {
            DrawCard();
            // Rotate only cards that spawn from this function
            shouldRotateCards[HandAssets.Count - 1] = true;
        }
        SpawnPlayerHand(shouldRotateCards);
    }

    /// <summary>
    /// Adds a card to the player's hand if the hand is not already at maximum size, or if bypassMaxCards is true.
    /// Optionally refreshes the player's hand display after adding the card.
    /// </summary>
    /// <param name="cardToAdd"></param>
    /// <param name="bypassMaxCards">WARNING: use this with care as it can easily cause problems if set to true</param>
    /// <param name="refreshPlayerHand"></param>
    public void AddCardToHand(CardBase cardToAdd, int index = -1, bool bypassMaxCards = false, bool refreshPlayerHand = true)
    {
        if (HandAssets.Count < MaxHandSize || bypassMaxCards)
        {
            if (index <= HandAssets.Count && index != -1)
                HandAssets.Insert(index == HandAssets.Count ? index - 1 : index, cardToAdd);
            else
                HandAssets.Add(cardToAdd);
            if (refreshPlayerHand) SpawnPlayerHand();
        }
        else
        {
            Debug.LogWarning("Cannot add card to hand: Hand is already at maximum size.");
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

    public int GetQuantityOfCardInDeck(CardBase card)
    { 
        // find all cards that are equal to card
        List<CardBase> instances = Deck.FindAll(c => c == card);
        // return the amount of instances
        return instances.Count;
    }

    /// <summary>
    /// Draws a card from the deck and adds it to the player's hand
    /// <return>The drawn card or NULL if the deck is empty</return>
    /// </summary>
    CardBase DrawCard()
    {
        if (DeckInstance.Count > 0)
        {
            // Draw the top card from the deck
            CardBase drawnCard = DeckInstance[0];
            DeckInstance.RemoveAt(0);
            HandAssets.Add(drawnCard);
            DeckLeftText.text = DeckInstance.Count.ToString();
            return drawnCard;
        }
        return null;
    }

    /// <summary>
    /// Updates the player's hand by spawning cards from the hand into the scene
    /// </summary>
    void SpawnPlayerHand(bool[] shouldRotateCards = null)
    {
        shouldRotateCards ??= new bool[HandAssets.Count];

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
            // Store the prefab of the card to the spawned card's CardBase component so that it can be referenced later
            CardBase refCard = spawnedCard.GetComponent<CardBase>();
            refCard.OriginalPrefab = HandAssets[i];
            // Add it to the instances list so that it can be deleted later
            SpawnedCardInstances.Add(spawnedCard);
            // Set the card to flip on spawn if it was not originally in the card assets list (i.e., it was drawn from the deck)
            if (shouldRotateCards[i])
                spawnedCard.GetComponent<CardRotate>().WhenRotate = CardRotate.RotateType.RotateOnSpawn;
            Hand.Add(refCard);
            spawnPosition += CardSpawnSpacing;
            CardFusionRecipe[] fusions = refCard.GetComponents<CardFusionRecipe>();
            foreach (CardFusionRecipe fusion in fusions)
                fusion.CheckForFusion(HandAssets, DeckInstance);
        }
    }

    public void NewBattleHandInstance()
    {
        // (shallow) copy the deck to the deck instance
        DeckInstance = new List<CardBase>(Deck);
        DeckInstance.Shuffle();
        foreach (GameObject spawnedCard in SpawnedCardInstances)
        {
            Destroy(spawnedCard);
        }
        SpawnedCardInstances.Clear();
        HandAssets.Clear();
        DrawCardsToMax();
    }

    public void AddCardToDeck(CardBase card)
    {
        Deck.Add(card);
    }

    public void DiscardCard(CardBase card)
    {
        for (int i = 0; i < Hand.Count; i++)
        {
            if (Hand[i] == card)
            {
                Hand.RemoveAt(i);
                HandAssets.RemoveAt(i);
                Destroy(card.gameObject);
                SpawnPlayerHand();
                return;
            }
        }
        Debug.LogWarning("Attempted to discard a card that is not in the hand.");
    }
}
