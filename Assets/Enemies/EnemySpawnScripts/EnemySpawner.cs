using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] List<EnemyBase> EnemiesToSpawn = new();

    [HideInInspector] public List<GameObject> SpawnedEnemies = new();

    [Tooltip("Enemy Spawn Options")]
    [SerializeField] Vector2 EnemySpawnPosition = new(0, 0);
    [SerializeField] Vector2 EnemySpawnSpacing = new(1, 0);

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(EnemySpawnPosition, new Vector3(0.2f, 0.2f, 0));
    }

    private void Start()
    {
        SpawnRoom();
    }

    /// <summary>
    /// Spawns in a room following the "enemies" list
    /// Also updates the (internal) "EnemiesToSpawn" list to the new list of enemies
    /// </summary>
    /// <param name="enemies"></param>
    public void SpawnRoom(List<EnemyBase> enemies)
    {
        EnemiesToSpawn = enemies;
        SpawnRoom();
    }

    /// <summary>
    /// Spawns in the current room following the "EnemiesToSpawn" list. 
    /// This will delete all previously spawned enemies and spawn in the new ones.
    /// </summary>
    public void SpawnRoom()
    {
        // delete all spawned cards
        foreach (GameObject enemy in SpawnedEnemies)
        {
            Destroy(enemy);
        }
        SpawnedEnemies.Clear();

        Vector2 spawnPosition = EnemySpawnPosition - (EnemySpawnSpacing * (EnemiesToSpawn.Count - 1) / 2.0f);
        // for every card in the hand
        for (int i = 0; i < EnemiesToSpawn.Count; i++)
        {
            // spawn the current card
            GameObject spawnedEnemey = Instantiate(EnemiesToSpawn[i].gameObject, spawnPosition, Quaternion.identity);
            SpawnedEnemies.Add(spawnedEnemey);
            spawnPosition += EnemySpawnSpacing;
        }
    }

    /// <summary>
    /// Creates a new room with random enemies using the intensity system
    /// </summary>
    public void CreateNewRoom()
    {
        // stub
        // Increase intensity

        // Pick new enemies

        // spawn them in a new room
        
        // Reset the player's hand

        // Make it player's turn
    }
}
