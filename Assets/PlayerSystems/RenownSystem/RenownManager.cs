using TMPro;
using UnityEngine;

public class RenownManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI RenownText;
    [SerializeField] int Renown = 0;

    [Header("Renown Gain Settings")]
    [SerializeField] int RenownGainBase = 10;
    [SerializeField] int RenownGainDeviation = 5;
    [SerializeField] float MultiplierPerIntensity = 0.05f;
    EnemySpawner refEnemySpawner;

    private void Start()
    {
        refEnemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (refEnemySpawner == null)
        {
            Debug.LogError("RenownManager: No EnemySpawner found in the scene. Please ensure there is an EnemySpawner in the scene.");
        }
    }

    /// <summary>
    /// Adds renown to the total amount of owned renown
    /// </summary>
    /// <param name="renown"></param>
    public void AddRenown(int renown)
    {
        Renown += renown;
        RenownText.text = "Renown " + Renown.ToString();
    }

    /// <summary>
    /// Returns if the player has enough renown to buy an item
    /// </summary>
    public bool CanBuy(int cost)
    {
        return Renown >= cost;
    }

    /// <summary>
    /// Subtracts the amount of renown from the total amount of owned renown
    /// </summary>
    /// <param name="renown"></param>
    public void RemoveRenown(int renown)
    {
        renown = Mathf.Abs(renown);
        Renown -= renown;
        RenownText.text = "Renown " + Renown.ToString();
    }

    public int GetRenown()
    {
        return Renown;
    }

    /// <summary>
    /// Adds Renown when finishing a stage
    /// </summary>
    /// <returns>The amount of renown gained</returns>
    public int IncrementRenown()
    {
        float intensityMultiplier = 1 + (refEnemySpawner.GetCurrentIntensity() * MultiplierPerIntensity);
        int renownGain = Mathf.RoundToInt(Random.Range(RenownGainBase - RenownGainDeviation, RenownGainBase + RenownGainDeviation) * intensityMultiplier);
        AddRenown(renownGain);
        return renownGain;
    }
}
