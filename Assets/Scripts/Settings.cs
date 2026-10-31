using UnityEngine;

public static class Settings
{
    private static string sensitivityKey = "Sensitivity";

    private static string masterVolumeKey = "MasterVolume";
    private static string playerVolumeKey = "PlayerVolume";
    private static string shotgunVolumeKey = "ShotgunVolume";
    private static string zombiesVolumeKey = "ZombiesVolume";
    private static string wavesVolumeKey = "WavesVolume";
    private static string uiVolumeKey = "UIVolume";
    private static string ambientVolumeKey = "AmbientVolume";

    private static int defaultSensitivity = 5;

    private static int defaultMasterVolume = 10;
    private static int defaultPlayerVolume = 10;
    private static int defaultShotgunVolume = 10;
    private static int defaultZombiesVolume = 10;
    private static int defaultWavesVolume = 10;
    private static int defaultUIVolume = 10;
    private static int defaultAmbientVolume = 10;

    public static int GetSensitivity()
    {
        return PlayerPrefs.GetInt(
            sensitivityKey,
            defaultSensitivity
        );
    }

    public static int GetMasterVolume()
    {
        return PlayerPrefs.GetInt(
            masterVolumeKey,
            defaultMasterVolume
        );
    }

    public static int GetPlayerVolume()
    {
        return PlayerPrefs.GetInt(
            playerVolumeKey,
            defaultPlayerVolume
        );
    }

    public static int GetShotgunVolume()
    {
        return PlayerPrefs.GetInt(
            shotgunVolumeKey,
            defaultShotgunVolume
        );
    }

    public static int GetZombiesVolume()
    {
        return PlayerPrefs.GetInt(
            zombiesVolumeKey,
            defaultZombiesVolume
        );
    }

    public static int GetWavesVolume()
    {
        return PlayerPrefs.GetInt(
            wavesVolumeKey,
            defaultWavesVolume
        );
    }

    public static int GetUIVolume()
    {
        return PlayerPrefs.GetInt(
            uiVolumeKey,
            defaultUIVolume
        );
    }

    public static int GetAmbientVolume()
    {
        return PlayerPrefs.GetInt(
            ambientVolumeKey,
            defaultAmbientVolume
        );
    }

    public static void SetSensitivity(int value)
    {
        PlayerPrefs.SetInt(sensitivityKey, value);
        PlayerPrefs.Save();
    }

    public static void SetMasterVolume(int value)
    {
        PlayerPrefs.SetInt(masterVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetPlayerVolume(int value)
    {
        PlayerPrefs.SetInt(playerVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetShotgunVolume(int value)
    {
        PlayerPrefs.SetInt(shotgunVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetZombiesVolume(int value)
    {
        PlayerPrefs.SetInt(zombiesVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetWavesVolume(int value)
    {
        PlayerPrefs.SetInt(wavesVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetUIVolume(int value)
    {
        PlayerPrefs.SetInt(uiVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetAmbientVolume(int value)
    {
        PlayerPrefs.SetInt(ambientVolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void ResetSettings()
    {
        PlayerPrefs.SetInt(
            sensitivityKey,
            defaultSensitivity
        );

        PlayerPrefs.SetInt(
            masterVolumeKey,
            defaultMasterVolume
        );

        PlayerPrefs.SetInt(
            playerVolumeKey,
            defaultPlayerVolume
        );

        PlayerPrefs.SetInt(
            shotgunVolumeKey,
            defaultShotgunVolume
        );

        PlayerPrefs.SetInt(
            zombiesVolumeKey,
            defaultZombiesVolume
        );

        PlayerPrefs.SetInt(
            wavesVolumeKey,
            defaultWavesVolume
        );

        PlayerPrefs.SetInt(
            uiVolumeKey,
            defaultUIVolume
        );

        PlayerPrefs.SetInt(
            ambientVolumeKey,
            defaultAmbientVolume
        );

        PlayerPrefs.Save();
    }
}