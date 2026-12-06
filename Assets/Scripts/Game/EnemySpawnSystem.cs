using UnityEngine;

public class EnemySpawnSystem : MonoBehaviour
{
    [System.Serializable]
    private class EnemyProbabilitySettings
    {
        [SerializeField] public EnemyData enemyData;

        [Header("Peak Wave")]
        [SerializeField] private float easyPeakWave = 1f;
        [SerializeField] private float hardPeakWave = 1f;

        [Header("Spread")]
        [SerializeField] public float spread = 2f;

        public float peakWave
        {
            get
            {
                if (GameSettings.isHardDifficulty) return hardPeakWave;

                return easyPeakWave;
            }
        }
    }

    [Header("Enemy Probability Curves")]
    [SerializeField] private EnemyProbabilitySettings normalZombie;
    [SerializeField] private EnemyProbabilitySettings bruteZombie;
    [SerializeField] private EnemyProbabilitySettings fastZombie;
    [SerializeField] private EnemyProbabilitySettings tankZombie;

    [Header("Current Probabilities")]
    [SerializeField] private float currentNormalProbability;
    [SerializeField] private float currentBruteProbability;
    [SerializeField] private float currentFastProbability;
    [SerializeField] private float currentTankProbability;

    private int calculatedWave = -1;
    private bool calculatedHardDifficulty;

    public float normalProbability => currentNormalProbability;
    public float bruteProbability => currentBruteProbability;
    public float fastProbability => currentFastProbability;
    public float tankProbability => currentTankProbability;

    public EnemyData GetEnemyDataForWave(int wave)
    {
        UpdateProbabilities(wave);

        float randomValue = Random.value;

        if (randomValue < currentNormalProbability) return normalZombie.enemyData;

        randomValue -= currentNormalProbability;

        if (randomValue < currentBruteProbability) return bruteZombie.enemyData;

        randomValue -= currentBruteProbability;

        if (randomValue < currentFastProbability) return fastZombie.enemyData;

        return tankZombie.enemyData;
    }

    private void UpdateProbabilities(int wave)
    {
        if (calculatedWave == wave && calculatedHardDifficulty == GameSettings.isHardDifficulty) return;

        calculatedWave = wave;
        calculatedHardDifficulty = GameSettings.isHardDifficulty;

        float normalValue = CalculateGaussian(wave, normalZombie);
        float bruteValue = CalculateGaussian(wave, bruteZombie);
        float fastValue = CalculateGaussian(wave, fastZombie);
        float tankValue = CalculateGaussian(wave, tankZombie);

        float totalValue = normalValue + bruteValue + fastValue + tankValue;

        currentNormalProbability = normalValue / totalValue;
        currentBruteProbability = bruteValue / totalValue;
        currentFastProbability = fastValue / totalValue;
        currentTankProbability = tankValue / totalValue;
    }

    private float CalculateGaussian(float wave, EnemyProbabilitySettings settings)
    {
        float difference = wave - settings.peakWave;

        return Mathf.Exp(-(difference * difference) / (2f * settings.spread * settings.spread));
    }
}