using UnityEngine;

public class ShotgunAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Shotgun shotgun;

    [Header("Recoil")]
    [SerializeField] private float recoilDistance = 0.25f;
    [SerializeField] private float recoilAngle = -30f;
    [SerializeField] private float recoilDuration = 0.1f;
    [SerializeField] private float recoilTotalDuration = 0.4f;

    [Header("Reload Angles")]
    [SerializeField] private float reloadTiltAngle = 30f;
    [SerializeField] private float reloadRotationAngle = 45f;

    [Header("Error Shake")]
    [SerializeField] private float errorShakeDistance = 0.05f;
    [SerializeField] private float errorShakeDuration = 0.15f;
    [SerializeField] private float errorShakeSpeed = 50f;

    private Vector3 originalLocalPosition;
    private Vector3 originalLocalRotation;

    private int previousShotCount;
    private int previousErrorCount;
    private int previousRackRequiredErrorCount;

    private float recoilTimer;
    private float errorShakeTimer;
    private float errorShakeProgress;

    private bool isRecoiling;

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localEulerAngles;

        previousShotCount = shotgun.shotCount;
        previousErrorCount = shotgun.errorCount;
        previousRackRequiredErrorCount = shotgun.rackRequiredErrorCount;
    }

    private void Update()
    {
        UpdateRecoil();
        UpdateReloadAnimation();
        UpdateErrorShake();
    }

    private void UpdateRecoil()
    {
        if (shotgun.shotCount != previousShotCount)
        {
            previousShotCount = shotgun.shotCount;
            isRecoiling = true;
            recoilTimer = 0f;
            return;
        }

        if (!isRecoiling) return;

        recoilTimer += Time.deltaTime;

        float currentZ;
        float currentX;

        if (recoilTimer <= recoilDuration)
        {
            float progress = recoilTimer / recoilDuration;

            currentZ = Mathf.Lerp(originalLocalPosition.z, originalLocalPosition.z - recoilDistance, progress);
            currentX = Mathf.Lerp(originalLocalRotation.x, originalLocalRotation.x + recoilAngle, progress);
        }
        else
        {
            float returnDuration = recoilTotalDuration - recoilDuration;
            float progress = (recoilTimer - recoilDuration) / returnDuration;

            if (progress >= 1f)
            {
                progress = 1f;
                isRecoiling = false;
            }

            currentZ = Mathf.Lerp(originalLocalPosition.z - recoilDistance, originalLocalPosition.z, progress);
            currentX = Mathf.Lerp(originalLocalRotation.x + recoilAngle, originalLocalRotation.x, progress);
        }

        SetLocalPosition(originalLocalPosition.x, currentZ);
        SetLocalRotation(currentX, transform.localEulerAngles.z);
    }

    private void UpdateReloadAnimation()
    {
        if (shotgun.reloadPhase == Shotgun.ReloadPhase.None)
        {
            if (isRecoiling) return;

            SetLocalRotation(originalLocalRotation.x, originalLocalRotation.z);
            return;
        }

        float progress = shotgun.reloadProgress;

        switch (shotgun.reloadPhase)
        {
            case Shotgun.ReloadPhase.Lowering:
                UpdateTilt(progress, true);
                break;

            case Shotgun.ReloadPhase.RotatingDown:
                UpdateReloadRotation(progress, true);
                break;

            case Shotgun.ReloadPhase.Loading:
                SetLocalRotation(originalLocalRotation.x + reloadTiltAngle, originalLocalRotation.z + reloadRotationAngle);
                break;

            case Shotgun.ReloadPhase.RotatingUp:
                UpdateReloadRotation(progress, false);
                break;

            case Shotgun.ReloadPhase.Raising:
                UpdateTilt(progress, false);
                break;
        }
    }

    private void UpdateTilt(float progress, bool lowering)
    {
        float startAngle = originalLocalRotation.x;
        float endAngle = originalLocalRotation.x + reloadTiltAngle;

        if (!lowering)
        {
            startAngle = endAngle;
            endAngle = originalLocalRotation.x;
        }

        float rotationX = Mathf.Lerp(startAngle, endAngle, progress);

        SetLocalRotation(rotationX, originalLocalRotation.z);
    }

    private void UpdateReloadRotation(float progress, bool rotatingDown)
    {
        float startAngle = originalLocalRotation.z;
        float endAngle = originalLocalRotation.z + reloadRotationAngle;

        if (!rotatingDown)
        {
            startAngle = endAngle;
            endAngle = originalLocalRotation.z;
        }

        float rotationZ = Mathf.Lerp(startAngle, endAngle, progress);

        SetLocalRotation(originalLocalRotation.x + reloadTiltAngle, rotationZ);
    }

    private void UpdateErrorShake()
    {
        previousErrorCount = shotgun.errorCount;
        previousRackRequiredErrorCount = shotgun.rackRequiredErrorCount;

        if (shotgun.errorCount != previousErrorCount || shotgun.rackRequiredErrorCount != previousRackRequiredErrorCount)
        {
            errorShakeTimer = errorShakeDuration;
            errorShakeProgress = 0f;
        }

        if (errorShakeTimer <= 0f) return;

        errorShakeTimer -= Time.deltaTime;
        errorShakeProgress += Time.deltaTime * errorShakeSpeed;

        float shakeOffset = Mathf.Sin(errorShakeProgress) * errorShakeDistance;

        SetLocalPosition(originalLocalPosition.x + shakeOffset, transform.localPosition.z);

        if (errorShakeTimer > 0f) return;

        errorShakeTimer = 0f;
        SetLocalPosition(originalLocalPosition.x, transform.localPosition.z);
    }

    private void SetLocalPosition(float x, float z)
    {
        transform.localPosition = new Vector3(x, originalLocalPosition.y, z);
    }

    private void SetLocalRotation(float x, float z)
    {
        transform.localRotation = Quaternion.Euler(x, originalLocalRotation.y, z);
    }
}