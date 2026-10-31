
using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource footstepsSource;
    [SerializeField] private AudioSource effectsSource;

    private Enemy enemy;
    private EnemyData enemyData;

    private float footstepsTimer;
    private float groanTimer;

    private bool previousAttacking;

    private bool isSpecialSoundPlaying;
    private float specialSoundTimer;

    public void Initialize(
        Enemy targetEnemy,
        EnemyData targetEnemyData
    )
    {
        enemy = targetEnemy;
        enemyData = targetEnemyData;

        ConfigureAudioSources();

        footstepsTimer = Random.Range(
            enemyData.GetMinimumFootstepInterval(),
            enemyData.GetMaximumFootstepInterval()
        );

        groanTimer = Random.Range(
            enemyData.GetMinimumGroanInterval(),
            enemyData.GetMaximumGroanInterval()
        );

        previousAttacking = enemy.IsAttacking();

        isSpecialSoundPlaying = false;
        specialSoundTimer = 0f;
    }

    private void Awake()
    {
        ConfigureAudioSources();
    }

    private void Update()
    {
        UpdateSpecialSound();

        if (enemy.IsDying())
        {
            previousAttacking = enemy.IsAttacking();
            return;
        }

        if (isSpecialSoundPlaying)
        {
            previousAttacking = enemy.IsAttacking();
            return;
        }

        UpdateAttackSound();

        if (enemy.IsAttacking())
        {
            previousAttacking = enemy.IsAttacking();
            return;
        }

        UpdateFootsteps();
        UpdateGroans();

        previousAttacking = enemy.IsAttacking();
    }

    private void UpdateSpecialSound()
    {
        if (!isSpecialSoundPlaying)
            return;

        specialSoundTimer -= Time.deltaTime;

        if (specialSoundTimer > 0f)
            return;

        isSpecialSoundPlaying = false;
    }

    private void UpdateFootsteps()
    {
        AudioClip clip = enemyData.GetFootstepsClip();

        if (clip == null)
            return;

        footstepsTimer -= Time.deltaTime;

        if (footstepsTimer > 0f)
            return;

        footstepsSource.PlayOneShot(clip);

        footstepsTimer = Random.Range(
            enemyData.GetMinimumFootstepInterval(),
            enemyData.GetMaximumFootstepInterval()
        );
    }

    private void UpdateGroans()
    {
        AudioClip clip = enemyData.GetGroanClip();

        if (clip == null)
            return;

        groanTimer -= Time.deltaTime;

        if (groanTimer > 0f)
            return;

        effectsSource.PlayOneShot(clip);

        groanTimer = Random.Range(
            enemyData.GetMinimumGroanInterval(),
            enemyData.GetMaximumGroanInterval()
        );
    }

    private void UpdateAttackSound()
    {
        bool currentAttacking = enemy.IsAttacking();

        if (currentAttacking == previousAttacking)
            return;

        if (!currentAttacking)
            return;

        AudioClip clip = enemyData.GetAttackClip();

        if (clip != null)
        {
            effectsSource.Stop();
            effectsSource.PlayOneShot(clip);
        }
    }

    public void PlaySpawnScream()
    {
        AudioClip clip = enemyData.GetSpawnScreamClip();

        if (clip == null)
            return;

        StopNormalSounds();

        effectsSource.PlayOneShot(clip);

        isSpecialSoundPlaying = true;
        specialSoundTimer = clip.length;
    }

    public void PlayHitStun()
    {
        AudioClip clip = enemyData.GetHitStunClip();

        if (clip == null)
            return;

        StopNormalSounds();

        effectsSource.PlayOneShot(clip);

        isSpecialSoundPlaying = true;
        specialSoundTimer = clip.length;
    }

    public void StopNormalSounds()
    {
        footstepsSource.Stop();
        effectsSource.Stop();
    }

    public void PlayDeathSound()
    {
        StopNormalSounds();

        AudioClip clip = enemyData.GetDeathClip();

        if (clip == null)
            return;

        effectsSource.PlayOneShot(clip);
    }

    private void ConfigureAudioSources()
    {
        footstepsSource.playOnAwake = false;
        footstepsSource.loop = false;
        footstepsSource.spatialBlend = 1f;

        effectsSource.playOnAwake = false;
        effectsSource.loop = false;
        effectsSource.spatialBlend = 1f;
    }
}
