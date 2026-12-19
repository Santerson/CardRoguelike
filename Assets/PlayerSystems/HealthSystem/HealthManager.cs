using TMPro;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] LineRenderer HealthBar;
    [SerializeField] TextMeshProUGUI HealthText;
    [SerializeField] DamageNumber DamageNumberPrefab;
    [SerializeField] Color DamageNumberColor;
    [SerializeField] Vector2 DamageNumberSpawnLocation;
    [SerializeField] Animator PlayerAnimator;

    float HealthBarLength = 0f;
    public int CurrentHealth { get; private set; }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = DamageNumberColor;
        Gizmos.DrawWireCube(DamageNumberSpawnLocation, new(0.2f, 0.2f));
    }

    private void Start()
    {
        CurrentHealth = maxHealth;
        HealthBarLength = HealthBar.GetPosition(1).y - HealthBar.GetPosition(0).y;
        PlayerAnimator.SetInteger("PlayerHealth", CurrentHealth);
    }

    private void Update()
    {
        // For testing purposes, you can use keyboard input to take damage or heal
        if (Input.GetKeyDown(KeyCode.D))
        {
            TakeDamage(10);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            Heal(10);
        }
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
        Debug.Log($"Player took {damage} damage. Current health: {CurrentHealth}");
        UpdateHealthBar();
        SpawnDamageNumber(-damage);

        if (CurrentHealth <= 0)
        {
            Die();
        }
        else
        {
            PlayerAnimator.SetTrigger("TakeDamage");
        }
    }

    public void Heal(int amount)
    {
        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
        SpawnDamageNumber(amount);
        UpdateHealthBar();
        Debug.Log($"Player healed {amount}. Current health: {CurrentHealth}");
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    private void SpawnDamageNumber(int damage)
    {
        DamageNumber number = Instantiate(DamageNumberPrefab, DamageNumberSpawnLocation, Quaternion.identity);
        number.TextColor = DamageNumberColor;
        number.DamageNumberText = damage > 0 ? "+" + damage.ToString() : damage.ToString();
    }

    private void UpdateHealthBar()
    {
        float healthPercentage = (float)CurrentHealth / maxHealth;
        Vector3 startPos = HealthBar.GetPosition(0);
        Vector3 endPos = HealthBar.GetPosition(1);
        endPos.y = startPos.y + HealthBarLength * healthPercentage;
        HealthBar.SetPosition(1, endPos);
        HealthText.text = $"{CurrentHealth}";
        PlayerAnimator.SetInteger("PlayerHealth", CurrentHealth);
    }

    private void Die()
    {
        Debug.Log("Player has died.");
        // Implement death logic here (e.g., respawn, game over screen, etc.)
    }

    
}
