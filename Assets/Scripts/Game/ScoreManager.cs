
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveSystem waveSystem;

    [Header("Score Configuration")]
    [SerializeField] private float easyMultiplier = 1f;
    [SerializeField] private float hardMultiplier = 1.5f;
    [SerializeField] private int wavePoints = 25;

    [HideInInspector] public int currentScore;
    [HideInInspector] public int completedWaves;
    [HideInInspector] public string gameStartDate;

    [HideInInspector] public string scoreNotification;

    private Dictionary<string, int> enemyKillCounts = new();
    private Dictionary<string, int> enemyPoints = new();

    private int previousWave;

    private void Awake()
    {
        gameStartDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        previousWave = waveSystem.currentWave;
    }

    private void Update()
    {
        if (waveSystem.currentWave <= 1) return;
        if (waveSystem.currentWave == previousWave) return;

        previousWave = waveSystem.currentWave;
        AddWavePoints();
    }

    public void AddEnemyPoints(string enemyName, int points)
    {
        currentScore += points;

        if (enemyKillCounts.ContainsKey(enemyName))
        {
            enemyKillCounts[enemyName]++;
            enemyPoints[enemyName] += points;
        }
        else
        {
            enemyKillCounts.Add(enemyName, 1);
            enemyPoints.Add(enemyName, points);
        }

        scoreNotification = $"+ {points} {enemyName}\nZombie";
    }

    private void AddWavePoints()
    {
        currentScore += wavePoints;
        completedWaves++;

        scoreNotification = $"+ {wavePoints} Wave";
    }

    public int GetFinalScore()
    {
        if (GameSettings.isHardDifficulty)
        {
            return Mathf.RoundToInt(currentScore * hardMultiplier);
        }

        return Mathf.RoundToInt(currentScore * easyMultiplier);
    }

    public void SetPendingLeaderboardResult()
    {
        LeaderboardManager.SetPendingResult(
            GetFinalScore(),
            GameSettings.isHardDifficulty,
            GameSettings.sectorCount,
            gameStartDate,
            GetScoreSummary()
        );
    }

    public string GetScoreSummary()
    {
        StringBuilder summary = new();

        if (completedWaves > 0)
        {
            int totalWavePoints = completedWaves * wavePoints;
            summary.Append($"+ {totalWavePoints} Waves\nCompleted (x{completedWaves})");
        }

        foreach (KeyValuePair<string, int> enemyEntry in enemyKillCounts)
        {
            string enemyName = enemyEntry.Key;
            int killCount = enemyEntry.Value;
            int totalEnemyPoints = enemyPoints[enemyName];

            if (summary.Length > 0)
            {
                summary.Append("\n");
            }

            summary.Append($"+ {totalEnemyPoints} {enemyName}\nZombies (x{killCount})");
        }

        return summary.ToString();
    }
}
