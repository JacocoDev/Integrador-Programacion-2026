
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
    public bool isHardDifficulty;
    public int sectorCount;
    public string date;
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new();
}

public class LeaderboardManager : MonoBehaviour
{
    [Header("Pending Result")]
    public static bool hasPendingResult;
    public static int pendingScore;
    public static bool pendingIsHardDifficulty;
    public static int pendingSectorCount;
    public static string pendingDate;
    public static string pendingSummary;

    private LeaderboardData leaderboardData = new();
    private string filePath;

    private void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
        LoadLeaderboard();
    }

    private void LoadLeaderboard()
    {
        if (!File.Exists(filePath))
        {
            leaderboardData = new();
            return;
        }

        string json = File.ReadAllText(filePath);
        leaderboardData = JsonUtility.FromJson<LeaderboardData>(json);

        if (leaderboardData == null)
        {
            leaderboardData = new();
        }

        if (leaderboardData.entries == null)
        {
            leaderboardData.entries = new();
        }
    }

    private void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(leaderboardData, true);
        File.WriteAllText(filePath, json);
    }

    public void AddEntry(string playerName)
    {
        LeaderboardEntry entry = new()
        {
            playerName = playerName,
            score = pendingScore,
            isHardDifficulty = pendingIsHardDifficulty,
            sectorCount = pendingSectorCount,
            date = pendingDate
        };

        leaderboardData.entries.Add(entry);

        SortEntries();
        SaveLeaderboard();

        hasPendingResult = false;
    }

    private void SortEntries()
    {
        for (int i = 0; i < leaderboardData.entries.Count - 1; i++)
        {
            for (int j = i + 1; j < leaderboardData.entries.Count; j++)
            {
                LeaderboardEntry firstEntry = leaderboardData.entries[i];
                LeaderboardEntry secondEntry = leaderboardData.entries[j];

                if (secondEntry.score > firstEntry.score)
                {
                    leaderboardData.entries[i] = secondEntry;
                    leaderboardData.entries[j] = firstEntry;
                    continue;
                }

                if (secondEntry.score != firstEntry.score) continue;

                DateTime firstDate = DateTime.Parse(firstEntry.date);
                DateTime secondDate = DateTime.Parse(secondEntry.date);

                if (secondDate < firstDate)
                {
                    leaderboardData.entries[i] = secondEntry;
                    leaderboardData.entries[j] = firstEntry;
                }
            }
        }
    }

    public List<LeaderboardEntry> GetEntries(string searchText)
    {
        List<LeaderboardEntry> filteredEntries = new();
        string normalizedSearch = searchText.ToLower();

        for (int i = 0; i < leaderboardData.entries.Count; i++)
        {
            LeaderboardEntry entry = leaderboardData.entries[i];

            if (!MatchesSearch(entry, normalizedSearch)) continue;

            filteredEntries.Add(entry);
        }

        return filteredEntries;
    }

    public int GetTotalEntryCount(int sectorCount)
    {
        int count = 0;

        for (int i = 0; i < leaderboardData.entries.Count; i++)
        {
            if (leaderboardData.entries[i].sectorCount == sectorCount)
            {
                count++;
            }
        }

        return count;
    }

    private bool MatchesSearch(LeaderboardEntry entry, string normalizedSearch)
    {
        return entry.playerName.ToLower().Contains(normalizedSearch);
    }

    public int GetEntryPosition(LeaderboardEntry targetEntry, int sectorCount)
    {
        int position = 1;

        for (int i = 0; i < leaderboardData.entries.Count; i++)
        {
            LeaderboardEntry entry = leaderboardData.entries[i];

            if (entry.sectorCount != sectorCount) continue;
            if (entry.score <= targetEntry.score) break;

            position++;
        }

        return position;
    }

    public static void SetPendingResult(
        int score,
        bool isHardDifficulty,
        int sectorCount,
        string date,
        string summary
    )
    {
        pendingScore = score;
        pendingIsHardDifficulty = isHardDifficulty;
        pendingSectorCount = sectorCount;
        pendingDate = date;
        pendingSummary = summary;
        hasPendingResult = true;
    }
}
