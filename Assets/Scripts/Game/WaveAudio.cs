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

    private void Awake()
    {
        previousWaitingForNextWave = waveSystem.isWaitingForNextWave;
    }

    private void Update()
    {
        UpdateWaveSounds();
        previousWaitingForNextWave = waveSystem.isWaitingForNextWave;
    }

    private void UpdateWaveSounds()
    {
        if (waveSystem.isWaitingForNextWave && !previousWaitingForNextWave)
        {
            if (waveSystem.currentWave > 1)
            {
                audioSource.PlayOneShot(waveEndClip);
            }

            waveStartSoundPlayed = false;
        }

        if (waveSystem.isWaitingForNextWave)
        {
            TryPlayWaveStartSound();
        }
    }

    private void TryPlayWaveStartSound()
    {
        if (waveStartSoundPlayed) return;
        if (waveSystem.waveCooldownTimer > waveStartClip.length) return;

        audioSource.PlayOneShot(waveStartClip);
        waveStartSoundPlayed = true;
    }
}