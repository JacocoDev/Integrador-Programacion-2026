using UnityEngine;

public class ShotgunAudio : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Shotgun shotgun;
    [SerializeField] private AudioSource audioSource;

    [Header("Sonidos")]
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip raiseLowerClip;
    [SerializeField] private AudioClip loadShellClip;
    [SerializeField] private AudioClip errorClip;
    [SerializeField] private AudioClip rackingClip;
    [SerializeField] private AudioClip shellDropClip;
    [SerializeField] private AudioClip unrackedShootClip;

    private int previousShotCount;
    private int previousErrorCount;
    private int previousRackRequiredErrorCount;
    private int previousRackCount;
    private int previousLoweringStartCount;
    private int previousRaisingStartCount;
    private int previousLoadShellCount;

    private float shellDropTimer;
    private bool shellDropPending;

    private void Start()
    {
        previousShotCount = shotgun.shotCount;
        previousErrorCount = shotgun.errorCount;
        previousRackRequiredErrorCount = shotgun.rackRequiredErrorCount;
        previousRackCount = shotgun.rackCount;
        previousLoweringStartCount = shotgun.loweringStartCount;
        previousRaisingStartCount = shotgun.raisingStartCount;
        previousLoadShellCount = shotgun.loadShellCount;
    }

    private void Update()
    {
        UpdateShootingSounds();
        UpdateErrorSounds();
        UpdateReloadSounds();
        UpdateRackingSound();
        UpdateShellDropSound();
    }

    private void UpdateShootingSounds()
    {
        if (shotgun.shotCount > previousShotCount) audioSource.PlayOneShot(shootClip);

        previousShotCount = shotgun.shotCount;
    }

    private void UpdateErrorSounds()
    {
        if (shotgun.errorCount > previousErrorCount) audioSource.PlayOneShot(errorClip);
        if (shotgun.rackRequiredErrorCount > previousRackRequiredErrorCount) audioSource.PlayOneShot(unrackedShootClip);

        previousErrorCount = shotgun.errorCount;
        previousRackRequiredErrorCount = shotgun.rackRequiredErrorCount;
    }

    private void UpdateReloadSounds()
    {
        if (shotgun.loweringStartCount > previousLoweringStartCount || shotgun.raisingStartCount > previousRaisingStartCount)
        {
            audioSource.PlayOneShot(raiseLowerClip);
        }

        if (shotgun.loadShellCount > previousLoadShellCount) audioSource.PlayOneShot(loadShellClip);

        previousLoweringStartCount = shotgun.loweringStartCount;
        previousRaisingStartCount = shotgun.raisingStartCount;
        previousLoadShellCount = shotgun.loadShellCount;
    }

    private void UpdateRackingSound()
    {
        if (shotgun.rackCount > previousRackCount)
        {
            audioSource.PlayOneShot(rackingClip);
            shellDropPending = true;
            shellDropTimer = rackingClip.length;
        }

        previousRackCount = shotgun.rackCount;
    }

    private void UpdateShellDropSound()
    {
        if (!shellDropPending) return;

        shellDropTimer -= Time.deltaTime;

        if (shellDropTimer > 0f) return;

        audioSource.PlayOneShot(shellDropClip);
        shellDropPending = false;
    }
}