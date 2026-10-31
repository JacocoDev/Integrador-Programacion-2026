
using UnityEngine;
using UnityEngine.Rendering;

public class ForestEnvironmentPersistence : MonoBehaviour
{
    public static ForestEnvironmentPersistence Instance { get; private set; }

    private Material skyboxMaterial;

    private AmbientMode ambientMode;
    private Color ambientSkyColor;
    private Color ambientEquatorColor;
    private Color ambientGroundColor;
    private Color ambientLight;
    private float ambientIntensity;

    private bool fog;
    private Color fogColor;
    private FogMode fogMode;
    private float fogDensity;
    private float fogStartDistance;
    private float fogEndDistance;

    private float reflectionIntensity;
    private int reflectionBounces;

    [SerializeField] private Light directionalLight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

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
        if (Instance == this)
        {
            Instance = null;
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
