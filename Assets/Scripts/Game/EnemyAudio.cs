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

    public void Initialize(Enemy targetEnemy, EnemyData targetEnemyData)
    {
        enemy = targetEnemy;
        enemyData = targetEnemyData;

        footstepsTimer = Random.Range(enemyData.minimumFootstepInterval, enemyData.maximumFootstepInterval);
        groanTimer = Random.Range(enemyData.minimumGroanInterval, enemyData.maximumGroanInterval);

        previousAttacking = enemy.currentState == Enemy.EnemyState.Attacking;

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

        if (enemy.currentState == Enemy.EnemyState.Dying)
        {
            previousAttacking = enemy.currentState == Enemy.EnemyState.Attacking;
            return;
        }

        if (isSpecialSoundPlaying)
        {
            previousAttacking = enemy.currentState == Enemy.EnemyState.Attacking;
            return;
        }

        UpdateAttackSound();

        if (enemy.currentState == Enemy.EnemyState.Attacking)
        {
            previousAttacking = true;
            return;
        }

        UpdateFootsteps();
        UpdateGroans();

        previousAttacking = enemy.currentState == Enemy.EnemyState.Attacking;
    }

    private void UpdateSpecialSound()
    {
        if (!isSpecialSoundPlaying) return;

        specialSoundTimer -= Time.deltaTime;

        if (specialSoundTimer > 0f) return;

        isSpecialSoundPlaying = false;
    }

    private void UpdateFootsteps()
    {
        AudioClip clip = enemyData.footstepsClip;

        if (clip == null) return;

        footstepsTimer -= Time.deltaTime;

        if (footstepsTimer > 0f) return;

        footstepsSource.PlayOneShot(clip);
        footstepsTimer = Random.Range(enemyData.minimumFootstepInterval, enemyData.maximumFootstepInterval);
    }

    private void UpdateGroans()
    {
        AudioClip clip = enemyData.groanClip;

        if (clip == null) return;

        groanTimer -= Time.deltaTime;

        if (groanTimer > 0f) return;

        effectsSource.PlayOneShot(clip);
        groanTimer = Random.Range(enemyData.minimumGroanInterval, enemyData.maximumGroanInterval);
    }

    private void UpdateAttackSound()
    {
        bool currentAttacking = enemy.currentState == Enemy.EnemyState.Attacking;

        if (currentAttacking == previousAttacking) return;
        if (!currentAttacking) return;

        AudioClip clip = enemyData.attackClip;

        if (clip == null) return;

        effectsSource.Stop();
        effectsSource.PlayOneShot(clip);
    }

    public void PlaySpawnScream()
    {
        AudioClip clip = enemyData.spawnScreamClip;

        if (clip == null) return;

        StopNormalSounds();

        effectsSource.PlayOneShot(clip);

        isSpecialSoundPlaying = true;
        specialSoundTimer = clip.length;
    }

    public void PlayHitStun()
    {
        AudioClip clip = enemyData.hitStunClip;

        if (clip == null) return;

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

        AudioClip clip = enemyData.deathClip;

        if (clip == null) return;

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