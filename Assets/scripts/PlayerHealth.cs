using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        GetComponent<PlayerDamageEffect>()?.Blink();
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            AudioManager.Instance?.PlayGameOver();
            // Handle player death (show end screen, etc.)
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    public void IncreaseMaxHealth(float percent)
    {
        int increase = Mathf.RoundToInt(maxHealth * percent);
        maxHealth += increase;
        currentHealth += increase;
    }
}
