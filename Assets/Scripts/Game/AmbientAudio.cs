using UnityEngine;

public class AmbientAudio : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip ambientClip;

    private void Start()
    {
        PlayAmbientSound();
    }

    private void PlayAmbientSound()
    {
        if (ambientClip == null)
            return;

        audioSource.clip = ambientClip;
        audioSource.Play();
    }
}