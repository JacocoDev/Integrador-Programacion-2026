
using TMPro;
using UnityEngine;

public class DefeatScoreDisplay : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text scoreSummaryText;

    private void Awake()
    {
        finalScoreText.text = $"Final Score: {LeaderboardManager.pendingScore}";
        scoreSummaryText.text = LeaderboardManager.pendingSummary;
    }
}
