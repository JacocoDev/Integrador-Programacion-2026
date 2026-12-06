using UnityEngine;

public class AmbientAudio : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip ambientClip;

    private void Start()
    {
        audioSource.clip = ambientClip;
        audioSource.Play();
    }
}