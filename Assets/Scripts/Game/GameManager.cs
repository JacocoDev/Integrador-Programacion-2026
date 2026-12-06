
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoreManager scoreManager;

    [Header("Defeat Scene")]
    [SerializeField] private string defeatSceneName = "Defeat";

    [Header("Camera Transition")]
    [SerializeField] private bool rotateCamera = true;
    [SerializeField] private Vector3 cameraTarget = new Vector3(-45f, 45f, 0f);
    [SerializeField] private float cameraRotationDuration = 0.5f;

    public bool isGameActive = true;

    private SceneTransitionManager sceneTransitionManager;

    private void Awake()
    {
        Time.timeScale = 1f;

        sceneTransitionManager = GameObject.Find("Environment").GetComponent<SceneTransitionManager>();
    }

    public void GameOver()
    {
        if (isGameActive == false) return;

        isGameActive = false;

        scoreManager.SetPendingLeaderboardResult();

        Time.timeScale = 0f;

        sceneTransitionManager.HandleSceneTransition(
            defeatSceneName,
            rotateCamera,
            cameraTarget,
            cameraRotationDuration
        );
    }
}
