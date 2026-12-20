using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TurnSystem : MonoBehaviour
{
    [Header("Turn Button Colors")]
    [SerializeField] Color MouseOverTint = Color.gray;
    [SerializeField] Color OutOfStaminaColor = Color.green;
    [SerializeField] Color EnemyTurncolor = Color.red;

    [Header("References")]
    [SerializeField] GameObject StageClearScreenPrefab;

    [Header("Popups")]
    [SerializeField] GameObject EnemyTurnPopupPrefab;
    [SerializeField] GameObject PlayerTurnPopupPrefab;
    [SerializeField] Vector2 PopupSpawnPos;
    [SerializeField] float PopupFadeTime;
    [SerializeField] float PopupUptime;
    
    [Header("Debug Settings")]
    [SerializeField] bool EnableLogs = false;

    private Color CurrentPlayerTurnButtonColor => refStaminaManager.CurrentStamina > 0 ? BaseButtonColor : OutOfStaminaColor;
    private Color BaseButtonColor;
    SpriteRenderer RefRenderer;
    HandManager RefHandManager;
    EnemyTurnManager RefEnemyTurnManager;
    EnemySpawner RefEnemySpawner;

    public static TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;
    public enum TurnState
    {
        PlayerTurn,
        EnemyTurn
    }

    public static int EnemiesAlive = 0;
    StaminaManager refStaminaManager;

    /// <summary>
    /// initializes variables
    /// </summary>
    private void Start()
    {
        refStaminaManager = FindFirstObjectByType<StaminaManager>();
        if (refStaminaManager == null)
        {
            Debug.LogError("TurnSystem: No StaminaManager found in the scene. Please ensure there is a StaminaManager in the scene.");
        }
        RefRenderer = GetComponentInChildren<SpriteRenderer>();
        if (RefRenderer == null)
        {
            Debug.LogError("TurnSystem: No SpriteRenderer found in the children of this GameObject. Please ensure there is a SpriteRenderer in the children.");
        }
        else
        {
            BaseButtonColor = RefRenderer.color;
        }
        RefHandManager = FindFirstObjectByType<HandManager>();
        if (RefHandManager == null)
        {
            Debug.LogError("TurnSystem: No HandManager found in the scene. Please ensure there is a HandManager in the scene.");
        }
        RefEnemyTurnManager = FindFirstObjectByType<EnemyTurnManager>();
        if (RefEnemyTurnManager == null)
        {
            Debug.LogError("TurnSystem: No EnemyTurnManager found in the scene. Please ensure there is an EnemyTurnManager in the scene.");
        }
        RefEnemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (RefEnemySpawner == null)
        {
            Debug.LogError("TurnSystem: No EnemySpawner found in the scene. Please ensure there is an EnemySpawner in the scene.");
        }
        StartNewCombat();
    }

    public void UpdatePlayerTurnButtonColor()
    {
        RefRenderer.color = CurrentPlayerTurnButtonColor;
    }

    private void Update()
    {
        if (EnemiesAlive == 0)
        {
            RefRenderer.color = OutOfStaminaColor;
        }
    }

    /// <summary>
    /// Swaps the turn between player and enemy
    /// </summary>
    public void EndCurrentTurn()
    {
        if (CardInspectionScreen.ScreenEnabled) return;
        // Override here if no enemies are left alive
        if (FindObjectsByType<EnemyBase>(FindObjectsSortMode.InstanceID).Length == 0)
        {
            if (EnableLogs) Debug.Log("win");
            Instantiate(StageClearScreenPrefab, Vector2.zero, Quaternion.identity);
            return;
        }
        // Swap the turn state
        if (CurrentTurn == TurnState.PlayerTurn)
        {
            StartEnemyTurn();
        }
        else
        {
            StartPlayerTurn();
        }
    }

    public void StartNewCombat()
    {
        if (EnableLogs) Debug.Log("TurnSystem: New Combat Started");
        // Make a new room of enemies
        if (RefEnemySpawner != null)
        {
            RefEnemySpawner.CreateNewRoom();
        }
        else
        {
            Debug.LogError("No EnemySpawner found in the scene.");
        }
        // Reset the player's hand and stamina
        RefHandManager.NewBattleHandInstance();
        refStaminaManager.ResetStamina();
        // Set it to the player's turn
        StartPlayerTurn(true);
    }

    private void StartEnemyTurn()
    {
        if (EnableLogs) Debug.Log("TurnSystem: Enemy Turn Started");
        StartCoroutine(SpawnPopupForTurn(EnemyTurnPopupPrefab, _StartEnemyTurnLogic));
        CardBehaviorBase.DeselectAllCards();
        CurrentTurn = TurnState.EnemyTurn;
        RefRenderer.color = EnemyTurncolor;
        
    }

    private void StartPlayerTurn(bool firstTurn = false)
    {
        if (EnableLogs) Debug.Log("TurnSystem: Player Turn Started");
        StartCoroutine(SpawnPopupForTurn(PlayerTurnPopupPrefab));
        refStaminaManager.RecoverStamina();
        RefEnemyTurnManager.RecoverEnemyStamina();
        CurrentTurn = TurnState.PlayerTurn;
        // All entities draw cards
        RefHandManager.DrawCardsToMax();
        RefEnemyTurnManager.MakeEnemiesDraw();
        // Player turn
        RefRenderer.color = CurrentPlayerTurnButtonColor;
    }

    private IEnumerator SpawnPopupForTurn(GameObject obj, Action onEndCall = null)
    {
        GameObject spawnedObj = Instantiate(obj, PopupSpawnPos, Quaternion.identity);
        SpriteRenderer[] renderers = spawnedObj.GetComponentsInChildren<SpriteRenderer>();
        TextMeshProUGUI PopupText = spawnedObj.GetComponentInChildren<TextMeshProUGUI>();
        _PopupTextAlphaChange(renderers, PopupText, 0);
        float timePassed = 0;

        // Make the text fadein over time
        while (timePassed < PopupFadeTime)
        {
            timePassed += Time.deltaTime;
            _PopupTextAlphaChange(renderers, PopupText, timePassed/PopupFadeTime);
            yield return null;
        }

        // Wait at full faded in
        _PopupTextAlphaChange(renderers, PopupText, 1);
        yield return new WaitForSeconds(PopupUptime);

        timePassed = 0;
        // fade them out
        while (timePassed < PopupFadeTime)
        {
            timePassed += Time.deltaTime;
            _PopupTextAlphaChange(renderers, PopupText, 1 - (timePassed / PopupFadeTime));
            yield return null;
        }

        // Destroy them
        Destroy(spawnedObj);

        onEndCall?.Invoke();
    }

    private void _StartEnemyTurnLogic()
    {
        // Handle the logic for enemy turns
        StartCoroutine(RefEnemyTurnManager.HandleEnemyTurn());
    }

    private void _PopupTextAlphaChange(SpriteRenderer[] renderers, TextMeshProUGUI text, float alpha)
    {
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.color = new(renderer.color.r, renderer.color.g, renderer.color.b, Mathf.Lerp(0, 1, alpha));
        }
        text.color = new(text.color.r, text.color.g, text.color.b, Mathf.Lerp(0, 1, alpha));
    }

    private void OnMouseEnter()
    {
        if (RefRenderer != null)
        {
            RefRenderer.color *= MouseOverTint;
        }
    }

    private void OnMouseDown()
    {
        if (CurrentTurn == TurnState.PlayerTurn) EndCurrentTurn();
    }

    private void OnMouseExit()
    {
        if (RefRenderer != null && CurrentTurn == TurnState.PlayerTurn)
        {
            RefRenderer.color = CurrentPlayerTurnButtonColor;
        }
    }
}
