using UnityEngine;

public static class Settings
{
    private static float defaultSensitivity = 5f;

    private static float defaultMasterVolume = 10f;
    private static float defaultPlayerVolume = 10f;
    private static float defaultShotgunVolume = 10f;
    private static float defaultZombiesVolume = 10f;
    private static float defaultWavesVolume = 10f;
    private static float defaultUIVolume = 10f;
    private static float defaultAmbientVolume = 10f;

    public static float GetFloat(string key)
    {
        switch (key)
        {
            case "Sensitivity":
                return PlayerPrefs.GetFloat("Sensitivity", defaultSensitivity);

            case "MasterVolume":
                return PlayerPrefs.GetFloat("MasterVolume", defaultMasterVolume);

            case "PlayerVolume":
                return PlayerPrefs.GetFloat("PlayerVolume", defaultPlayerVolume);

            case "ShotgunVolume":
                return PlayerPrefs.GetFloat("ShotgunVolume", defaultShotgunVolume);

            case "ZombiesVolume":
                return PlayerPrefs.GetFloat("ZombiesVolume", defaultZombiesVolume);

            case "WavesVolume":
                return PlayerPrefs.GetFloat("WavesVolume", defaultWavesVolume);

            case "UIVolume":
                return PlayerPrefs.GetFloat("UIVolume", defaultUIVolume);

            case "AmbientVolume":
                return PlayerPrefs.GetFloat("AmbientVolume", defaultAmbientVolume);
        }

        return 0f;
    }

    public static void SetFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public static void ResetSettings()
    {
        PlayerPrefs.SetFloat("Sensitivity", defaultSensitivity);

        PlayerPrefs.SetFloat("MasterVolume", defaultMasterVolume);
        PlayerPrefs.SetFloat("PlayerVolume", defaultPlayerVolume);
        PlayerPrefs.SetFloat("ShotgunVolume", defaultShotgunVolume);
        PlayerPrefs.SetFloat("ZombiesVolume", defaultZombiesVolume);
        PlayerPrefs.SetFloat("WavesVolume", defaultWavesVolume);
        PlayerPrefs.SetFloat("UIVolume", defaultUIVolume);
        PlayerPrefs.SetFloat("AmbientVolume", defaultAmbientVolume);

        PlayerPrefs.Save();
    }
}