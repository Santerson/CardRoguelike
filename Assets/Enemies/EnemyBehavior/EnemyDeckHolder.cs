using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR;

public class EnemyDeckHolder : MonoBehaviour
{
    // Ideally, we can have a front-IO with only the deck of the enemy
    // that's all we change from the engine
    // everything else is behind the scenes

    [Header("Enemy Deck Options")]
    [SerializeField] uint MaxHandSize = 3;
    [SerializeField] List<CardBase> EnemyDeck = new();

    [Header("Card Spawn Options")]
    [SerializeField] GameObject EnemyCardSprite;
    [SerializeField] Vector2 CardSpawnOffset = new(0, 0);
    [SerializeField] Vector2 CardSpawnSpacing = new(1, 0);

    EnemyBase RefEnemyBase;
    List<CardBase> EnemyDeckInstance = new();
    List<CardBase> EnemyHandReferences = new();
    List<GameObject> SpawnedCardInstances = new();
    Vector2 CardSpawnPosition => (Vector2) transform.position + CardSpawnOffset;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    private void Start()
    {
        RefEnemyBase = GetComponent<EnemyBase>();
        if (RefEnemyBase == null)
        {
            Debug.LogError("EnemyDeckHolder: No EnemyBase component found on this GameObject. Please ensure there is an EnemyBase component attached.");
        }
        NewEnemyInstance();
    }

    public void HandleDeckAndCardUsage()
    {
        // draw cards
        DrawCardsToMax();

        // use the cards
        HandleCardUsageLogic();
    }

    public void RemoveCardFromHand(CardBase card)
    {
        for (int i = 0; i < SpawnedCardInstances.Count; i++)
        {
            if (SpawnedCardInstances[i] == card.gameObject)
            {
                EnemyHandReferences.RemoveAt(i);
                Destroy(SpawnedCardInstances[i]);
                SpawnedCardInstances.RemoveAt(i);
                SpawnEnemyHand();
                return;
            }
        }
        Debug.LogWarning("Attempted to remove a card that is not in the enemy's hand.");
    }

    private void HandleCardUsageLogic()
    {
        // Repeat while we have stamina
        int iterations = 0;
        List<CardBase> playableCards = new();
        foreach (GameObject card in SpawnedCardInstances)
        {
            CardBase refCard = card.GetComponent<CardBase>();
            if (refCard.StaminaCost <= RefEnemyBase.CurrentStamina)
            {
                playableCards.Add(refCard);
            }
        }
        while (RefEnemyBase.CurrentStamina > 0)
        {
            
            // Select a card
            CardBase card = SelectCardToPlay(playableCards);
            // Use that card
            card.UseThisCard(RefEnemyBase.ThisEnemyReference, RefEnemyBase.RefPlayer);
            // Iterations break check
            if (iterations > 100)
            {
                Debug.LogError("HandleCardUsageLogic: Too many iterations. Possible infinite loop.");
                break;
            }
            else
            {
                iterations++;
            }
        }

    }

    private CardBase SelectCardToPlay(List<CardBase> cards)
    {
        CardBase card = null;

        // Take a random card from the hand that can be played with the current stamina
        List<CardBase> playableCards = cards.FindAll(c => c.StaminaCost <= RefEnemyBase.CurrentStamina);
        card = playableCards.Count > 0 ? playableCards[Random.Range(0, playableCards.Count)] : null;
        
        return card;
    }

    private void NewEnemyInstance()
    {
        EnemyDeckInstance.Clear();
        foreach (CardBase card in EnemyDeck)
        {
            EnemyDeckInstance.Add(card);
        }
        EnemyDeckInstance.Shuffle();
        DrawCardsToMax();
    }

    private void DrawCardsToMax()
    {
        int iterations = 0;
        while (EnemyHandReferences.Count < MaxHandSize && EnemyDeckInstance.Count > 0)
        {
            DrawCard();
            if (iterations++ > 100)
            {
                Debug.LogError("DrawCardsToMax: Too many iterations. Possible infinite loop.");
                break;
            }
        }
        SpawnEnemyHand();
    }

    private void DrawCard()
    {
        if (EnemyDeckInstance.Count > 0)
        {
            CardBase drawnCard = EnemyDeckInstance[0];
            EnemyDeckInstance.RemoveAt(0);
            EnemyHandReferences.Add(drawnCard);
        }
        else
        {
            Debug.LogWarning("Enemy deck is empty. Cannot draw more cards.");
        }
    }

    private void SpawnEnemyHand()
    {
        // delete all spawned cards
        foreach (GameObject spawnedCard in SpawnedCardInstances)
        {
            Destroy(spawnedCard);
        }
        SpawnedCardInstances.Clear();

        Vector2 spawnPosition = CardSpawnPosition - (CardSpawnSpacing * (EnemyHandReferences.Count - 1) / 2.0f);
        // for every card in the hand
        for (int i = 0; i < EnemyHandReferences.Count; i++)
        {
            // spawn the current card
            GameObject spawnedCard = Instantiate(EnemyCardSprite, spawnPosition, Quaternion.identity);
            CardBase refCardBase = spawnedCard.GetComponent<CardBase>();
            if (refCardBase != null)
                spawnedCard.GetComponent<CardBase>().SetEnemyCard();
            else
                Debug.LogError("Spawned Enemy card does not have a CardBase component attached.");
            SpawnedCardInstances.Add(spawnedCard);
            spawnPosition += CardSpawnSpacing;
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject card in SpawnedCardInstances) { Destroy(card); }
    }
}
