using UnityEngine;

public class PlayerDamageAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Transform cameraTransform;

    [Header("Damage Shake")]
    [SerializeField] private float shakeDistance = 0.05f;
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeSpeed = 50f;

    private Vector3 originalLocalPosition;

    private int previousHealth;
    private float shakeTimer;

    private void Awake()
    {
        originalLocalPosition = cameraTransform.localPosition;
        previousHealth = playerHealth.currentHealth;
    }

    private void Update()
    {
        int currentHealth = playerHealth.currentHealth;

        if (currentHealth < previousHealth)
        {
            shakeTimer = shakeDuration;
        }

        previousHealth = currentHealth;

        if (shakeTimer <= 0f) return;
        
        shakeTimer -= Time.deltaTime;

        float elapsedTime = shakeDuration - shakeTimer;
        float shakeOffset = Mathf.Sin(elapsedTime * shakeSpeed) * shakeDistance;

        Vector3 newLocalPosition = originalLocalPosition;
        newLocalPosition.x += shakeOffset;

        cameraTransform.localPosition = newLocalPosition;

        if (shakeTimer <= 0f)
        {
            shakeTimer = 0f;
            cameraTransform.localPosition = originalLocalPosition;
        }
    }
}