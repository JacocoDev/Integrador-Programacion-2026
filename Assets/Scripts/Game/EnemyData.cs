using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [System.Serializable]
    public class DifficultyValues
    {
        [Header("Movement")]
        public float movementSpeed = 1f;

        [Header("Attack")]
        public float attackCooldown = 1.5f;

        [Header("Special Behavior")]
        public float spawnPreparationDuration;
        public float hitStunDuration;
    }

    [Header("Identity")]
    public string enemyName = "Normal Zombie";
    public GameObject modelPrefab;

    [Header("Combat")]
    public int health = 1;
    public int scorePoints = 1;

    [Header("Behavior")]
    public bool hasSpawnScream;
    public bool hasHitStun;

    [Header("Difficulty")]
    [SerializeField] private DifficultyValues easyValues;
    [SerializeField] private DifficultyValues hardValues;

    [Header("Audio")]
    public AudioClip footstepsClip;
    public AudioClip groanClip;
    public AudioClip attackClip;
    public AudioClip deathClip;
    public AudioClip spawnScreamClip;
    public AudioClip hitStunClip;

    [Header("Audio Intervals")]
    public float minimumFootstepInterval = 0.35f;
    public float maximumFootstepInterval = 0.55f;
    public float minimumGroanInterval = 3f;
    public float maximumGroanInterval = 7f;

    public DifficultyValues GetDifficultyValues()
    {
        if (GameSettings.isHardDifficulty) return hardValues;

        return easyValues;
    }
}