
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

    private bool shellDropPending;
    private float shellDropTimer;

    private void Start()
    {
        previousShotCount = shotgun.GetShotCount();
        previousErrorCount = shotgun.GetErrorCount();
        previousRackRequiredErrorCount = shotgun.GetRackRequiredErrorCount();
        previousRackCount = shotgun.GetRackCount();

        previousLoweringStartCount = shotgun.GetLoweringStartCount();
        previousRaisingStartCount = shotgun.GetRaisingStartCount();
        previousLoadShellCount = shotgun.GetLoadShellCount();

        shellDropPending = false;
        shellDropTimer = 0f;
    }

    private void Update()
    {
        UpdateShootingSounds();
        UpdateErrorSounds();
        UpdateReloadSound();
        UpdateRackingSound();
        UpdateShellDropSound();
    }

    private void UpdateShootingSounds()
    {
        int currentShotCount = shotgun.GetShotCount();

        if (currentShotCount > previousShotCount)
        {
            audioSource.PlayOneShot(shootClip);
        }

        previousShotCount = currentShotCount;
    }

    private void UpdateErrorSounds()
    {
        int currentErrorCount = shotgun.GetErrorCount();

        if (currentErrorCount > previousErrorCount)
        {
            audioSource.PlayOneShot(errorClip);
        }

        previousErrorCount = currentErrorCount;

        int currentRackRequiredErrorCount = shotgun.GetRackRequiredErrorCount();

        if (currentRackRequiredErrorCount > previousRackRequiredErrorCount)
        {
            audioSource.PlayOneShot(unrackedShootClip);
        }

        previousRackRequiredErrorCount = currentRackRequiredErrorCount;
    }

    private void UpdateReloadSound()
    {
        int currentLoweringStartCount = shotgun.GetLoweringStartCount();

        if (currentLoweringStartCount > previousLoweringStartCount)
        {
            audioSource.PlayOneShot(raiseLowerClip);
        }

        previousLoweringStartCount = currentLoweringStartCount;

        int currentRaisingStartCount = shotgun.GetRaisingStartCount();

        if (currentRaisingStartCount > previousRaisingStartCount)
        {
            audioSource.PlayOneShot(raiseLowerClip);
        }

        previousRaisingStartCount = currentRaisingStartCount;

        int currentLoadShellCount = shotgun.GetLoadShellCount();

        if (currentLoadShellCount > previousLoadShellCount)
        {
            audioSource.PlayOneShot(loadShellClip);
        }

        previousLoadShellCount = currentLoadShellCount;
    }

    private void UpdateRackingSound()
    {
        int currentRackCount = shotgun.GetRackCount();

        if (currentRackCount > previousRackCount)
        {
            audioSource.PlayOneShot(rackingClip);

            shellDropPending = true;
            shellDropTimer = rackingClip.length;
        }

        previousRackCount = currentRackCount;
    }

    private void UpdateShellDropSound()
    {
        if (shellDropPending == false)
        {
            return;
        }

        shellDropTimer -= Time.deltaTime;

        if (shellDropTimer <= 0f)
        {
            audioSource.PlayOneShot(shellDropClip);
            shellDropPending = false;
        }
    }
}
