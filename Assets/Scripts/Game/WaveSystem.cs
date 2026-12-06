using UnityEngine;

public class WaveSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySystem enemySystem;
    [SerializeField] private GameManager gameManager;

    private float minimumSpawnDelay;
    private float maximumSpawnDelay;
    private float waveCooldown = 100000f;

    private int startingEnemyCount;
    private int enemiesAddedPerWave = 1;
    private int maximumEnemiesPerWave = 10;

    [HideInInspector] public int currentWave;
    [HideInInspector] public int totalEnemies;
    [HideInInspector] public int spawnedEnemies;
    [HideInInspector] public int killedEnemies;

    [HideInInspector] public float waveCooldownTimer;
    [HideInInspector] public bool isWaitingForNextWave;

    private float spawnTimer;

    private void Start()
    {
        minimumSpawnDelay = GameSettings.minimumSpawnDelay;
        maximumSpawnDelay = GameSettings.maximumSpawnDelay;

        if (GameSettings.isHardDifficulty)
        {
            startingEnemyCount = 5;
        }
        else
        {
            startingEnemyCount = 3;
        }

        StartWave(1);
    }

    private void Update()
    {
        killedEnemies = spawnedEnemies - enemySystem.GetRemainingEnemyCount();

        if (!gameManager.isGameActive) return;

        if (isWaitingForNextWave)
        {
            UpdateNextWaveCountdown();
            return;
        }

        UpdateEnemySpawning();
        CheckWaveCompletion();
    }

    private void UpdateEnemySpawning()
    {
        if (spawnedEnemies >= totalEnemies) return;
        if (enemySystem.GetRemainingEnemyCount() > 0) return;

        if (spawnedEnemies > 0 && spawnTimer <= 0f)
        {
            spawnTimer = Random.Range(minimumSpawnDelay, maximumSpawnDelay);
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f) return;

        enemySystem.SpawnEnemy(currentWave);
        spawnedEnemies++;
    }

    private void CheckWaveCompletion()
    {
        if (spawnedEnemies < totalEnemies) return;
        if (enemySystem.GetRemainingEnemyCount() > 0) return;

        StartWave(currentWave + 1);
    }

    private void UpdateNextWaveCountdown()
    {
        waveCooldownTimer -= Time.deltaTime;

        if (waveCooldownTimer > 0f) return;

        waveCooldownTimer = 0f;
        isWaitingForNextWave = false;
    }

    private void StartWave(int wave)
    {
        currentWave = wave;
        totalEnemies = Mathf.Min(startingEnemyCount + (currentWave - 1) * enemiesAddedPerWave, maximumEnemiesPerWave);

        spawnedEnemies = 0;
        spawnTimer = 0f;

        waveCooldownTimer = waveCooldown;
        isWaitingForNextWave = true;
    }
}