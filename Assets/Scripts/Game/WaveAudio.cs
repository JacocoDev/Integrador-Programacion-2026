
using UnityEngine;

public class WaveAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveSystem waveSystem;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip waveStartClip;
    [SerializeField] private AudioClip waveEndClip;

    private bool previousWaitingForNextWave;
    private bool waveStartSoundPlayed;
    private bool hasStartedFirstWave;

    private void Awake()
    {
        previousWaitingForNextWave =
            waveSystem.IsWaitingForNextWave();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        waveStartSoundPlayed = false;
        hasStartedFirstWave = false;
    }

    private void Update()
    {
        UpdateWaveSounds();

        previousWaitingForNextWave =
            waveSystem.IsWaitingForNextWave();
    }

    private void UpdateWaveSounds()
    {
        bool currentWaitingForNextWave =
            waveSystem.IsWaitingForNextWave();

        int currentWave = waveSystem.GetCurrentWave();

        if (currentWaitingForNextWave && !previousWaitingForNextWave)
        {
            if (hasStartedFirstWave)
            {
                PlayWaveEndSound();
            }

            waveStartSoundPlayed = false;
        }

        if (!currentWaitingForNextWave && previousWaitingForNextWave)
        {
            hasStartedFirstWave = true;
            waveStartSoundPlayed = false;
        }

        if (currentWaitingForNextWave)
        {
            TryPlayWaveStartSound();
        }

        if (currentWave > 1)
        {
            hasStartedFirstWave = true;
        }
    }

    private void TryPlayWaveStartSound()
    {
        if (waveStartSoundPlayed)
            return;

        if (waveStartClip == null)
            return;

        float remainingCooldown =
            waveSystem.GetWaveCooldownTimer();

        if (remainingCooldown > waveStartClip.length)
            return;

        PlayWaveStartSound();
    }

    private void PlayWaveStartSound()
    {
        if (waveStartClip == null)
            return;

        audioSource.PlayOneShot(waveStartClip);
        waveStartSoundPlayed = true;
    }

    private void PlayWaveEndSound()
    {
        if (waveEndClip == null)
            return;

        audioSource.PlayOneShot(waveEndClip);
    }
}
