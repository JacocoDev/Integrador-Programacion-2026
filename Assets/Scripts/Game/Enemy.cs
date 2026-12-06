using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyState
    {
        Preparing,
        Moving,
        Attacking,
        Stunned,
        Dying
    }

    [Header("References")]
    [SerializeField] private EnemyAnimation enemyAnimation;
    [SerializeField] private EnemyAudio enemyAudio;

    [HideInInspector] public EnemyData enemyData;
    [HideInInspector] public int currentHealth;
    [HideInInspector] public EnemyState currentState;
    [HideInInspector] public bool readyToBeDestroyed;

    [HideInInspector] public Transform player;
    private PlayerHealth playerHealth;
    private GameManager gameManager;

    private GameObject modelInstance;

    private float attackCooldownTimer;
    private float stateTimer;

    private float attackDistance = 2f;

    public void Initialize(Transform targetPlayer, PlayerHealth targetPlayerHealth, GameManager targetGameManager, EnemyData targetEnemyData)
    {
        player = targetPlayer;
        playerHealth = targetPlayerHealth;
        gameManager = targetGameManager;
        enemyData = targetEnemyData;

        currentHealth = enemyData.health;
        currentState = EnemyState.Moving;

        attackCooldownTimer = 0f;
        stateTimer = 0f;
        readyToBeDestroyed = false;

        CreateModel();

        enemyAnimation.Initialize(this);
        enemyAudio.Initialize(this, enemyData);

        if (enemyData.hasSpawnScream)
        {
            currentState = EnemyState.Preparing;
            stateTimer = enemyData.GetDifficultyValues().spawnPreparationDuration;
            enemyAudio.PlaySpawnScream();
        }
    }

    private void CreateModel()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].enabled = false;
        }

        modelInstance = Instantiate(enemyData.modelPrefab, transform);

        modelInstance.transform.localPosition = Vector3.zero;
        modelInstance.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
    }

    private void Update()
    {
        if (!gameManager.isGameActive) return;
        if (currentState == EnemyState.Dying) return;

        if (currentState == EnemyState.Preparing)
        {
            UpdatePreparing();
            return;
        }

        if (currentState == EnemyState.Stunned)
        {
            UpdateStunned();
            return;
        }

        UpdateAttackCooldown();

        if (currentState == EnemyState.Attacking) return;

        MoveTowardsPlayer();
        TryAttack();
    }

    private void UpdatePreparing()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f) return;

        currentState = EnemyState.Moving;
    }

    private void UpdateStunned()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f) return;

        currentState = EnemyState.Moving;
    }

    private void UpdateAttackCooldown()
    {
        if (attackCooldownTimer <= 0f) return;

        attackCooldownTimer -= Time.deltaTime;
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (distance <= attackDistance) return;

        transform.position += direction.normalized * enemyData.GetDifficultyValues().movementSpeed * Time.deltaTime;
    }

    private void TryAttack()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > attackDistance) return;
        if (attackCooldownTimer > 0f) return;

        attackCooldownTimer = enemyData.GetDifficultyValues().attackCooldown;
        currentState = EnemyState.Attacking;
    }

    public bool TakeDamage()
    {
        if (currentState == EnemyState.Dying) return false;

        currentHealth--;

        if (currentHealth <= 0)
        {
            StartDeath();
            return true;
        }

        if (enemyData.hasHitStun)
        {
            currentState = EnemyState.Stunned;
            stateTimer = enemyData.GetDifficultyValues().hitStunDuration;
            enemyAudio.PlayHitStun();
        }

        return false;
    }

    public void FinishAttack()
    {
        if (currentState != EnemyState.Attacking) return;

        currentState = EnemyState.Moving;
    }

    public void DealAttackDamage()
    {
        playerHealth.TakeDamage();
    }

    private void StartDeath()
    {
        currentState = EnemyState.Dying;
        attackCooldownTimer = 0f;
        stateTimer = 0f;
        readyToBeDestroyed = false;

        enemyAnimation.StartDeathAnimation();
        enemyAudio.PlayDeathSound();
    }

    public void SetReadyToBeDestroyed()
    {
        readyToBeDestroyed = true;
    }

    public Transform GetModelTransform()
    {
        return modelInstance.transform;
    }
}