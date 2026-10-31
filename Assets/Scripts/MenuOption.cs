
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuOption : MonoBehaviour
{
    public enum ActionType
    {
        LoadScene,
        QuitGame,
        SetSectorCount,
        SetDifficulty
    }

    public enum OptionGroup
    {
        None,
        Directions,
        Difficulty,
        StartGame
    }

    [Header("Option")]
    [SerializeField] private string optionName;
    [SerializeField] private TMP_Text[] texts;
    [SerializeField] private OptionGroup optionGroup;

    [Header("Physics")]
    [SerializeField] private Rigidbody panelRigidbody;
    [SerializeField] private Collider panelCollider;

    [Header("Action")]
    [SerializeField] private ActionType actionType;
    [SerializeField] private string sceneName;
    [SerializeField] private int sectorCount;
    [SerializeField] private bool hardDifficulty;

    [Header("Camera Transition")]
    [SerializeField] private bool rotateCamera = true;
    [SerializeField] private float cameraTargetY = 90f;

    [Header("Text Colors")]
    [SerializeField] private Color selectedColor = Color.red;
    [SerializeField] private Color unavailableColor = Color.gray;

    private Color[] originalColors;

    private bool selected;
    private bool confirmed;
    private bool available = true;

    public string OptionName
    {
        get { return optionName; }
    }

    public Rigidbody PanelRigidbody
    {
        get { return panelRigidbody; }
    }

    public Collider PanelCollider
    {
        get { return panelCollider; }
    }

    public ActionType SelectedAction
    {
        get { return actionType; }
    }

    public OptionGroup Group
    {
        get { return optionGroup; }
    }

    public string SceneName
    {
        get { return sceneName; }
    }

    public int SectorCount
    {
        get { return sectorCount; }
    }

    public bool HardDifficulty
    {
        get { return hardDifficulty; }
    }

    public bool RotateCamera
    {
        get { return rotateCamera; }
    }

    public float CameraTargetY
    {
        get { return cameraTargetY; }
    }

    public bool IsSelected
    {
        get { return selected; }
    }

    public bool IsConfirmed
    {
        get { return confirmed; }
    }

    public bool IsAvailable
    {
        get { return available; }
    }

    private void Awake()
    {
        originalColors = new Color[texts.Length];

        for (int i = 0; i < texts.Length; i++)
        {
            originalColors[i] = texts[i].color;
        }

        UpdateTextColors();
    }

    public void Select()
    {
        if (!available || confirmed)
        {
            return;
        }

        selected = true;
        UpdateTextColors();
    }

    public void Deselect()
    {
        selected = false;
        UpdateTextColors();
    }

    public void Confirm()
    {
        if (!available || confirmed)
        {
            return;
        }

        selected = true;
        confirmed = true;
        UpdateTextColors();
    }

    public void SetAvailable(bool value)
    {
        available = value;
        UpdateTextColors();
    }

    private void UpdateTextColors()
    {
        for (int i = 0; i < texts.Length; i++)
        {
            if (selected)
            {
                texts[i].color = selectedColor;
            }
            else if (!available || confirmed)
            {
                texts[i].color = unavailableColor;
            }
            else
            {
                texts[i].color = originalColors[i];
            }
        }
    }

    public void ExecuteAction()
    {
        switch (actionType)
        {
            case ActionType.LoadScene:
                SceneTransitionManager.Instance.HandleOption(this);
                break;

            case ActionType.QuitGame:
                SceneTransitionManager.Instance.HandleOption(this);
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
