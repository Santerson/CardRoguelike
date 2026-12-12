using UnityEngine;

public class CardBase : MonoBehaviour
{
    // This is the base class for all cards in the game.

    // - Extend on mouse over
    // - Basic card data
    //   - Name
    //   - Description
    //   - ID

    [Header("Card Data")]
    [SerializeField] string CardName = "Card Name";
    [SerializeField] string CardDescription = "Card Description";
    [SerializeField] int CardID = -1;

    [Header("Card Visuals")]
    [SerializeField] Vector2 CardExtendDistance = new(0, 0.5f);
    [SerializeField] float CardExtendSpeed = 5f;

    CardBehaviorBase RefCardBehaviorBase;

    Vector2 TargetPos = Vector2.zero;
    void Start()
    {
        TargetPos = transform.position;
        RefCardBehaviorBase = GetComponent<CardBehaviorBase>();
        if (RefCardBehaviorBase == null)
        {
            Debug.LogError("CardBehaviorBase component is missing on this card. Attach ONE script that derives from this class!");
        }
    }

    private void FixedUpdate()
    {
        // Smoothly move the card to the target position
        transform.position = Vector2.Lerp(transform.position, TargetPos, Time.fixedDeltaTime * CardExtendSpeed);
    }

    private void OnMouseEnter()
    {
        // Extend the card on mouse over
        TargetPos += CardExtendDistance;
    }

    private void OnMouseExit()
    {
        // Retract the card when the mouse exits
        // if (!RefCardBehaviorBase.IsThisCardSelected)
        TargetPos -= CardExtendDistance;
    }

    private void OnMouseDown()
    {
        // Select the card when clicked
        RefCardBehaviorBase.SelectCard();
    }

    public int GetCardID()
    {
        return CardID;
    }
}
