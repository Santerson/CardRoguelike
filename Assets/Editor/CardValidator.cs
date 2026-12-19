using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class CardValidator
{
    #pragma warning disable IDE0044
    static List<int> usedIDS = new();
    static List<CardBase> allCards = new();
    static List<CardBase> problematicCards = new();
    static List<CardBase> cardsWithFusions = new();
    static int underscoreSkippedCards = 0;
    static int maxIterations = 1000;
    static int fusionFailures = 0;
    static float totalFusions = 0;
    #pragma warning restore IDE0044

    [MenuItem("Tools/Validate All Cards")]
    public static void ValidateAllCards()
    {
        allCards.Clear();
        usedIDS.Clear();
        problematicCards.Clear();
        cardsWithFusions.Clear();
        underscoreSkippedCards = 0;
        totalFusions = 0;
        fusionFailures = 0;
        // Get every asset of type prefab
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            // Get their paths
            string path = AssetDatabase.GUIDToAssetPath(guid);
            // Get their gameobject component
            GameObject obj = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (obj == null) continue;
            CardBase[] cards = obj.GetComponentsInChildren<CardBase>();

            foreach (CardBase card in cards)
            {
                // Debug.Log($"Found card {card.gameObject.name}");
                // validate this card
                allCards.Add(card);
            }
        }
        // ID integrity check
        Debug.Log($"Total Cards (including templates): {allCards.Count}");
        Debug.Log($"Checking cards for ID integrity");
        foreach (CardBase card in allCards)
        {
            AddIDToArray(card);
        }
        foreach (CardBase card in problematicCards)
        {
            CheckProblematicCard(card);
        }
        Debug.Log($"Successfully checked {usedIDS.Count} cards for ID integrity and found {problematicCards.Count} violations.");
        Debug.Log($"Skipped {underscoreSkippedCards} cards for ID check due to them starting with an underscore!\nInsure no card starts with an underscore that shoudn't be a template!");

        // Card Fusion integrity check
        Debug.Log($"Checking cards for Fusion Integrity");
        // get every card with fusions
        foreach (CardBase card in allCards)
        {
            FindCardFusions(card);
        }
        foreach (CardBase card in cardsWithFusions)
        {
            CheckAllFusionFormulasForCard(card);
        }
        Debug.Log($"Found {cardsWithFusions.Count} cards with fusions, and a total of {(int)totalFusions} fusions.");
        Debug.Log($"Successfully checked fusions and found {fusionFailures} violations");
        Debug.Log("Successfully checked the integrity of cards\nNote: if things seem off, try restarting unity. Unity is kinda wierd like that sometimes :/");
    }

    private static void CheckAllFusionFormulasForCard(CardBase card)
    {
        // Get the cardfusions on the card
        CardFusionRecipe[] cardfusions = card.GetComponents<CardFusionRecipe>();
        // For every card fusions
        foreach (CardFusionRecipe cardfusion in cardfusions)
        {
            totalFusions += 0.5f;
            // get the other card
            if (cardfusion.GetOtherCard == null)
            {
                Debug.LogWarning($"(one of) {card.gameObject.name}'s fusions are missing the other card in it's fusion formula!");
                fusionFailures++;
                continue;
            }
            // get the other fusion formula back to this card
            CardBase otherCard = cardfusion.GetOtherCard;
            CardFusionRecipe[] otherFusionRecipes = otherCard.GetComponents<CardFusionRecipe>();
            CardFusionRecipe otherToThisRecipe = null;
            foreach (CardFusionRecipe otherfusionrecipe in otherFusionRecipes)
            {
                if (otherfusionrecipe.GetOtherCard == card)
                {
                    otherToThisRecipe = otherfusionrecipe;
                    break;
                }
            }
            if (otherToThisRecipe == null)
            {
                Debug.LogWarning($"{card.gameObject.name}'s fusion with {otherCard.gameObject.name} does not have a fusion with the same card!\n" +
                    $"This is likely because their \"other card\"s are not the same!");
                fusionFailures++;
                continue;
            }
            // check if both of those fusion formulas make the same card
            CardBase thisResultingCard = cardfusion.GetResultingCard;
            CardBase otherResultingCard = otherToThisRecipe.GetResultingCard;
            if (thisResultingCard == null)
            {
                
                Debug.LogWarning($"{card.gameObject.name} has a fusion with {otherCard.gameObject.name} that is lacking an output! Insure that it has an output!\n" +
                    $"NOTE: {otherCard.gameObject.name} has this fusion formula result in {(otherResultingCard == null ? "(also null)" : otherResultingCard.gameObject.name) }");
                fusionFailures++;
                continue;
            }
            if (otherResultingCard == null) continue; // this will throw a warning when we get to this card
            if (otherResultingCard != thisResultingCard)
            {
                Debug.LogWarning($"The fusion between {card.gameObject.name} and {otherCard.gameObject.name} result in different cards!" +
                    $"Insure that both fusions result in the same card!");
                fusionFailures++;
            }
            // Successful fusion!
        }
    }

    private static void FindCardFusions(CardBase card)
    {
        CardFusionRecipe[] cardfusions = card.GetComponents<CardFusionRecipe>();
        if (cardfusions.Count() > 0)
        {
            cardsWithFusions.Add(card);
        }
    }

    private static void AddIDToArray(CardBase card)
    {
        // Get an array of every id
        int id = card.GetCardID();
        if (id == -1)
        {
            string cardName = card.gameObject.name;
            string firstChar = cardName.Substring(0, 1);
            // Pass cards that start with an underscore
            if (firstChar == "_")
            {
                underscoreSkippedCards++;
                return;
            }
            else
            {
                problematicCards.Add(card);
            }
        }
        else if (usedIDS.Contains(id) || id == -1)
        {
            problematicCards.Add(card);
        }
        else
        {
            usedIDS.Add(id);
        }
        if (card.CardDescription == "This is the default card description.")
        {
            Debug.LogWarning($"Card {card.gameObject.name} has the default description. Change it at:\n{AssetDatabase.GetAssetPath(card.gameObject)} -> Card Base (script) -> Card Description");
        }
    }

    private static void CheckProblematicCard(CardBase card)
    {
        int iterations = 0;
        int i = 0;
        while (iterations < maxIterations)
        {
            if (!usedIDS.Contains(i))
            {
                usedIDS.Add(i);
                Debug.LogWarning($"Found a duplicate ID. Should change card id for {card.gameObject.name} to {i},\nfound at {AssetDatabase.GetAssetPath(card.gameObject)} -> Card Base -> Card ID");
                break;
            }
            i++;
            iterations++;
            if (iterations >= maxIterations)
            {
                Debug.LogError("Broke out of ProblematicCardCheck due to too many iterations! This is either an infinite loop or that you have over 1000 cards.\nIf over 1000 cards exist, increase the number in the script.");
                break;
            }
        }
    }
}
