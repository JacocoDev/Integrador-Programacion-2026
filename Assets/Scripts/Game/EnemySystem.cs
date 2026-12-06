using System.Collections.Generic;
using UnityEngine;

public class EnemySystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private SectorSystem sectorSystem;
    [SerializeField] private EnemySpawnSystem enemySpawnSystem;

    [Header("Spawn Configuration")]
    [SerializeField] private float spawnDistance = 12f;

    private List<Enemy> enemies = new();

    private void Update()
    {
        UpdateDeadEnemies();
    }

    public void SpawnEnemy(int wave)
    {
        EnemyData enemyData = enemySpawnSystem.GetEnemyDataForWave(wave);

        if (enemyData == null) return;

        int sectorIndex = Random.Range(0, sectorSystem.sectorCount);
        float angle = sectorIndex * (360f / sectorSystem.sectorCount) * Mathf.Deg2Rad;

        Vector3 spawnPosition = new(Mathf.Sin(angle) * spawnDistance, 0f, Mathf.Cos(angle) * spawnDistance);
        Transform sector = sectorSystem.sectorTransforms[sectorIndex];

        Enemy enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, sector);

        enemy.Initialize(player, playerHealth, gameManager, enemyData);
        enemies.Add(enemy);
    }

    public void ShootSector(int sectorIndex)
    {
        Enemy enemy = GetEnemyInSector(sectorIndex);

        if (enemy == null) return;
        if (enemy.currentState == Enemy.EnemyState.Dying) return;
        if (!enemy.TakeDamage()) return;

        scoreManager.AddEnemyPoints(enemy.enemyData.enemyName, enemy.enemyData.scorePoints);
    }

    private void UpdateDeadEnemies()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];

            if (enemy == null || enemy.readyToBeDestroyed)
            {
                enemies.RemoveAt(i);

                if (enemy != null) Destroy(enemy.gameObject);
            }
        }
    }

    private Enemy GetEnemyInSector(int sectorIndex)
    {
        Transform sector = sectorSystem.sectorTransforms[sectorIndex];

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];

            if (enemy != null && enemy.transform.parent == sector) return enemy;
        }

        return null;
    }

    public int GetRemainingEnemyCount()
    {
        enemies.RemoveAll(enemy => enemy == null);

        return enemies.Count;
    }
}