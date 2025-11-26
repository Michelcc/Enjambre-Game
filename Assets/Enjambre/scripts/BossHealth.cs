using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 50;
    public int currentHealth;
    public EndingManager endingManager; // arrastra en inspector o lo busca en Start

    void Start()
    {
        currentHealth = maxHealth;
        if (endingManager == null) endingManager = FindObjectOfType<EndingManager>();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // reproducir anim, VFX...
        if (endingManager != null) endingManager.OnBossDefeated();
        Destroy(gameObject);
    }
}
