using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.XR;
using TMPro;

public class CardInspectionScreen : MonoBehaviour
{
    [SerializeField] Vector2 CardSpawnPos = new(0, 0);
    [SerializeField] Vector2 InfusionSpawnPos1 = new(0, 0);
    [SerializeField] Vector2 InfusionSpawnPos2 = new(0, 0);
    [SerializeField] Vector2 InfusionResultPos = new(0, 0);
    [SerializeField] float CardScaleUpFactor = 1.4f;
    [SerializeField] float FusionCardScaleFactor = 0.8f;
    [SerializeField] int CardLayer = 19;
    [SerializeField] TextMeshProUGUI CardTitleText;
    [SerializeField] TextMeshProUGUI CardDescriptionText;
    [SerializeField] TextMeshProUGUI CardQuantityInDeckText;
    [SerializeField] TextMeshProUGUI FusionCard1QuantityText;
    [SerializeField] TextMeshProUGUI FusionCard2QuantityText;
    [SerializeField] GameObject InfusionIcons;
    [SerializeField] GameObject InfusionButtons;
    [SerializeField] GameObject NoInfusionstext;
    HandManager RefHandManager;
    GameObject spawnedCard;
    List<bool> handCardMouseoverFunctionality = new();
    List<GameObject> spawnedFusionCards = new();
    CardFusionRecipe[] CardFusionRecipes;
    int InfusionIndexCount => CardFusionRecipes.Length - 1;
    int InfusionIndex = 0;

    public static bool ScreenEnabled { get; private set; } = false;
    bool SkipCloseMenu = false;

    bool waitForMouseUp = false;
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPos, new Vector3(0.2f, 0.2f, 0));
        Gizmos.DrawWireCube(InfusionSpawnPos1, new Vector3(0.2f, 0.2f, 0));
        Gizmos.DrawWireCube(InfusionSpawnPos2, new Vector3(0.2f, 0.2f, 0));
        Gizmos.DrawWireCube(InfusionResultPos, new Vector3(0.2f, 0.2f, 0));
    }

    // Update is called once per frame
    void LateUpdate()
    {
        
        if (!waitForMouseUp)
        {
            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)) waitForMouseUp = true;
        }
        if (waitForMouseUp && Input.GetMouseButtonDown(0))
        {
            
            StartCoroutine(WaitEndOfFrame());
        }
    }

    public void OpenInspectionMenu(CardBase CardPrefab = null)
    {
        if (CardPrefab == null)
        {
            CardPrefab = CardBehaviorBase.SelectedCard.OriginalPrefab;
        }
        ScreenEnabled = true;
        RefHandManager = FindFirstObjectByType<HandManager>();
        List<CardBase> hand = RefHandManager.Hand;
        foreach (CardBase cardBase in hand)
        {
            handCardMouseoverFunctionality.Add(cardBase.MouseoverFunctionalityEnabled);
            cardBase.MouseoverFunctionalityEnabled = false;
        }
        // Spawn the everything
        spawnedCard = Instantiate(CardPrefab.gameObject, CardSpawnPos, Quaternion.identity);
        spawnedCard.transform.localScale = new(CardScaleUpFactor, CardScaleUpFactor, CardScaleUpFactor);
        CardBase card = spawnedCard.GetComponent<CardBase>();
        card.OriginalPrefab = CardPrefab;
        CardQuantityInDeckText.text = "in deck: "+ HandManager.Instance.GetQuantityOfCardInDeck(CardPrefab).ToString();
        card.MouseoverFunctionalityEnabled = false;
        CardTitleText.text = card.CardName;
        CardDescriptionText.text = card.CardDescription;
        spawnedCard.GetComponent<CardRotate>().WhenRotate = CardRotate.RotateType.RotateOnSpawn;
        // Set the card to be on the right layer
        SpriteRenderer[] renderers = card.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers) renderer.sortingOrder = CardLayer;
        spawnedCard.GetComponentInChildren<Canvas>().sortingOrder = CardLayer + 1;
        GetInfusions(card);
        if (CardFusionRecipes.Length <= 0)
        {
            InfusionIcons.SetActive(false);
            NoInfusionstext.SetActive(true);
        }
        else if (CardFusionRecipes.Length == 1)
        {
            InfusionButtons.SetActive(false);
        }
    }

    public void InfusionButtonLeft()
    {
        SkipCloseMenu = true;
        // show the next infusion
        InfusionIndex = InfusionIndex - 1 < 0 ? InfusionIndexCount : InfusionIndex - 1;
        DestroyFusionCards();
        ShowInfusions(CardFusionRecipes[InfusionIndex]);
    }

    public void InfusionButtonRight()
    {
        SkipCloseMenu = true;
        // show the next infusion
        InfusionIndex = InfusionIndex + 1 > InfusionIndexCount ? 0 : InfusionIndex + 1;
        DestroyFusionCards();
        ShowInfusions(CardFusionRecipes[InfusionIndex]);
    }

    private void GetInfusions(CardBase card)
    {
        CardFusionRecipe[] fusions = card.GetComponents<CardFusionRecipe>();
        CardFusionRecipes = fusions;
        if (fusions.Length > 0)
        {
            ShowInfusions(CardFusionRecipes[0]);
        }
    }

    void ShowInfusions(CardFusionRecipe infusion)
    {
        // instantiate the first item
        SpawnNewInfusionCard(Instantiate(infusion.ThisCard.OriginalPrefab.gameObject, InfusionSpawnPos1, Quaternion.identity));
        // instantiate the second item
        SpawnNewInfusionCard(Instantiate(infusion.GetOtherCard.gameObject, InfusionSpawnPos2, Quaternion.identity));
        // instantiate the final item
        SpawnNewInfusionCard(Instantiate(infusion.GetResultingCard.gameObject, InfusionResultPos, Quaternion.identity));
        // update the texts for tthe corresponding fusion recipe
        FusionCard1QuantityText.text = "x"+ HandManager.Instance.GetQuantityOfCardInDeck(infusion.ThisCard.OriginalPrefab).ToString();
        FusionCard2QuantityText.text = "x"+ HandManager.Instance.GetQuantityOfCardInDeck(infusion.GetOtherCard).ToString();
    }

    private GameObject SpawnNewInfusionCard(GameObject ingredient)
    {
        spawnedFusionCards.Add(ingredient);
        ingredient.transform.localScale = new(FusionCardScaleFactor, FusionCardScaleFactor, FusionCardScaleFactor);
        CardBase card1 = ingredient.GetComponent<CardBase>();
        card1.MouseoverFunctionalityEnabled = false;
        card1.GetComponent<CardRotate>().WhenRotate = CardRotate.RotateType.RotateOnSpawn;
        SpriteRenderer[] renderers = card1.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers) renderer.sortingOrder = CardLayer;
        card1.GetComponentInChildren<Canvas>().sortingOrder = CardLayer + 1;
        return ingredient;
    }

    private void DestroyFusionCards()
    {
        foreach (GameObject obj in spawnedFusionCards)
        {
            Destroy(obj);
        }
    }

    

    IEnumerator WaitEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        if (SkipCloseMenu)
        {
            SkipCloseMenu = false;
            yield break;
        }
        for (int i = 0; i < RefHandManager.Hand.Count; i++)
        {
            CardBase card = RefHandManager.Hand[i];
            card.MouseoverFunctionalityEnabled = handCardMouseoverFunctionality[i];
        }
        Destroy(spawnedCard);
        DestroyFusionCards();
        Destroy(gameObject);
        ScreenEnabled = false;
        foreach (CardBase cardBase in RefHandManager.Hand)
            cardBase.CheckForMouseOverExtend();
    }
}
