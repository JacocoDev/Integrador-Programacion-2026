
using TMPro;
using UnityEngine;
using Unity.VectorGraphics;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Shotgun shotgun;
    [SerializeField] private WaveSystem waveSystem;
    [SerializeField] private ScoreManager scoreManager;

    [Header("UI")]
    [SerializeField] private Transform healthContainer;
    [SerializeField] private Transform ammoContainer;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text scoreNotificationText;

    [Header("Health UI")]
    [SerializeField] private SVGImage heartPrefab;

    [Header("Ammo UI")]
    [SerializeField] private SVGImage shellPrefab;
    [SerializeField] private Sprite normalShellSprite;
    [SerializeField] private Sprite spentShellSprite;

    [Header("Score Notification")]
    [SerializeField] private float scoreNotificationDuration = 1.5f;

    private SVGImage[] hearts;
    private SVGImage[] shells;

    private float scoreNotificationTimer;
    private bool isShowingScoreNotification;

    private void Awake()
    {
        scoreNotificationText.gameObject.SetActive(false);
    }

    private void Start()
    {
        CreateHealthIcons();
        CreateAmmoIcons();
    }

    private void Update()
    {
        UpdateHealthUI();
        UpdateAmmoUI();
        UpdateWaveUI();
        UpdateScoreUI();
        UpdateScoreNotificationUI();
    }

    private void CreateHealthIcons()
    {
        hearts = new SVGImage[playerHealth.maxHealth];

        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i] = Instantiate(heartPrefab, healthContainer);
        }
    }

    private void CreateAmmoIcons()
    {
        shells = new SVGImage[shotgun.maxAmmo];

        for (int i = 0; i < shells.Length; i++)
        {
            shells[i] = Instantiate(shellPrefab, ammoContainer);
            shells[i].sprite = normalShellSprite;
        }
    }

    private void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < playerHealth.currentHealth);
        }
    }

    private void UpdateAmmoUI()
    {
        for (int i = 0; i < shells.Length; i++)
        {
            shells[i].gameObject.SetActive(i < shotgun.currentAmmo);
            shells[i].sprite = normalShellSprite;
        }

        if (shotgun.hasFiredShell && shotgun.currentAmmo > 0)
        {
            int spentShellIndex = shotgun.currentAmmo - 1;
            shells[spentShellIndex].sprite = spentShellSprite;
        }
    }

    private void UpdateWaveUI()
    {
        if (waveSystem.isWaitingForNextWave)
        {
            int remainingSeconds = Mathf.CeilToInt(waveSystem.waveCooldownTimer);
            waveText.text = $"Wave Completed!\nNext Wave in {remainingSeconds} s";
            return;
        }

        waveText.text = $"Wave {waveSystem.currentWave}\n(Enemies {waveSystem.killedEnemies}/{waveSystem.totalEnemies})";
    }

    private void UpdateScoreUI()
    {
        scoreText.text = $"Score: {scoreManager.currentScore}";
    }

    private void UpdateScoreNotificationUI()
    {
        if (isShowingScoreNotification)
        {
            scoreNotificationTimer -= Time.deltaTime;

            if (scoreNotificationTimer <= 0f)
            {
                isShowingScoreNotification = false;
                scoreNotificationText.gameObject.SetActive(false);
                scoreManager.scoreNotification = "";
            }

            return;
        }

        if (scoreManager.scoreNotification == "") return;

        scoreNotificationText.text = scoreManager.scoreNotification;
        scoreNotificationText.gameObject.SetActive(true);
        scoreNotificationTimer = scoreNotificationDuration;
        isShowingScoreNotification = true;
    }
}
