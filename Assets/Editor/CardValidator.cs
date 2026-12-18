using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class CardValidator
{
    static List<int> usedIDS = new();
    static List<CardBase> allCards = new();
    static List<CardBase> problematicCards = new();
    static int underscoreSkippedCards = 0;
    static int maxIterations = 1000;

    [MenuItem("Tools/Validate All Cards")]
    public static void ValidateAllCards()
    {
        allCards.Clear();
        usedIDS.Clear();
        problematicCards.Clear();
        underscoreSkippedCards = 0;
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
        Debug.Log($"Total Cards (including templates): {allCards.Count}");
        foreach (CardBase card in allCards)
        {
            AddIDToArray(card);
        }
        foreach (CardBase card in problematicCards)
        {
            CheckProblematicCard(card);
        }
        Debug.Log($"Successfully checked {usedIDS.Count} cards.");
        Debug.Log($"Skipped {underscoreSkippedCards} due to them starting with an underscore!\nInsure no card starts with an underscore that shoudn't be a template!");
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
        else if (usedIDS.Contains(id))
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
