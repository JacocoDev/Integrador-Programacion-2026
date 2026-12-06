
using UnityEngine;
using TMPro;

public class MenuOption : MonoBehaviour
{
    public enum ActionType
    {
        SceneTransition,
        SetSectorCount,
        SetDifficulty
    }

    public enum OptionGroup
    {
        None,
        Sector,
        Difficulty,
        StartGame
    }

    [Header("Action")]
    public ActionType actionType;

    [Header("Scene Settings")]
    public string sceneName;

    [Header("Game Settings")]
    public OptionGroup gameSettingsGroup;
    [SerializeField] private int sectorCount;
    [SerializeField] private bool hardDifficulty;

    [Header("Camera Transition")]
    public bool rotateCamera = true;
    public Vector3 cameraTarget = new Vector3(0f, 90f, 0f);
    public float cameraRotationDuration = 0.5f;

    [Header("Text")]
    [SerializeField] private TMP_Text text;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color unavailableColor;

    [Header("Physics")]
    public Rigidbody panelRigidbody;
    public Collider panelCollider;

    private SceneTransitionManager sceneTransitionManager;

    private Color originalColor;
    private bool selected;

    [HideInInspector] public bool confirmed;
    [HideInInspector] public bool available = true;

    private void Awake()
    {
        sceneTransitionManager = GameObject.Find("Environment").GetComponent<SceneTransitionManager>();

        originalColor = text.color;
        UpdateTextColorsUI();
    }

    public void Select()
    {
        if (!available || confirmed) return;

        selected = true;
        UpdateTextColorsUI();
    }

    public void Deselect()
    {
        selected = false;
        UpdateTextColorsUI();
    }

    public void Confirm()
    {
        if (!available || confirmed) return;

        selected = true;
        confirmed = true;
        UpdateTextColorsUI();
    }

    public void SetAvailable(bool value)
    {
        available = value;
        UpdateTextColorsUI();
    }

    private void UpdateTextColorsUI()
    {
        if (selected)
        {
            text.color = selectedColor;
        }
        else if (!available || confirmed)
        {
            text.color = unavailableColor;
        }
        else
        {
            text.color = originalColor;
        }
    }

    public void ExecuteAction()
    {
        switch (actionType)
        {
            case ActionType.SceneTransition:
                sceneTransitionManager.HandleMenuOption(this);
                break;

            case ActionType.SetSectorCount:
                GameSettings.SetSectorCount(sectorCount);
                break;

            case ActionType.SetDifficulty:
                GameSettings.SetDifficulty(hardDifficulty);
                break;
        }
    }
}
