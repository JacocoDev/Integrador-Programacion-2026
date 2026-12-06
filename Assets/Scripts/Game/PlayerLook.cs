
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameManager gameManager;

    [Header("Sensitivity")]
    [SerializeField] private float minimumSensitivity = 0.05f;
    [SerializeField] private float maximumSensitivity = 0.45f;

    [Header("Arduino Rotation")]
    [SerializeField] private float arduinoRotationSpeed = 90f;

    private InputAction lookAction;
    private InputAction rotateLeftAction;
    private InputAction rotateRightAction;

    private void Awake()
    {
        lookAction = playerInput.actions["Look"];
        rotateLeftAction = playerInput.actions["RotateLeft"];
        rotateRightAction = playerInput.actions["RotateRight"];
    }

    private void Update()
    {
        if (!gameManager.isGameActive)
        {
            return;
        }

        Vector2 lookInput = lookAction.ReadValue<Vector2>();

        float normalizedValue = Settings.GetFloat("Sensitivity") / 10f;
        float sensitivity = Mathf.Lerp(minimumSensitivity, maximumSensitivity, normalizedValue);

        float mouseRotation = lookInput.x * sensitivity;

        float arduinoRotation = 0f;

        if (rotateLeftAction.IsPressed())
        {
            arduinoRotation -= arduinoRotationSpeed;
        }

        if (rotateRightAction.IsPressed())
        {
            arduinoRotation += arduinoRotationSpeed;
        }

        arduinoRotation *= Time.deltaTime;

        transform.Rotate(
            0f,
            mouseRotation + arduinoRotation,
            0f
        );
    }
}
