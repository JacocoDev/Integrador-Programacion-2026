
using UnityEngine;
using UnityEngine.InputSystem;

public class Shotgun : MonoBehaviour
{
    public enum ReloadPhase
    {
        None,
        Lowering,
        RotatingDown,
        Loading,
        RotatingUp,
        Raising
    }

    [Header("References")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private SectorSystem sectorSystem;
    [SerializeField] private EnemySystem enemySystem;
    [SerializeField] private GameManager gameManager;

    [Header("Ammunition")]
    [HideInInspector] public int currentAmmo;
    [HideInInspector] public int maxAmmo = 6;
    [HideInInspector] public bool hasShellChambered;

    [Header("Shotgun Actions")]
    [SerializeField] private float shotLockDuration = 0.4f;
    [SerializeField] private float rackLockDuration = 0.6f;

    [Header("Reloading")]
    [SerializeField] private float loweringDuration = 0.5f;
    [SerializeField] private float rotationDuration = 0.5f;
    [SerializeField] private float loadingDuration = 0.5f;
    [SerializeField] private float raisingDuration = 0.5f;

    [Header("Statistics")]
    [HideInInspector] public int shotCount;
    [HideInInspector] public int errorCount;
    [HideInInspector] public int rackRequiredErrorCount;
    [HideInInspector] public int rackCount;
    [HideInInspector] public int loweringStartCount;
    [HideInInspector] public int raisingStartCount;
    [HideInInspector] public int loadShellCount;

    [HideInInspector] public ReloadPhase reloadPhase;
    [HideInInspector] public bool isReloadReversing;
    [HideInInspector] public float reloadProgress;

    private InputAction fireAction;
    private InputAction rackAction;
    private InputAction reloadAction;

    private float shotLockTimer;
    private float rackLockTimer;

    [HideInInspector] public bool hasFiredShell;
    private bool isRackingInProgress;
    private bool hadShellBeforeRacking;
    private bool hasReloadRequest;

    private void Awake()
    {
        fireAction = playerInput.actions["Fire"];
        rackAction = playerInput.actions["Rack"];
        reloadAction = playerInput.actions["Reload"];

        currentAmmo = maxAmmo;
        hasShellChambered = true;
    }

    private void Update()
    {
        if (!gameManager.isGameActive) return;

        UpdateTimers();
        HandleShootingInput();
        HandleRackInput();
        HandleReloadInput();
        UpdateReload();
    }

    private void UpdateTimers()
    {
        if (shotLockTimer > 0f)
        {
            shotLockTimer -= Time.deltaTime;

            if (shotLockTimer < 0f) shotLockTimer = 0f;
        }

        if (rackLockTimer > 0f)
        {
            rackLockTimer -= Time.deltaTime;

            if (rackLockTimer <= 0f)
            {
                rackLockTimer = 0f;
                CompleteRacking();
            }
        }
    }

    private void HandleShootingInput()
    {
        if (!fireAction.WasPressedThisFrame()) return;
        if (reloadPhase != ReloadPhase.None || shotLockTimer > 0f || rackLockTimer > 0f) return;

        if (currentAmmo <= 0)
        {
            errorCount++;
            return;
        }

        if (!hasShellChambered)
        {
            rackRequiredErrorCount++;
            return;
        }

        Shoot();
    }

    private void Shoot()
    {
        hasFiredShell = true;
        hasShellChambered = false;
        shotLockTimer = shotLockDuration;
        shotCount++;

        int sectorIndex = sectorSystem.ShootCurrentSector();

        if (sectorIndex < 0) return;

        enemySystem.ShootSector(sectorIndex);
    }

    private void HandleRackInput()
    {
        if (!rackAction.WasPressedThisFrame()) return;
        if (reloadPhase != ReloadPhase.None || shotLockTimer > 0f || rackLockTimer > 0f) return;

        if (currentAmmo <= 0)
        {
            errorCount++;
            return;
        }

        StartRacking();
    }

    private void StartRacking()
    {
        isRackingInProgress = true;
        hadShellBeforeRacking = hasShellChambered || hasFiredShell;

        hasShellChambered = false;
        rackLockTimer = rackLockDuration;
        rackCount++;
    }

    private void CompleteRacking()
    {
        if (!isRackingInProgress) return;

        if (hadShellBeforeRacking)
        {
            currentAmmo--;

            if (currentAmmo < 0) currentAmmo = 0;
        }

        hasFiredShell = false;
        hasShellChambered = currentAmmo > 0;

        isRackingInProgress = false;
        hadShellBeforeRacking = false;
    }

    private void HandleReloadInput()
    {
        if (!reloadAction.WasPressedThisFrame()) return;

        if (currentAmmo >= maxAmmo)
        {
            errorCount++;
            return;
        }

        if (shotLockTimer > 0f || rackLockTimer > 0f) return;

        if (reloadPhase == ReloadPhase.None)
        {
            StartReload();
            return;
        }

        if (reloadPhase == ReloadPhase.RotatingUp || reloadPhase == ReloadPhase.Raising)
        {
            hasReloadRequest = true;
            isReloadReversing = true;
        }
    }

    private void StartReload()
    {
        reloadPhase = ReloadPhase.Lowering;
        reloadProgress = 0f;
        isReloadReversing = false;
        hasReloadRequest = false;

        loweringStartCount++;
    }

    private void UpdateReload()
    {
        switch (reloadPhase)
        {
            case ReloadPhase.Lowering:
                UpdateLowering();
                break;

            case ReloadPhase.RotatingDown:
                UpdateRotation(true);
                break;

            case ReloadPhase.Loading:
                UpdateLoading();
                break;

            case ReloadPhase.RotatingUp:
                UpdateRotation(false);
                break;

            case ReloadPhase.Raising:
                UpdateRaising();
                break;
        }
    }

    private void UpdateLowering()
    {
        reloadProgress += Time.deltaTime / loweringDuration;

        if (reloadProgress < 1f) return;

        reloadProgress = 0f;
        reloadPhase = ReloadPhase.RotatingDown;
    }

    private void UpdateRotation(bool rotatingDown)
    {
        if (!rotatingDown && isReloadReversing)
        {
            reloadProgress -= Time.deltaTime / rotationDuration;

            if (reloadProgress > 0f) return;

            reloadProgress = 0f;
            reloadPhase = ReloadPhase.Loading;
            isReloadReversing = false;
            hasReloadRequest = false;
            loadShellCount++;
            return;
        }

        reloadProgress += Time.deltaTime / rotationDuration;

        if (reloadProgress < 1f) return;

        reloadProgress = 1f;

        if (rotatingDown)
        {
            reloadPhase = ReloadPhase.Loading;
            loadShellCount++;
            return;
        }

        if (currentAmmo >= maxAmmo)
        {
            hasReloadRequest = false;
            isReloadReversing = false;
            StartRaising();
            return;
        }

        if (hasReloadRequest || reloadAction.IsPressed())
        {
            isReloadReversing = true;
            return;
        }

        StartRaising();
    }

    private void UpdateLoading()
    {
        reloadProgress += Time.deltaTime / loadingDuration;

        if (reloadProgress < 1f) return;

        reloadProgress = 1f;
        currentAmmo++;

        if (currentAmmo > maxAmmo) currentAmmo = maxAmmo;

        if (currentAmmo == 1 && hasShellChambered == false)
        {
            hasShellChambered = true;
        }

        if (currentAmmo >= maxAmmo)
        {
            hasReloadRequest = false;
            isReloadReversing = false;
            StartRotatingUp();
            return;
        }

        if (reloadAction.IsPressed() || hasReloadRequest)
        {
            reloadProgress = 0f;
            hasReloadRequest = false;
            loadShellCount++;
            return;
        }

        StartRotatingUp();
    }

    private void StartRotatingUp()
    {
        reloadPhase = ReloadPhase.RotatingUp;
        reloadProgress = 0f;
        isReloadReversing = false;
    }

    private void StartRaising()
    {
        reloadPhase = ReloadPhase.Raising;
        reloadProgress = 0f;
        isReloadReversing = false;

        raisingStartCount++;
    }

    private void UpdateRaising()
    {
        if (isReloadReversing)
        {
            reloadProgress -= Time.deltaTime / raisingDuration;

            if (reloadProgress > 0f) return;

            reloadProgress = 0f;
            reloadPhase = ReloadPhase.RotatingUp;
            reloadProgress = 1f;
            isReloadReversing = true;
            return;
        }

        reloadProgress += Time.deltaTime / raisingDuration;

        if (reloadProgress < 1f) return;

        reloadPhase = ReloadPhase.None;
        reloadProgress = 0f;
        isReloadReversing = false;
        hasReloadRequest = false;
    }
}
