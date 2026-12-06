using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class VolumeSetting
{
    public string parameterName;
    public string displayName;
    public TMP_Text text;
    public Slider slider;
}

public class SettingsMenuManager : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityText;

    [Header("Volume Settings")]
    [SerializeField] private List<VolumeSetting> volumeSettings = new();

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

        for (int i = 0; i < volumeSettings.Count; i++)
        {
            ConfigureSlider(volumeSettings[i].slider);
        }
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

        float sensitivity = Settings.GetFloat("Sensitivity");
        sensitivitySlider.value = sensitivity;

        UpdateSensitivityUI(sensitivity);

        for (int i = 0; i < volumeSettings.Count; i++)
        {
            VolumeSetting setting = volumeSettings[i];
            float volume = Settings.GetFloat(setting.parameterName);

            setting.slider.value = volume;

            ApplyVolume(setting.parameterName, volume);
            UpdateVolumeUI(setting, volume);
        }

        isLoadingSettings = false;
    }

    public void OnSensitivityChanged(float value)
    {
        if (isLoadingSettings) return;

        Settings.SetFloat("Sensitivity", value);
        UpdateSensitivityUI(value);
    }

    public void OnMasterVolumeChanged(float value)
    {
        OnVolumeChanged(value, "MasterVolume");
    }

    public void OnPlayerVolumeChanged(float value)
    {
        OnVolumeChanged(value, "PlayerVolume");
    }

    public void OnShotgunVolumeChanged(float value)
    {
        OnVolumeChanged(value, "ShotgunVolume");
    }

    public void OnZombiesVolumeChanged(float value)
    {
        OnVolumeChanged(value, "ZombiesVolume");
    }

    public void OnWavesVolumeChanged(float value)
    {
        OnVolumeChanged(value, "WavesVolume");
    }

    public void OnUIVolumeChanged(float value)
    {
        OnVolumeChanged(value, "UIVolume");
    }

    public void OnAmbientVolumeChanged(float value)
    {
        OnVolumeChanged(value, "AmbientVolume");
    }

    private void OnVolumeChanged(float value, string parameterName)
    {
        if (isLoadingSettings) return;

        VolumeSetting setting = GetVolumeSetting(parameterName);

        Settings.SetFloat(parameterName, value);

        ApplyVolume(parameterName, value);
        UpdateVolumeUI(setting, value);
    }

    private VolumeSetting GetVolumeSetting(string parameterName)
    {
        for (int i = 0; i < volumeSettings.Count; i++)
        {
            if (volumeSettings[i].parameterName == parameterName)
            {
                return volumeSettings[i];
            }
        }

        return null;
    }

    private void ApplyVolume(string parameterName, float value)
    {
        if (value <= 0f)
        {
            audioMixer.SetFloat(parameterName, -80f);
            return;
        }

        float normalizedValue = value / 10f;
        float decibels = Mathf.Log10(normalizedValue) * 20f;

        audioMixer.SetFloat(parameterName, decibels);
    }

    private void UpdateSensitivityUI(float value)
    {
        sensitivityText.text = "Sensibilidad: " + value;
    }

    private void UpdateVolumeUI(VolumeSetting setting, float value)
    {
        setting.text.text = setting.displayName + ": " + value;
    }

    public void RestoreDefaultSettings()
    {
        Settings.ResetSettings();

        LoadSettings();
    }
}