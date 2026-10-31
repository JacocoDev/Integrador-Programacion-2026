
using System.Collections;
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

    private MenuOption selectedOption;
    private bool transitionInProgress;

    private void Start()
    {
        UpdateOptionAvailability();
    }

    private void Update()
    {
        if (transitionInProgress
            || SceneTransitionManager.Instance.IsTransitioning)
        {
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Ray ray = mainCameraComponent.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        RaycastHit[] hits = Physics.RaycastAll(ray);

        MenuOption clickedOption = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < hits.Length; i++)
        {
            for (int j = 0; j < menuOptions.Length; j++)
            {
                if (hits[i].collider == menuOptions[j].PanelCollider)
                {
                    if (hits[i].distance < closestDistance)
                    {
                        closestDistance = hits[i].distance;
                        clickedOption = menuOptions[j];
                    }
                }
            }
        }

        if (clickedOption == null)
        {
            return;
        }

        if (!clickedOption.IsAvailable || clickedOption.IsConfirmed)
        {
            return;
        }

        if (selectedOption == clickedOption)
        {
            selectedOption.Confirm();
            UpdateOptionAvailability();
            StartCoroutine(ConfirmSelectedOption());
            return;
        }

        if (selectedOption != null)
        {
            selectedOption.Deselect();
        }

        selectedOption = clickedOption;
        selectedOption.Select();
    }

    private IEnumerator ConfirmSelectedOption()
    {
        transitionInProgress = true;

        yield return StartCoroutine(
            transitionController.PlayTransition(selectedOption)
        );

        selectedOption.Deselect();
        selectedOption = null;

        UpdateOptionAvailability();

        transitionInProgress = false;
    }

    private void UpdateOptionAvailability()
    {
        bool directionsConfirmed = false;
        bool difficultyConfirmed = false;

        for (int i = 0; i < menuOptions.Length; i++)
        {
            if (!menuOptions[i].IsConfirmed)
            {
                continue;
            }

            if (menuOptions[i].Group == MenuOption.OptionGroup.Directions)
            {
                directionsConfirmed = true;
            }

            if (menuOptions[i].Group == MenuOption.OptionGroup.Difficulty)
            {
                difficultyConfirmed = true;
            }
        }

        for (int i = 0; i < menuOptions.Length; i++)
        {
            MenuOption option = menuOptions[i];
            bool available = !option.IsConfirmed;

            if (option.Group == MenuOption.OptionGroup.Directions
                && directionsConfirmed)
            {
                available = false;
            }

            if (option.Group == MenuOption.OptionGroup.Difficulty
                && difficultyConfirmed)
            {
                available = false;
            }

            if (option.Group == MenuOption.OptionGroup.StartGame
                && (!directionsConfirmed || !difficultyConfirmed))
            {
                available = false;
            }

            option.SetAvailable(available);
        }
    }
}
