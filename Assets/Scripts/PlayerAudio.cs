
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip deathClip;

    private static PlayerAudio instance;

    private PlayerHealth playerHealth;
    private AudioSource audioSource;

    private int previousHealth;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();

            if (playerHealth == null) return;

            previousHealth = playerHealth.currentHealth;
            return;
        }

        int currentHealth = playerHealth.currentHealth;

        if (currentHealth < previousHealth)
        {
            if (currentHealth <= 0)
            {
                audioSource.PlayOneShot(deathClip);
            }
            else
            {
                audioSource.PlayOneShot(damageClip);
            }
        }

        previousHealth = currentHealth;
    }
}
