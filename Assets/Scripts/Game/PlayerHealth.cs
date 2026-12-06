
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Health")]
    [HideInInspector] public int maxHealth;
    public int currentHealth;

    private void Awake()
    {
        maxHealth = GameSettings.playerHealth;
        currentHealth = maxHealth;
    }

    public void TakeDamage()
    {
        if (gameManager.isGameActive == false) return;

        currentHealth--;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        if (currentHealth == 0)
        {
            gameManager.GameOver();
        }
    }
}
