
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CursorManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SceneTransitionManager sceneTransitionManager;

    [Header("Cursor")]
    [SerializeField] private Sprite normalCursor;
    [SerializeField] private Sprite interactableCursor;
    [SerializeField] private Vector2 cursorHotspot;
    [SerializeField] private float cursorDistance = 1f;

    [Header("3D Detection")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float maxDistance = 100f;

    private GameManager gameManager;

    private bool isGameScene;
    private bool isHoveringInteractable;

    private EventSystem eventSystem;
    private PointerEventData pointerData;
    private List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Awake()
    {
        CursorManager[] managers = FindObjectsByType<CursorManager>(FindObjectsSortMode.None);

        if (managers.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        UpdateSceneState();
    }

    private void Start()
    {
        Cursor.visible = false;
        ApplyCursor();
    }

    private void Update()
    {
        if (isGameScene && gameManager.isGameActive)
        {
            Cursor.visible = false;
            spriteRenderer.enabled = false;
            return;
        }

        Cursor.visible = false;
        spriteRenderer.enabled = true;

        if (eventSystem != EventSystem.current)
        {
            eventSystem = EventSystem.current;
            pointerData = null;
        }

        if (Mouse.current == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        UpdateCursorPosition(mousePosition);

        if (sceneTransitionManager.isTransitioning)
        {
            isHoveringInteractable = false;
            ApplyCursor();
            return;
        }

        bool hovering = IsHoveringInteractableUI(mousePosition) ||
                        IsHoveringInteractable3D(mousePosition);

        if (hovering != isHoveringInteractable)
        {
            isHoveringInteractable = hovering;
            ApplyCursor();
        }
    }

    private void UpdateCursorPosition(Vector2 mousePosition)
    {
        Vector3 screenPosition = new Vector3(
            mousePosition.x - cursorHotspot.x,
            mousePosition.y - cursorHotspot.y,
            cursorDistance
        );

        transform.position = mainCamera.ScreenToWorldPoint(screenPosition);
        transform.rotation = mainCamera.transform.rotation;
    }

    private void UpdateSceneState()
    {
        isGameScene = SceneManager.GetActiveScene().name == "Game";

        if (isGameScene)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        else
        {
            gameManager = null;
        }

        eventSystem = EventSystem.current;
        pointerData = null;
        isHoveringInteractable = false;
    }

    public void SetSceneReferences(Camera newCamera)
    {
        mainCamera = newCamera;
        UpdateSceneState();
        ApplyCursor();
    }

    private void ApplyCursor()
    {
        if (isGameScene && gameManager.isGameActive)
        {
            spriteRenderer.enabled = false;
            return;
        }

        spriteRenderer.enabled = true;

        if (sceneTransitionManager.isTransitioning)
        {
            spriteRenderer.sprite = normalCursor;
            return;
        }

        if (isHoveringInteractable)
        {
            spriteRenderer.sprite = interactableCursor;
        }
        else
        {
            spriteRenderer.sprite = normalCursor;
        }
    }

    private bool IsHoveringInteractableUI(Vector2 mousePosition)
    {
        if (eventSystem == null) return false;

        if (pointerData == null)
        {
            pointerData = new PointerEventData(eventSystem);
        }

        pointerData.position = mousePosition;
        raycastResults.Clear();
        eventSystem.RaycastAll(pointerData, raycastResults);

        for (int i = 0; i < raycastResults.Count; i++)
        {
            Selectable selectable = raycastResults[i].gameObject.GetComponentInParent<Selectable>();

            if (selectable != null && selectable.IsInteractable())
            {
                return true;
            }
        }

        return false;
    }

    private bool IsHoveringInteractable3D(Vector2 mousePosition)
    {
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        return Physics.Raycast(ray, out hit, maxDistance);
    }
}
