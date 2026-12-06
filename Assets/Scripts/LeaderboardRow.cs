using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text positionNameText;
    [SerializeField] private TMP_Text scoreDifficultyText;
    [SerializeField] private TMP_Text dateText;

    public void SetData(LeaderboardEntry entry, int position)
    {
        positionNameText.text = $"{position} - {entry.playerName}";

        if (entry.isHardDifficulty)
        {
            scoreDifficultyText.text = $"Score: {entry.score} (Hard)";
        }
        else
        {
            scoreDifficultyText.text = $"Score: {entry.score} (Easy)";
        }

        dateText.text = entry.date;
    }
}