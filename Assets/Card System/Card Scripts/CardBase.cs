using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class CardBase : MonoBehaviour
{
    // This is the base class for all cards in the game.

    // - Extend on mouse over
    // - Basic card data
    //   - Name
    //   - Description
    //   - ID

    [Header("Card Data")]
    [SerializeField] int CardID = -1;
    public int StaminaCost = 1;
    [SerializeField] int RenownCostLow = 5;
    [SerializeField] int RenownCostHigh = 8;
    [SerializeField] TextMeshProUGUI CardTitleText;
    [TextArea] public string CardDescription = "This is the default card description.";
    [SerializeField] Sprite EnemyVersionSprte;


    [Header("vvvv Dont change this stuff unless cardbase vvvv")]

    [Header("Card Visuals")]
    [SerializeField] Vector2 CardExtendDistance = new(0, 0.5f);
    [SerializeField] float CardExtendSpeed = 5f;
    [SerializeField] Color ActivatedColorTint = Color.gray;
    [SerializeField] GameObject CardInspectionMenu;
    [SerializeField] TextMeshProUGUI CardStaminaCostText;
    [SerializeField] float TimeForDoubleClickDiscard = 0.4f;
    public GameObject FusionInHandEffect;
    public GameObject FusionInDeckEffect;
    [ReadOnly] public bool IsCardOnSale = false;

    [Header("Enemy Card Version Stuff")]
    [SerializeField] SpriteRenderer CardFrontRender;
    [SerializeField] float EnemyVersionScaleFactor = 0.31646f;

    public bool IsEnemyCard { get; private set; } = false;
    public bool MouseoverFunctionalityEnabled { get; set; } = true;

    Color baseColor = Color.white;
    public CardBehaviorBase RefCardBehaviorBase { get; private set; }
    SpriteRenderer RefRenderer;
    bool IsThisCardSelected => CardBehaviorBase.SelectedCard == this && CardBehaviorBase.IsAnyCardSelected;
    bool IsPlayerTurn => TurnSystem.CurrentTurn == TurnSystem.TurnState.PlayerTurn;
    float TimeBetweenClicks = 0;

    Vector2 OriginalPos = Vector2.zero;
    Vector2 ExtendedPos = Vector2.zero;
    Vector2 TargetPos = Vector2.zero;
    [HideInInspector] public CardBase OriginalPrefab;
    int RenownCost;
    public string CardName { get; set; } = "Card Name";

    private void Awake()
    {
        if (CardTitleText != null)
        {
            CardName = CardTitleText.text;
        }
    }

    void Start()
    {
        TargetPos = transform.position;
        RefCardBehaviorBase = GetComponent<CardBehaviorBase>();
        if (RefCardBehaviorBase == null)
        {
            Debug.LogError("CardBehaviorBase component is missing on this card. Attach ONE script that derives from this class!");
        }
        RefRenderer = GetComponentInChildren<SpriteRenderer>();
        if (RefRenderer == null)
        {
            Debug.LogError("SpriteRenderer component is missing on this card. Attach a SpriteRenderer to the card or its children!");
        }
        else
        {
            baseColor = RefRenderer.color;
        }
        OriginalPos = transform.position;
        ExtendedPos = (Vector2)transform.position + CardExtendDistance;
        if (RenownCostLow > RenownCostHigh)
        {
            Debug.LogWarning($"Card {name} has RenownCostLow greater than RenownCostHigh. This may cause unexpected behavior.");
        }
        if (CardStaminaCostText != null)
            CardStaminaCostText.text = StaminaCost.ToString();
        //if (CardName == "Card Name") Debug.LogWarning($"{gameObject.name} has the default name! Change it in Cardbase -> Card Name!");
        //if (CardDescription == "This is the default card description.") Debug.LogWarning($"{gameObject.name} has the default description! Change it in Cardbase -> Card Description!");
        
    }

    public int GetCardID()
    {
        return CardID;
    }

    /// <summary>
    /// Simply uses this card's behavior script to execute the card's effect.
    /// </summary>
    public void UseThisCard(TargettableScriptableObj Caster, TargettableScriptableObj Target)
    {
        if (RefCardBehaviorBase == null)
        {
            RefCardBehaviorBase = GetComponent<CardBehaviorBase>();
        }
        RefCardBehaviorBase.TryUseCard(Caster, Target); 
    }

    private void Update()
    {
        // if the card is selected and the mouse is clicked off it
        // unselect this card
        if (IsThisCardSelected && Input.GetMouseButtonDown(0))
        {
            // Do nothing if the player is currently inspecting a card
            if (!CardInspectionScreen.ScreenEnabled)
            {
                // Check if the mouse is over this card
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D cardCollider = GetComponent<Collider2D>();
                if (cardCollider != null && !cardCollider.OverlapPoint(mousePos))
                {
                    // Deselect this card
                    RefCardBehaviorBase.DeselectSelectedCard();
                }
            }
        }
        if (IsCardOnSale && Input.GetMouseButtonDown(1))
        {
            if (!CardInspectionScreen.ScreenEnabled) 
            {
                // Check if the mouse is over this card
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D cardCollider = GetComponent<Collider2D>();
                if (cardCollider != null && cardCollider.OverlapPoint(mousePos))
                {
                    // Deselect this card
                    InspectThisCard();
                }
            }
        }
    }

    private void FixedUpdate()
    {
        // Smoothly move the card to the target position
        transform.position = Vector2.Lerp(transform.position, TargetPos, Time.fixedDeltaTime * CardExtendSpeed);
        TimeBetweenClicks -= Time.fixedDeltaTime;
    }

    private void OnMouseEnter()
    {
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        if (IsPlayerTurn)
        {
            // Extend the card on mouse over
            ExtendThisCard();
        }
    }

    private void OnMouseExit()
    {
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        // Retract the card when the mouse exits
        if (!IsThisCardSelected)
            RetractThisCard();
    }

    // LMB only
    private void OnMouseDown()
    {
        if (IsCardOnSale && !CardInspectionScreen.ScreenEnabled)
        {
            FindFirstObjectByType<RoomClearScreenBehavior>().TryBuyCard(RenownCost, this);
        }
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        // Select the card when clicked
        ThisCardClicked();
    }

    private void OnMouseOver()
    {
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        // Right click check
        if (Input.GetMouseButtonDown(1) && IsPlayerTurn)
        {
            InspectThisCard();
        }
    }


    /// <summary>
    /// When the player clicks down on this card
    /// Warning: this can enable or disable the card selection state
    /// </summary>
    void ThisCardClicked()
    {
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        if (IsPlayerTurn)
        {
            // if the card is already selected, inspect it
            if (CardBehaviorBase.SelectedCard == this)
            {
                if (TimeBetweenClicks > 0)
                    DiscardThisCard();
                else
                    CardBehaviorBase.DeselectAllCards();
            }
            // otherwise, select it
            else
            {
                RefRenderer.color *= ActivatedColorTint;
                TimeBetweenClicks = TimeForDoubleClickDiscard;
                // Insure this function is the *last* thing ran
                RefCardBehaviorBase.SelectCard();
            }
        }
    }

    void DiscardThisCard()
    {
        // Discard this card from the player's hand
        HandManager refHandmanager = FindFirstObjectByType<HandManager>();
        if (refHandmanager != null)
        {
            refHandmanager.DiscardCard(this);
            CardBehaviorBase.DeselectAllCards();
        }
        else
        {
            Debug.LogError("HandManager not found in the scene. Please ensure there is a HandManager present.");
        }
    }

    /// <summary>
    /// Deselects this card and removes the activated color tint from its renderer.
    /// </summary>
    public void DeselectThisCard()
    {
        if (IsEnemyCard || !MouseoverFunctionalityEnabled)
        {
            // Do nothing if this is an enemy card
            return;
        }
        RefRenderer.color = baseColor;
        // Reset the card's position to its original position if the mouse is not over it
        if (Physics2D.OverlapPoint(Camera.main.ScreenToWorldPoint(Input.mousePosition)) != GetComponent<Collider2D>())
        {
            TargetPos = OriginalPos;
        }
    }

    /// <summary>
    /// Sets this card as an enemy card
    /// This cannot be undone
    /// </summary>
    public void SetEnemyCard()
    {
        IsEnemyCard = true;
        CardFrontRender.sprite = EnemyVersionSprte;
        transform.localScale = Vector3.one * EnemyVersionScaleFactor;
        Destroy(GetComponentInChildren<Canvas>().gameObject);
    }

    public int GetRenownCost(bool Rerandomize = false)
    {
        if (Rerandomize) RenownCost = Random.Range(RenownCostLow, RenownCostHigh + 1);
        //                                 ^^^^^^^^^^^^^^^^ max exclusive
        return RenownCost;
    }

    public void CheckForMouseOverExtend()
    {
        if (!MouseoverFunctionalityEnabled) return;
        // Check if the mouse is over this card
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D cardCollider = GetComponent<Collider2D>();
        if ((cardCollider != null && cardCollider.OverlapPoint(mousePos)) || IsThisCardSelected)
        {
            // Extend this card
            ExtendThisCard();
        }
        else
        {
            RetractThisCard();
        }
    }

    private void ExtendThisCard()
    {
        TargetPos = ExtendedPos;
    }

    private void InspectThisCard()
    {
        CardInspectionScreen c = Instantiate(CardInspectionMenu, Vector2.zero, Quaternion.identity).GetComponent<CardInspectionScreen>();
        c.OpenInspectionMenu(OriginalPrefab);
    }

    private void RetractThisCard()
    {
        TargetPos = OriginalPos;
    }
}
