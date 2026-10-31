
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
    [SerializeField] private int currentAmmo;
    [SerializeField] private int maxAmmo = 6;

    [Header("Shotgun Actions")]
    [SerializeField] private float shotLockDuration = 0.4f;
    [SerializeField] private float rackLockDuration = 0.6f;

    [Header("Reloading")]
    [SerializeField] private float loweringDuration = 0.5f;
    [SerializeField] private float rotationDuration = 0.5f;
    [SerializeField] private float loadingDuration = 0.5f;
    [SerializeField] private float raisingDuration = 0.5f;

    private InputAction fireAction;
    private InputAction rackAction;
    private InputAction reloadAction;

    private int shotCount;
    private int errorCount;
    private int rackRequiredErrorCount;
    private int rackCount;

    private int loweringStartCount;
    private int raisingStartCount;
    private int loadShellCount;

    private float shotLockTimer;
    private float rackLockTimer;
    private float reloadPhaseProgress;

    private ReloadPhase reloadPhase;

    private bool isChambered;
    private bool hasSpentShell;
    private bool isRacking;
    private bool hadShellWhenRackingStarted;

    private bool isReloadReversing;
    private bool hasReloadRequest;

    private void Awake()
    {
        maxAmmo = GameSettings.shotgunAmmo;

        ValidateConfiguration();

        fireAction = playerInput.actions["Fire"];
        rackAction = playerInput.actions["Rack"];
        reloadAction = playerInput.actions["Reload"];

        currentAmmo = maxAmmo;
        isChambered = true;
    }

    private void Update()
    {
        if (!gameManager.IsGameActive())
            return;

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

            if (shotLockTimer < 0f)
                shotLockTimer = 0f;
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

    private bool IsActionLocked()
    {
        return shotLockTimer > 0f || rackLockTimer > 0f;
    }

    private void HandleShootingInput()
    {
        if (!fireAction.WasPressedThisFrame())
            return;

        if (reloadPhase != ReloadPhase.None || IsActionLocked())
            return;

        if (currentAmmo <= 0)
        {
            errorCount++;
            return;
        }

        if (!isChambered)
        {
            rackRequiredErrorCount++;
            return;
        }

        Shoot();
    }

    private void HandleRackInput()
    {
        if (!rackAction.WasPressedThisFrame())
            return;

        if (reloadPhase != ReloadPhase.None || IsActionLocked())
            return;

        if (currentAmmo <= 0)
        {
            errorCount++;
            return;
        }

        StartRacking();
    }

    private void StartRacking()
    {
        isRacking = true;
        hadShellWhenRackingStarted = isChambered || hasSpentShell;

        isChambered = false;
        rackLockTimer = rackLockDuration;
        rackCount++;
    }

    private void CompleteRacking()
    {
        if (!isRacking)
            return;

        if (hadShellWhenRackingStarted)
        {
            currentAmmo--;

            if (currentAmmo < 0)
                currentAmmo = 0;
        }

        hasSpentShell = false;
        isChambered = currentAmmo > 0;

        isRacking = false;
        hadShellWhenRackingStarted = false;
    }

    private void HandleReloadInput()
    {
        if (!reloadAction.WasPressedThisFrame())
            return;

        if (currentAmmo >= maxAmmo)
        {
            errorCount++;
            return;
        }

        if (IsActionLocked())
            return;

        if (reloadPhase == ReloadPhase.None)
        {
            StartReload();
            return;
        }

        if (reloadPhase == ReloadPhase.RotatingUp ||
            reloadPhase == ReloadPhase.Raising)
        {
            hasReloadRequest = true;
            isReloadReversing = true;
        }
    }

    private void StartReload()
    {
        reloadPhase = ReloadPhase.Lowering;
        reloadPhaseProgress = 0f;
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
                UpdateRotatingDown();
                break;

            case ReloadPhase.Loading:
                UpdateLoading();
                break;

            case ReloadPhase.RotatingUp:
                UpdateRotatingUp();
                break;

            case ReloadPhase.Raising:
                UpdateRaising();
                break;
        }
    }

    private void UpdateLowering()
    {
        reloadPhaseProgress += Time.deltaTime / loweringDuration;

        if (reloadPhaseProgress < 1f)
            return;

        reloadPhaseProgress = 0f;
        reloadPhase = ReloadPhase.RotatingDown;
    }

    private void UpdateRotatingDown()
    {
        reloadPhaseProgress += Time.deltaTime / rotationDuration;

        if (reloadPhaseProgress < 1f)
            return;

        reloadPhaseProgress = 0f;
        reloadPhase = ReloadPhase.Loading;

        loadShellCount++;
    }

    private void UpdateLoading()
    {
        reloadPhaseProgress += Time.deltaTime / loadingDuration;

        if (reloadPhaseProgress < 1f)
            return;

        reloadPhaseProgress = 1f;
        currentAmmo++;

        if (currentAmmo > maxAmmo)
            currentAmmo = maxAmmo;

        if (currentAmmo >= maxAmmo)
        {
            hasReloadRequest = false;
            isReloadReversing = false;
            StartRotatingUp();
            return;
        }

        if (reloadAction.IsPressed() || hasReloadRequest)
        {
            reloadPhaseProgress = 0f;
            hasReloadRequest = false;

            loadShellCount++;
            return;
        }

        StartRotatingUp();
    }

    private void UpdateRotatingUp()
    {
        if (isReloadReversing)
        {
            reloadPhaseProgress -= Time.deltaTime / rotationDuration;

            if (reloadPhaseProgress > 0f)
                return;

            reloadPhaseProgress = 0f;
            reloadPhase = ReloadPhase.Loading;
            isReloadReversing = false;
            hasReloadRequest = false;

            loadShellCount++;
            return;
        }

        reloadPhaseProgress += Time.deltaTime / rotationDuration;

        if (reloadPhaseProgress < 1f)
            return;

        reloadPhaseProgress = 1f;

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

    private void UpdateRaising()
    {
        if (isReloadReversing)
        {
            reloadPhaseProgress -= Time.deltaTime / raisingDuration;

            if (reloadPhaseProgress > 0f)
                return;

            reloadPhaseProgress = 0f;
            reloadPhase = ReloadPhase.RotatingUp;
            reloadPhaseProgress = 1f;
            isReloadReversing = true;
            return;
        }

        reloadPhaseProgress += Time.deltaTime / raisingDuration;

        if (reloadPhaseProgress < 1f)
            return;

        reloadPhase = ReloadPhase.None;
        reloadPhaseProgress = 0f;
        isReloadReversing = false;
        hasReloadRequest = false;
    }

    private void StartRotatingUp()
    {
        reloadPhase = ReloadPhase.RotatingUp;
        reloadPhaseProgress = 0f;
        isReloadReversing = false;
    }

    private void StartRaising()
    {
        reloadPhase = ReloadPhase.Raising;
        reloadPhaseProgress = 0f;
        isReloadReversing = false;

        raisingStartCount++;
    }

    private void Shoot()
    {
        hasSpentShell = true;
        isChambered = false;
        shotLockTimer = shotLockDuration;
        shotCount++;

        int sectorIndex = sectorSystem.ShootCurrentSector();

        if (sectorIndex < 0)
            return;

        enemySystem.ShootSector(sectorIndex);
    }

    private void ValidateConfiguration()
    {
        if (maxAmmo < 1)
            maxAmmo = 1;

        if (shotLockDuration < 0f)
            shotLockDuration = 0f;

        if (rackLockDuration < 0f)
            rackLockDuration = 0f;

        if (loweringDuration <= 0f)
            loweringDuration = 0.01f;

        if (rotationDuration <= 0f)
            rotationDuration = 0.01f;

        if (loadingDuration <= 0f)
            loadingDuration = 0.01f;

        if (raisingDuration <= 0f)
            raisingDuration = 0.01f;
    }

    public ReloadPhase GetReloadPhase()
    {
        return reloadPhase;
    }

    public float GetReloadPhaseProgress()
    {
        return Mathf.Clamp01(reloadPhaseProgress);
    }

    public bool IsReloadReversing()
    {
        return isReloadReversing;
    }

    public int GetShotCount()
    {
        return shotCount;
    }

    public int GetErrorCount()
    {
        return errorCount;
    }

    public int GetRackRequiredErrorCount()
    {
        return rackRequiredErrorCount;
    }

    public int GetRackCount()
    {
        return rackCount;
    }

    public int GetCurrentAmmo()
    {
        return currentAmmo;
    }

    public int GetMaxAmmo()
    {
        return maxAmmo;
    }

    public int GetLoweringStartCount()
    {
        return loweringStartCount;
    }

    public int GetRaisingStartCount()
    {
        return raisingStartCount;
    }

    public int GetLoadShellCount()
    {
        return loadShellCount;
    }

    public bool NeedsRacking()
    {
        return hasSpentShell || isRacking;
    }
}
