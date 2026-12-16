using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField, ReadOnly] List<EnemyBase> EnemiesToSpawn = new();

    [HideInInspector] public List<GameObject> SpawnedEnemies = new();

    [Header("Intensity Options")]
    [SerializeField] int BaseIntensity = 10;
    [SerializeField] int IntensityIncreasePerStage = 10;
    [SerializeField] int MaxEnemiesPerRoom = 5;
    [SerializeField, ReadOnly] int CurrentIntensity = 0;

    [Header("Enemies List")]
    [SerializeField] List<EnemySpawnData> EnemyList = new();

    [Header("Enemy Spawn Options")]
    [SerializeField] Vector2 EnemySpawnPosition = new(0, 0);
    [SerializeField] Vector2 EnemySpawnSpacing = new(1, 0);

    [Header("References")]
    [SerializeField] TextMeshProUGUI RoomText;

    [System.Serializable] public struct EnemySpawnData
    {
        public EnemyBase Enemy;
        public int IntensityCost;
    }

    int roomNumber = 0;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(EnemySpawnPosition, new Vector3(0.2f, 0.2f, 0));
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
            TurnSystem.EnemiesAlive++;
        }
    }

    /// <summary>
    /// Creates a new room with random enemies using the intensity system
    /// </summary>
    public void CreateNewRoom()
    {
        roomNumber++;
        RoomText.text = "Room " + roomNumber.ToString("D2");
        // Increase intensity
        CurrentIntensity = CurrentIntensity == 0 ? BaseIntensity : CurrentIntensity + IntensityIncreasePerStage;
        // Pick new enemies
        SelectEnemies();
        // spawn them in a new room
        SpawnRoom();
    }

    /// <summary>
    /// Selects enemies based on intensity and places them in enemiesToSpawn
    /// </summary>
    private void SelectEnemies()
    {
        List<EnemyBase> enemies = new();
        int intensityLeft = CurrentIntensity;
        int iterations = 0;
        while (intensityLeft > 0 && enemies.Count < MaxEnemiesPerRoom)
        {
            // get all enemies whose intensity amount is less than or equal to the intensity left
            List<EnemySpawnData> validEnemies = EnemyList.FindAll(e => e.IntensityCost <= intensityLeft);
            // pick a random enemy from the valid enemies
            if (validEnemies.Count > 0)
            {
                EnemySpawnData selectedEnemy = validEnemies[Random.Range(0, validEnemies.Count)];
                enemies.Add(selectedEnemy.Enemy);
                intensityLeft -= selectedEnemy.IntensityCost;
            }
            else
            {
                // finally, check if the intensity is != 0, if not, add the weakest enemy
                if (intensityLeft != 0)
                {
                    EnemySpawnData weakestEnemy = EnemyList[0];
                    foreach (EnemySpawnData enemy in EnemyList)
                    {
                        if (enemy.IntensityCost < weakestEnemy.IntensityCost)
                        {
                            weakestEnemy = enemy;
                        }
                    }
                    enemies.Add(weakestEnemy.Enemy);
                    intensityLeft -= weakestEnemy.IntensityCost;
                }
                // no valid enemies left, break out of the loop
                break;
            }

            iterations++;
            if (iterations > 100)
            {
                Debug.LogWarning("EnemySpawner: SelectEnemies() exceeded 100 iterations. Breaking out of loop to prevent infinite loop.");
                break;
            }
        }
        EnemiesToSpawn = enemies;
    }

    public int GetCurrentIntensity()
    {
        return CurrentIntensity;
    }
}
