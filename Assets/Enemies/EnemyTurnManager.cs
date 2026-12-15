using System.Collections;
using UnityEngine;

public class EnemyTurnManager : MonoBehaviour
{
    [SerializeField] float EnemyActionDelay = 1.0f; // Delay between enemy actions in seconds
    TurnSystem refTurnSystem;
    static float EnemyTimeBetweenActions;

    private void Start()
    {
        refTurnSystem = FindFirstObjectByType<TurnSystem>();
        if (refTurnSystem == null )
        {
            Debug.LogError("No turnsystem found in the scene!");
        }
        EnemyTimeBetweenActions = EnemyActionDelay;
    }

    public IEnumerator HandleEnemyTurn()
    {
        // Get all alive enemies
        EnemyBase[] enemies = FindObjectsByType<EnemyBase>(FindObjectsSortMode.InstanceID);

        // For each enemy, call their TakeTurn() method
        foreach (EnemyBase enemy in enemies)
        {
            enemy.TakeTurn();
            yield return new WaitForSeconds(EnemyTimeBetweenActions);
        }

        // Swap back to the player's turn
        refTurnSystem.EndCurrentTurn();
    }
}
