using UnityEngine;
using UnityEngine.InputSystem;

public class MenuSelectionController : MonoBehaviour
{
    [Header("Menu Options")]
    [SerializeField] private MenuOption[] menuOptions;

    [Header("Camera")]
    [SerializeField] private Camera mainCameraComponent;

    [Header("Transition")]
    [SerializeField] private MenuTransitionController transitionController;

    private SceneTransitionManager sceneTransitionManager;

    private MenuOption selectedOption;
    private bool transitionInProgress;
    private float transitionTimer;

    private void Start()
    {
        sceneTransitionManager = GameObject.Find("Environment").GetComponent<SceneTransitionManager>();

        UpdateOptionAvailability();
    }

    private void Update()
    {
        if (transitionInProgress)
        {
            UpdateTransition();
            return;
        }

        if (sceneTransitionManager.isTransitioning) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        HandleMenuSelection();
    }

    private void UpdateTransition()
    {
        transitionTimer -= Time.deltaTime;

        if (transitionTimer > 0f) return;

        selectedOption.ExecuteAction();
        selectedOption.Deselect();
        selectedOption = null;

        UpdateOptionAvailability();

        transitionInProgress = false;
    }

    private void HandleMenuSelection()
    {
        MenuOption clickedOption = GetClickedOption();

        if (clickedOption == null) return;
        if (!clickedOption.available || clickedOption.confirmed) return;

        if (selectedOption == clickedOption)
        {
            ConfirmOption();
            return;
        }

        SelectOption(clickedOption);
    }

    private MenuOption GetClickedOption()
    {
        Ray ray = mainCameraComponent.ScreenPointToRay(Mouse.current.position.ReadValue());

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            for (int i = 0; i < menuOptions.Length; i++)
            {
                if (hit.collider == menuOptions[i].panelCollider)
                {
                    return menuOptions[i];
                }
            }
        }

        return null;
    }

    private void SelectOption(MenuOption clickedOption)
    {
        if (selectedOption != null)
        {
            selectedOption.Deselect();
        }

        selectedOption = clickedOption;
        selectedOption.Select();
    }

    private void ConfirmOption()
    {
        selectedOption.Confirm();
        UpdateOptionAvailability();

        transitionController.StartPanelTransition(selectedOption);
        transitionTimer = transitionController.cameraRotationDelay;
        transitionInProgress = true;
    }

    private void UpdateOptionAvailability()
    {
        bool sectorConfirmed = false;
        bool difficultyConfirmed = false;

        for (int i = 0; i < menuOptions.Length; i++)
        {
            MenuOption option = menuOptions[i];

            if (!option.confirmed) continue;

            if (option.gameSettingsGroup == MenuOption.OptionGroup.Sector)
            {
                sectorConfirmed = true;
            }

            if (option.gameSettingsGroup == MenuOption.OptionGroup.Difficulty)
            {
                difficultyConfirmed = true;
            }
        }

        for (int i = 0; i < menuOptions.Length; i++)
        {
            MenuOption option = menuOptions[i];
            bool isAvailable = !option.confirmed;

            if (option.gameSettingsGroup == MenuOption.OptionGroup.Sector && sectorConfirmed)
            {
                isAvailable = false;
            }

            if (option.gameSettingsGroup == MenuOption.OptionGroup.Difficulty && difficultyConfirmed)
            {
                isAvailable = false;
            }

            if (option.gameSettingsGroup == MenuOption.OptionGroup.StartGame && (!sectorConfirmed || !difficultyConfirmed))
            {
                isAvailable = false;
            }

            option.SetAvailable(isAvailable);
        }
    }
}