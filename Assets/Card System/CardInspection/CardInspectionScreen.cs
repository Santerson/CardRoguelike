using UnityEngine;

public class CardInspectionScreen : MonoBehaviour
{
    [SerializeField] Vector2 CardSpawnPos = new(0, 0);
    [SerializeField] float CardScaleUpFactor = 1.4f;
    [SerializeField] int CardLayer = 19;
    CardBase selectedCard;
    GameObject spawnedCard;


    bool waitForMouseUp = false;
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(CardSpawnPos, new Vector3(0.2f, 0.2f, 0));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Spawn the everything
        selectedCard = CardBehaviorBase.SelectedCard;
        spawnedCard = Instantiate(selectedCard.OriginalPrefab.gameObject, CardSpawnPos, Quaternion.identity);
        spawnedCard.transform.localScale = new(CardScaleUpFactor, CardScaleUpFactor, CardScaleUpFactor);
        CardBase card = spawnedCard.GetComponent<CardBase>();
        card.MouseoverFunctionalityEnabled = false;
        spawnedCard.GetComponent<CardRotate>().WhenRotate = CardRotate.RotateType.RotateOnSpawn;
        // Set the card to be on the right layer
        SpriteRenderer[] renderers = card.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers) renderer.sortingOrder = CardLayer;
        spawnedCard.GetComponentInChildren<Canvas>().sortingOrder = CardLayer;
    }

    // Update is called once per frame
    void Update()
    {
        if (!waitForMouseUp)
        {
            if (Input.GetMouseButtonUp(0)) waitForMouseUp = true;
        }
        if (waitForMouseUp && Input.GetMouseButtonDown(0))
        {
            Destroy(spawnedCard);
            Destroy(gameObject);
        }
    }
}
