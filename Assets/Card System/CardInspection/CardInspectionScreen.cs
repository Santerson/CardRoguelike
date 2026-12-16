using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.XR;
using TMPro;

public class CardInspectionScreen : MonoBehaviour
{
    [SerializeField] Vector2 CardSpawnPos = new(0, 0);
    [SerializeField] float CardScaleUpFactor = 1.4f;
    [SerializeField] int CardLayer = 19;
    [SerializeField] TextMeshProUGUI CardTitleText;
    [SerializeField] TextMeshProUGUI CardDescriptionText;
    HandManager RefHandManager;
    GameObject spawnedCard;
    List<bool> handCardMouseoverFunctionality = new();
    public static bool ScreenEnabled { get; private set; } = false;


    bool waitForMouseUp = false;
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPos, new Vector3(0.2f, 0.2f, 0));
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
        card.MouseoverFunctionalityEnabled = false;
        CardTitleText.text = card.CardName;
        CardDescriptionText.text = card.CardDescription;
        spawnedCard.GetComponent<CardRotate>().WhenRotate = CardRotate.RotateType.RotateOnSpawn;
        // Set the card to be on the right layer
        SpriteRenderer[] renderers = card.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers) renderer.sortingOrder = CardLayer;
        spawnedCard.GetComponentInChildren<Canvas>().sortingOrder = CardLayer + 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (!waitForMouseUp)
        {
            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)) waitForMouseUp = true;
        }
        if (waitForMouseUp && Input.GetMouseButtonDown(0))
        {
            for (int i = 0; i < RefHandManager.Hand.Count; i++)
            {
                CardBase card = RefHandManager.Hand[i];
                card.MouseoverFunctionalityEnabled = handCardMouseoverFunctionality[i];
            }
            StartCoroutine(WaitEndOfFrame());
        }
    }

    IEnumerator WaitEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        Destroy(spawnedCard);
        Destroy(gameObject);
        ScreenEnabled = false;
        foreach (CardBase cardBase in RefHandManager.Hand)
            cardBase.CheckForMouseOverExtend();
    }
}
