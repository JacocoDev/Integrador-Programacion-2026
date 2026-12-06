public static class GameSettings
{
    public static int sectorCount = 4;

    public static bool isHardDifficulty = false;

    public static int playerHealth = 3;

    public static float minimumSpawnDelay = 3f;
    public static float maximumSpawnDelay = 5f;

    public static void SetSectorCount(int count)
    {
        sectorCount = count;
    }

    public static void SetDifficulty(bool hard)
    {
        sectorCount = 4;
        isHardDifficulty = false;

        playerHealth = 3;

        minimumSpawnDelay = 3f;
        maximumSpawnDelay = 5f;

        isHardDifficulty = hard;

        if (hard == false) return;

        playerHealth = 1;

        minimumSpawnDelay = 1.5f;
        maximumSpawnDelay = 3f;
    }
}