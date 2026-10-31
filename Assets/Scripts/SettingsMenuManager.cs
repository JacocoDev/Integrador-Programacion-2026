using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMPro.TMP_Text sensitivityText;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider playerVolumeSlider;
    [SerializeField] private Slider shotgunVolumeSlider;
    [SerializeField] private Slider zombiesVolumeSlider;
    [SerializeField] private Slider wavesVolumeSlider;
    [SerializeField] private Slider uiVolumeSlider;
    [SerializeField] private Slider ambientVolumeSlider;

    [Header("Volume Text")]
    [SerializeField] private TMPro.TMP_Text masterVolumeText;
    [SerializeField] private TMPro.TMP_Text playerVolumeText;
    [SerializeField] private TMPro.TMP_Text shotgunVolumeText;
    [SerializeField] private TMPro.TMP_Text zombiesVolumeText;
    [SerializeField] private TMPro.TMP_Text wavesVolumeText;
    [SerializeField] private TMPro.TMP_Text uiVolumeText;
    [SerializeField] private TMPro.TMP_Text ambientVolumeText;

    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;

    private bool isLoadingSettings;

    private void Awake()
    {
        ConfigureSliders();
        LoadSettings();
    }

    private void ConfigureSliders()
    {
        ConfigureSlider(sensitivitySlider);

        ConfigureSlider(masterVolumeSlider);
        ConfigureSlider(playerVolumeSlider);
        ConfigureSlider(shotgunVolumeSlider);
        ConfigureSlider(zombiesVolumeSlider);
        ConfigureSlider(wavesVolumeSlider);
        ConfigureSlider(uiVolumeSlider);
        ConfigureSlider(ambientVolumeSlider);
    }

    private void ConfigureSlider(Slider slider)
    {
        slider.minValue = 0f;
        slider.maxValue = 10f;
        slider.wholeNumbers = true;
    }

    private void LoadSettings()
    {
        isLoadingSettings = true;

        int sensitivity = Settings.GetSensitivity();

        int masterVolume = Settings.GetMasterVolume();
        int playerVolume = Settings.GetPlayerVolume();
        int shotgunVolume = Settings.GetShotgunVolume();
        int zombiesVolume = Settings.GetZombiesVolume();
        int wavesVolume = Settings.GetWavesVolume();
        int uiVolume = Settings.GetUIVolume();
        int ambientVolume = Settings.GetAmbientVolume();

        sensitivitySlider.value = sensitivity;

        masterVolumeSlider.value = masterVolume;
        playerVolumeSlider.value = playerVolume;
        shotgunVolumeSlider.value = shotgunVolume;
        zombiesVolumeSlider.value = zombiesVolume;
        wavesVolumeSlider.value = wavesVolume;
        uiVolumeSlider.value = uiVolume;
        ambientVolumeSlider.value = ambientVolume;

        isLoadingSettings = false;

        ApplyMasterVolume(masterVolume);
        ApplyPlayerVolume(playerVolume);
        ApplyShotgunVolume(shotgunVolume);
        ApplyZombiesVolume(zombiesVolume);
        ApplyWavesVolume(wavesVolume);
        ApplyUIVolume(uiVolume);
        ApplyAmbientVolume(ambientVolume);

        UpdateSensitivityText(sensitivity);

        UpdateMasterVolumeText(masterVolume);
        UpdatePlayerVolumeText(playerVolume);
        UpdateShotgunVolumeText(shotgunVolume);
        UpdateZombiesVolumeText(zombiesVolume);
        UpdateWavesVolumeText(wavesVolume);
        UpdateUIVolumeText(uiVolume);
        UpdateAmbientVolumeText(ambientVolume);
    }

    public void OnSensitivityChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int sensitivity = Mathf.RoundToInt(value);

        Settings.SetSensitivity(sensitivity);

        UpdateSensitivityText(sensitivity);
    }

    public void OnMasterVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetMasterVolume(volume);

        ApplyMasterVolume(volume);
        UpdateMasterVolumeText(volume);
    }

    public void OnPlayerVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetPlayerVolume(volume);

        ApplyPlayerVolume(volume);
        UpdatePlayerVolumeText(volume);
    }

    public void OnShotgunVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetShotgunVolume(volume);

        ApplyShotgunVolume(volume);
        UpdateShotgunVolumeText(volume);
    }

    public void OnZombiesVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetZombiesVolume(volume);

        ApplyZombiesVolume(volume);
        UpdateZombiesVolumeText(volume);
    }

    public void OnWavesVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetWavesVolume(volume);

        ApplyWavesVolume(volume);
        UpdateWavesVolumeText(volume);
    }

    public void OnUIVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetUIVolume(volume);

        ApplyUIVolume(volume);
        UpdateUIVolumeText(volume);
    }

    public void OnAmbientVolumeChanged(float value)
    {
        if (isLoadingSettings)
            return;

        int volume = Mathf.RoundToInt(value);

        Settings.SetAmbientVolume(volume);

        ApplyAmbientVolume(volume);
        UpdateAmbientVolumeText(volume);
    }

    public void RestoreDefaultSettings()
    {
        Settings.ResetSettings();

        LoadSettings();
    }

    private void ApplyMasterVolume(int value)
    {
        ApplyVolume("MasterVolume", value);
    }

    private void ApplyPlayerVolume(int value)
    {
        ApplyVolume("PlayerVolume", value);
    }

    private void ApplyShotgunVolume(int value)
    {
        ApplyVolume("ShotgunVolume", value);
    }

    private void ApplyZombiesVolume(int value)
    {
        ApplyVolume("ZombiesVolume", value);
    }

    private void ApplyWavesVolume(int value)
    {
        ApplyVolume("WavesVolume", value);
    }

    private void ApplyUIVolume(int value)
    {
        ApplyVolume("UIVolume", value);
    }

    private void ApplyAmbientVolume(int value)
    {
        ApplyVolume("AmbientVolume", value);
    }

    private void ApplyVolume(
        string parameterName,
        int value
    )
    {
        if (value <= 0)
        {
            audioMixer.SetFloat(
                parameterName,
                -80f
            );

            return;
        }

        float normalizedValue = value / 10f;

        float decibels =
            Mathf.Log10(normalizedValue) * 20f;

        audioMixer.SetFloat(
            parameterName,
            decibels
        );
    }

    private void UpdateSensitivityText(int value)
    {
        sensitivityText.text =
            "Sensibilidad: " + value;
    }

    private void UpdateMasterVolumeText(int value)
    {
        masterVolumeText.text =
            "Volumen General: " + value;
    }

    private void UpdatePlayerVolumeText(int value)
    {
        playerVolumeText.text =
            "Volumen Player: " + value;
    }

    private void UpdateShotgunVolumeText(int value)
    {
        shotgunVolumeText.text =
            "Volumen Shotgun: " + value;
    }

    private void UpdateZombiesVolumeText(int value)
    {
        zombiesVolumeText.text =
            "Volumen Zombies: " + value;
    }

    private void UpdateWavesVolumeText(int value)
    {
        wavesVolumeText.text =
            "Volumen Waves: " + value;
    }

    private void UpdateUIVolumeText(int value)
    {
        uiVolumeText.text =
            "Volumen UI: " + value;
    }

    private void UpdateAmbientVolumeText(int value)
    {
        ambientVolumeText.text =
            "Volumen Ambient: " + value;
    }

    public void OpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}