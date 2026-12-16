using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEditor;

public class RoomClearScreenBehavior : MonoBehaviour
{
    [Header("Card Spawn Options")]
    [SerializeField] List<Vector2> CardSpawnLocations = new();

    [Header("Card Data")]
    [SerializeField] List<CardBase> Cards = new();
    [SerializeField] List<TextMeshProUGUI> CardRenownCostTexts = new();
    [SerializeField] float TimeBetweenCardReveals = 0.5f;

    [Header("Healing")]
    [SerializeField] Button HealButton;
    [SerializeField] int HealCost = 10;
    [SerializeField] int HealCostIncrement = 10;
    [SerializeField] TextMeshProUGUI HealText;
    static int numberOfHeals = 0;
    int thisHealcost = 0;

    [Header("References")]
    [SerializeField] TextMeshProUGUI RenownGainText;

    List<GameObject> SpawnedCardInstances = new();
    RenownManager refRenownManager;
    HealthManager refHealthManager;
    List<int> renownCosts = new();

    private void Start()
    {
        refRenownManager = FindFirstObjectByType<RenownManager>();
        if (refRenownManager == null)
        {
            Debug.LogError("RoomClearScreenBehavior: No RenownManager found in the scene. Please ensure there is a RenownManager in the scene.");
        }
        refHealthManager = FindFirstObjectByType<HealthManager>();
        if ( refHealthManager == null)
        {
            Debug.LogError("RoomClearScreenBehavior: No HealthManager found in the scene. Please ensure there is a HealthManager in the scene.");
        }
        thisHealcost = HealCost + (HealCostIncrement * numberOfHeals);
        HealText.text = "Heal 20% (" + Mathf.Floor(refHealthManager.GetMaxHealth() / 5) + ") - " + thisHealcost + " Renown";
        // Add renown
        RenownGainText.text = "+" + refRenownManager.IncrementRenown().ToString() + " Renown";
        // Go to every existing card (the ones in the hand) and disable their mouseover functionality
        foreach (CardBase card in FindObjectsByType<CardBase>(FindObjectsSortMode.None))
        {
            card.MouseoverFunctionalityEnabled = false;
        }
        // Spawn cards
        SpawnCards();
    }

    private void OnDrawGizmos()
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
            cardRotate.WhenRotate = CardRotate.RotateType.RotateOnFunctionCall;
            // Set it's spriterenderer so that it's on the right layer
            SpriteRenderer[] cardRenderers = cardInstance.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer renderer in cardRenderers) renderer.sortingOrder = 17;
            Canvas canvas = cardInstance.GetComponentInChildren<Canvas>();
            canvas.sortingOrder = 18;
            // Get the spawned card's CardBase component to set the renown cost
            CardBase cardData = cardInstance.GetComponent<CardBase>();
            cardData.OriginalPrefab = selectedCard.gameObject.GetComponent<CardBase>();
            cardData.IsCardOnSale = true;
            cardData.MouseoverFunctionalityEnabled = false;
            int renownCost = cardData.GetRenownCost(true);
            renownCosts.Add(renownCost);
            SpawnedCardInstances.Add(cardInstance);
        }
        StartCoroutine(RevealOverTime());
    }

    public void SpawnNextRoom()
    {
        if (CardInspectionScreen.ScreenEnabled) return;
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

    public void TryHealPlayer()
    {
        if (CardInspectionScreen.ScreenEnabled) return;
        if (refRenownManager.CanBuy(thisHealcost))
        {
            refRenownManager.RemoveRenown(thisHealcost);
            refHealthManager.Heal(refHealthManager.GetMaxHealth() / 5);
            numberOfHeals++;
            thisHealcost = HealCost + (HealCostIncrement * numberOfHeals);
            HealText.text = "Heal 20% (" + Mathf.Floor(refHealthManager.CurrentHealth / 5) + ") - " + thisHealcost + " Renown";
            Destroy(HealButton.gameObject);
        }
        else
        {
            Debug.Log("Not enough renown to heal.");
        }
    }

    private IEnumerator RevealOverTime()
    {
        for (int i = 0; i < SpawnedCardInstances.Count; ++i)
        {
            CardRotate cardRotate = SpawnedCardInstances[i].GetComponent<CardRotate>();
            cardRotate.WhenRotate = CardRotate.RotateType.RotateOnFunctionCall;
            cardRotate.StartRotate();
            CardRenownCostTexts[i].text = renownCosts[i].ToString() + " Renown";
            yield return new WaitForSeconds(TimeBetweenCardReveals);
        }
    }

    public void TryBuyCard(int renownCost, CardBase card)
    {
        if (refRenownManager.CanBuy(renownCost))
        {
            refRenownManager.RemoveRenown(renownCost);
            HandManager refHandManager = FindFirstObjectByType<HandManager>();
            if (refHandManager != null)
            {
                refHandManager.AddCardToDeck(card.OriginalPrefab);
                // delete the card you just bought
                for (int i = 0; i < SpawnedCardInstances.Count; i++)
                {
                    GameObject spawnedCard = SpawnedCardInstances[i];
                    if (spawnedCard == null) continue; // skip if the card has already been bought
                    CardBase cardData = spawnedCard.GetComponent<CardBase>();
                    if (cardData == card)
                    {
                        Destroy(spawnedCard);
                        Destroy(CardRenownCostTexts[i].gameObject);
                        break;
                    }
                }
            }
            else
            {
                Debug.LogError("HandManager not found in the scene. Cannot add card to hand.");
            }
        }
        else
        {
            Debug.Log("Not enough renown to buy this card.");
        }
    }
}
