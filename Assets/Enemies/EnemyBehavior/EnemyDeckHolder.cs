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

    List<CardBase> EnemyDeckInstance = new();
    List<CardBase> EnemyHand = new();
    List<GameObject> SpawnedCardInstances = new();
    Vector2 CardSpawnPosition => (Vector2) transform.position + CardSpawnOffset;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    private void Start()
    {
        NewEnemyInstance();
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
        while (EnemyHand.Count < MaxHandSize && EnemyDeckInstance.Count > 0)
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
            EnemyHand.Add(drawnCard);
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

        Vector2 spawnPosition = CardSpawnPosition - (CardSpawnSpacing * (EnemyHand.Count - 1) / 2.0f);
        // for every card in the hand
        for (int i = 0; i < EnemyHand.Count; i++)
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
}
