using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LeaderboardManager leaderboardManager;

    [Header("Registration Panel")]
    [SerializeField] private GameObject registrationPanel;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text registrationScoreText;
    [SerializeField] private TMP_Text registrationDifficultyText;
    [SerializeField] private TMP_Text registrationDirectionsText;

    [Header("Search")]
    [SerializeField] private TMP_InputField searchInput;

    [Header("Leaderboard Contents")]
    [SerializeField] private Transform fourDirectionsContent;
    [SerializeField] private Transform sixDirectionsContent;
    [SerializeField] private Transform eightDirectionsContent;

    [Header("Leaderboard Scrollbars")]
    [SerializeField] private Scrollbar fourDirectionsScrollbar;
    [SerializeField] private Scrollbar sixDirectionsScrollbar;
    [SerializeField] private Scrollbar eightDirectionsScrollbar;

    [Header("Leaderboard Entry Counts")]
    [SerializeField] private TMP_Text fourDirectionsEntryCountText;
    [SerializeField] private TMP_Text sixDirectionsEntryCountText;
    [SerializeField] private TMP_Text eightDirectionsEntryCountText;

    [Header("Leaderboard Row")]
    [SerializeField] private LeaderboardRow leaderboardRowPrefab;

    private void Awake()
    {
        registrationPanel.SetActive(false);
    }

    private void Start()
    {
        UpdateRegistrationPanel();
        UpdateLeaderboardsUI();
    }

    private void UpdateRegistrationPanel()
    {
        if (!LeaderboardManager.hasPendingResult) return;

        registrationPanel.SetActive(true);
        registrationScoreText.text = $"Final Score: {LeaderboardManager.pendingScore}";

        if (LeaderboardManager.pendingIsHardDifficulty)
        {
            registrationDifficultyText.text = "Difficulty: Hard";
        }
        else
        {
            registrationDifficultyText.text = "Difficulty: Easy";
        }

        registrationDirectionsText.text = $"Directions: {LeaderboardManager.pendingSectorCount}";
    }

    private void UpdateLeaderboardsUI()
    {
        List<LeaderboardEntry> entries = leaderboardManager.GetEntries(searchInput.text);

        ClearLeaderboard(fourDirectionsContent);
        ClearLeaderboard(sixDirectionsContent);
        ClearLeaderboard(eightDirectionsContent);

        CreateLeaderboard(fourDirectionsContent, fourDirectionsEntryCountText, entries, 4);
        CreateLeaderboard(sixDirectionsContent, sixDirectionsEntryCountText, entries, 6);
        CreateLeaderboard(eightDirectionsContent, eightDirectionsEntryCountText, entries, 8);

        fourDirectionsScrollbar.value = 1f;
        sixDirectionsScrollbar.value = 1f;
        eightDirectionsScrollbar.value = 1f;
    }

    private void CreateLeaderboard(Transform content, TMP_Text entryCountText, List<LeaderboardEntry> entries, int sectorCount)
    {
        int entryCount = 0;

        for (int i = 0; i < entries.Count; i++)
        {
            LeaderboardEntry entry = entries[i];

            if (entry.sectorCount != sectorCount) continue;

            entryCount++;

            Instantiate(leaderboardRowPrefab, content).SetData(entry, leaderboardManager.GetEntryPosition(entry, sectorCount));
        }

        if (searchInput.text == "")
        {
            entryCountText.text = $"{entryCount} Entries";
            return;
        }

        entryCountText.text = $"{entryCount} Results";
    }

    private void ClearLeaderboard(Transform content)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }
    }

    public void OnSearchValueChanged(string searchText)
    {
        UpdateLeaderboardsUI();
    }

    public void SubmitScore()
    {
        string playerName = nameInput.text.Trim();

        if (playerName == "") return;

        leaderboardManager.AddEntry(playerName);
        nameInput.text = "";
        registrationPanel.SetActive(false);

        UpdateLeaderboardsUI();
    }

    public void SkipScore()
    {
        registrationPanel.SetActive(false);
    }
}