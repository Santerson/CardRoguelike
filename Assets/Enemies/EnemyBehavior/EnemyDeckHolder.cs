using UnityEngine;
using System.Collections.Generic;
using System.Collections;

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
    SpriteRenderer refRenderer;
    List<CardBase> EnemyDeckInstance = new();
    List<CardBase> EnemyHandReferences = new();
    List<GameObject> SpawnedCardInstances = new();
    Vector2 CardSpawnPosition => (Vector2) transform.position + CardSpawnOffset;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    private void Awake()
    {
        refRenderer = GetComponentInChildren<SpriteRenderer>();
        if (refRenderer == null)
        {
            Debug.LogError("EnemyDeckHolder: no spriterenderers");
        }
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

    public void HandleDeckAndCardUsage(float timeBetweenTurns)
    {
        // use the cards
        StartCoroutine(HandleCardUsageLogic(timeBetweenTurns));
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

    public void DrawCardsToMax()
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

    private IEnumerator HandleCardUsageLogic(float timeBetweenTurns)
    {
        // Repeat while we have stamina
        int iterations = 0;
        while (RefEnemyBase.CurrentStamina > 0)
        {
            List<CardBase> playableCards = new();
            foreach (GameObject c in SpawnedCardInstances)
            {
                CardBase refCard = c.GetComponent<CardBase>();
                if (refCard.StaminaCost <= RefEnemyBase.CurrentStamina)
                {
                    playableCards.Add(refCard);
                }
            }
            if (playableCards.Count == 0)
            {
                RefEnemyBase.FinishedTurn = true;
                Debug.Log("Enemy has no playable cards with current stamina.");
                yield break;
            }

            // Select a card
            CardBase card = SelectCardToPlay(playableCards);
            // Use that card
            UseCardOnTarget(card);
            yield return new WaitForSeconds(timeBetweenTurns);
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
        RefEnemyBase.FinishedTurn = true;
    }

    private void UseCardOnTarget(CardBase card)
    {
        CardBehaviorBase.CardTarget target = card.RefCardBehaviorBase.GetCardTarget;
        switch (target)
        {
            case CardBehaviorBase.CardTarget.Enemy:
                card.UseThisCard(RefEnemyBase.ThisEnemyReference, RefEnemyBase.RefPlayer);
                break;
            case CardBehaviorBase.CardTarget.Self:
                card.UseThisCard(RefEnemyBase.ThisEnemyReference, RefEnemyBase.ThisEnemyReference);
                break;
            case CardBehaviorBase.CardTarget.AOE:
                card.UseThisCard(RefEnemyBase.ThisEnemyReference, RefEnemyBase.RefPlayer);
                break;
            default:
                Debug.LogWarning("This card has no target (or not a recognized target). Aborting!");
                break;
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
        int layer = refRenderer.sortingOrder;
        // for every card in the hand
        for (int i = 0; i < EnemyHandReferences.Count; i++)
        {
            // get the current card prefab
            CardBase cardPrefab = EnemyHandReferences[i];
            GameObject spawnedCard = Instantiate(cardPrefab.gameObject, spawnPosition, Quaternion.identity);
            CardBase refCardBase = spawnedCard.GetComponent<CardBase>();
            if (refCardBase != null)
                spawnedCard.GetComponent<CardBase>().SetEnemyCard();
            else
                Debug.LogError("Spawned Enemy card does not have a CardBase component attached.");
            SpawnedCardInstances.Add(spawnedCard);
            spawnPosition += CardSpawnSpacing;
            SpriteRenderer[] refRenderer = spawnedCard.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in refRenderer) spriteRenderer.sortingOrder = layer + i;
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject card in SpawnedCardInstances) { Destroy(card); }
    }
}
