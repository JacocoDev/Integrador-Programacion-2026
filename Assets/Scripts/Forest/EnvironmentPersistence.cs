using UnityEngine;
using UnityEngine.Rendering;

public class EnvironmentPersistence : MonoBehaviour
{
    [Header("Directional Light")]
    [SerializeField] private Light directionalLight;

    private static EnvironmentPersistence persistentEnvironment;

    private Material skyboxMaterial;

    [Header("Ambient Lighting")]
    private AmbientMode ambientMode;
    private Color ambientSkyColor;
    private Color ambientEquatorColor;
    private Color ambientGroundColor;
    private Color ambientLight;
    private float ambientIntensity;

    [Header("Fog")]
    private bool fog;
    private Color fogColor;
    private FogMode fogMode;
    private float fogDensity;
    private float fogStartDistance;
    private float fogEndDistance;

    [Header("Reflections")]
    private float reflectionIntensity;
    private int reflectionBounces;

    private void Awake()
    {
        if (persistentEnvironment != null && persistentEnvironment != this)
        {
            Destroy(gameObject);
            return;
        }

        persistentEnvironment = this;

        skyboxMaterial = RenderSettings.skybox;

        ambientMode = RenderSettings.ambientMode;
        ambientSkyColor = RenderSettings.ambientSkyColor;
        ambientEquatorColor = RenderSettings.ambientEquatorColor;
        ambientGroundColor = RenderSettings.ambientGroundColor;
        ambientLight = RenderSettings.ambientLight;
        ambientIntensity = RenderSettings.ambientIntensity;

        fog = RenderSettings.fog;
        fogColor = RenderSettings.fogColor;
        fogMode = RenderSettings.fogMode;
        fogDensity = RenderSettings.fogDensity;
        fogStartDistance = RenderSettings.fogStartDistance;
        fogEndDistance = RenderSettings.fogEndDistance;

        reflectionIntensity = RenderSettings.reflectionIntensity;
        reflectionBounces = RenderSettings.reflectionBounces;

        DontDestroyOnLoad(gameObject);

        ApplyLightingSettings();
    }

    private void OnDestroy()
    {
        if (persistentEnvironment == this)
        {
            persistentEnvironment = null;
        }
    }

    public void ApplyLightingSettings()
    {
        RenderSettings.skybox = skyboxMaterial;

        RenderSettings.ambientMode = ambientMode;
        RenderSettings.ambientSkyColor = ambientSkyColor;
        RenderSettings.ambientEquatorColor = ambientEquatorColor;
        RenderSettings.ambientGroundColor = ambientGroundColor;
        RenderSettings.ambientLight = ambientLight;
        RenderSettings.ambientIntensity = ambientIntensity;

        RenderSettings.fog = fog;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = fogMode;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogStartDistance = fogStartDistance;
        RenderSettings.fogEndDistance = fogEndDistance;

        RenderSettings.reflectionIntensity = reflectionIntensity;
        RenderSettings.reflectionBounces = reflectionBounces;

        RenderSettings.sun = directionalLight;

        DynamicGI.UpdateEnvironment();
    }
}