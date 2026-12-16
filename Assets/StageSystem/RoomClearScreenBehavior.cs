using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class RoomClearScreenBehavior : MonoBehaviour
{
    [Header("Card Spawn Options")]
    [SerializeField] List<Vector2> CardSpawnLocations = new();
    [SerializeField] CardRotate.RotateType CardRotationType = CardRotate.RotateType.RotateOnMouseOver;

    [Header("Card Data")]
    [SerializeField] List<CardBase> Cards = new();

    [Header("References")]
    [SerializeField] TextMeshProUGUI RenownGainText;

    List<GameObject> SpawnedCardInstances = new();

    private void Start()
    {
        // Add renown
        RenownGainText.text = "+" + FindFirstObjectByType<RenownManager>().IncrementRenown().ToString() + " Renown";
        // Spawn cards
        SpawnCards();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        foreach (Vector2 spawnLocation in CardSpawnLocations)
        {
            Gizmos.DrawWireCube(spawnLocation, new Vector3(0.2f, 0.2f, 0));
        }
    }

    private void SpawnCards()
    {
        for (int i = 0; i < CardSpawnLocations.Count; ++i)
        {
            if (i >= Cards.Count)
            {
                Debug.LogWarning("Not enough cards to spawn for the given spawn locations.");
                break;
            }
            CardBase selectedCard = Cards[Random.Range(0, Cards.Count-1)];
            // Spawn the card with the reference to the asset
            GameObject cardInstance = Instantiate(selectedCard.gameObject, CardSpawnLocations[i], Quaternion.identity);
            // Get the spawned card's CardRotate's component <- this is necessary
            CardRotate cardRotate = cardInstance.GetComponent<CardRotate>();
            cardRotate.WhenRotate = CardRotationType;
            // Set it's spriterenderer so that it's on the right layer
            SpriteRenderer[] cardRenderers = cardInstance.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer renderer in cardRenderers) renderer.sortingOrder = 17;
            Canvas canvas = cardInstance.GetComponentInChildren<Canvas>();
            canvas.sortingOrder = 18;
            // Get the spawned card's CardBase component to set the renown cost
            CardBase cardData = cardInstance.GetComponent<CardBase>();
            cardData.MouseoverFunctionalityEnabled = false;
            int renownCost = cardData.GetRenownCost();

            SpawnedCardInstances.Add(cardInstance);
        }
    }

    public void SpawnNextRoom()
    {
        // Tell enemyspawner to spawn the next room
        TurnSystem refTurnSystem = FindFirstObjectByType<TurnSystem>();
        if (refTurnSystem != null)
        {
            refTurnSystem.StartNewCombat();
        }
        else
        {
            Debug.LogError("TurnSystem not found in the scene. Cannot spawn next room.");
        }
        // Delete this
        foreach (GameObject spawnedCard in SpawnedCardInstances)
        {
            if (spawnedCard != null)
                Destroy(spawnedCard);
        }
        Destroy(gameObject);
    }
}
