
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Camera Transition")]
    [SerializeField] private float cameraRotationDuration = 0.8f;

    private ForestEnvironmentPersistence environment;
    private float currentAngle;
    private bool isTransitioning;

    public bool IsTransitioning
    {
        get { return isTransitioning; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        environment = GetComponent<ForestEnvironmentPersistence>();
        currentAngle = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void HandleOption(MenuOption option)
    {
        if (isTransitioning)
        {
            return;
        }

        float rotationDelta = 0f;

        if (option.RotateCamera)
        {
            rotationDelta = option.CameraTargetY;
        }

        if (option.SelectedAction == MenuOption.ActionType.LoadScene)
        {
            isTransitioning = true;

            StartCoroutine(
                TransitionToScene(option.SceneName, rotationDelta)
            );

            return;
        }

        if (option.SelectedAction == MenuOption.ActionType.QuitGame)
        {
            isTransitioning = true;
            StartCoroutine(QuitGame(rotationDelta));
        }
    }

    private IEnumerator TransitionToScene(
        string sceneName,
        float rotationDelta)
    {
        Scene previousScene = SceneManager.GetActiveScene();

        SceneTransitionTarget currentTarget =
            FindTransitionTarget(previousScene);

        // Sincronizar el ángulo con la orientación real de la cámara.
        currentAngle = currentTarget.RotationTarget.localEulerAngles.y;

        float startAngle = currentAngle;
        float firstTargetAngle = startAngle + rotationDelta;

        AsyncOperation operation = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Additive
        );

        operation.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (elapsedTime < cameraRotationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = 1f;

            if (cameraRotationDuration > 0f)
            {
                progress = Mathf.Clamp01(
                    elapsedTime / cameraRotationDuration
                );
            }

            float angle = Mathf.Lerp(
                startAngle,
                firstTargetAngle,
                progress
            );

            SetTargetAngle(
                currentTarget.RotationTarget,
                angle
            );

            yield return null;
        }

        SetTargetAngle(
            currentTarget.RotationTarget,
            firstTargetAngle
        );

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }

        Scene nextScene = SceneManager.GetSceneByName(sceneName);

        SceneTransitionTarget nextTarget =
            FindTransitionTarget(nextScene);

        nextTarget.SetTransitionActive(true);

        SetTargetAngle(
            nextTarget.RotationTarget,
            firstTargetAngle
        );

        currentTarget.TransitionCamera.enabled = false;
        nextTarget.TransitionCamera.enabled = true;

        SceneManager.SetActiveScene(nextScene);

        environment.ApplyLightingSettings();

        SceneManager.UnloadSceneAsync(previousScene);

        float secondStartAngle = firstTargetAngle;
        float finalTargetAngle = firstTargetAngle + rotationDelta;

        elapsedTime = 0f;

        while (elapsedTime < cameraRotationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = 1f;

            if (cameraRotationDuration > 0f)
            {
                progress = Mathf.Clamp01(
                    elapsedTime / cameraRotationDuration
                );
            }

            float angle = Mathf.Lerp(
                secondStartAngle,
                finalTargetAngle,
                progress
            );

            SetTargetAngle(
                nextTarget.RotationTarget,
                angle
            );

            yield return null;
        }

        SetTargetAngle(
            nextTarget.RotationTarget,
            finalTargetAngle
        );

        currentAngle = finalTargetAngle;

        nextTarget.SetTransitionActive(false);

        isTransitioning = false;
    }

    private IEnumerator QuitGame(float rotationDelta)
    {
        if (rotationDelta != 0f)
        {
            SceneTransitionTarget currentTarget =
                FindTransitionTarget(SceneManager.GetActiveScene());

            currentAngle =
                currentTarget.RotationTarget.localEulerAngles.y;

            currentTarget.SetTransitionActive(true);

            float startAngle = currentAngle;
            float finalTargetAngle = startAngle + rotationDelta;
            float elapsedTime = 0f;

            while (elapsedTime < cameraRotationDuration)
            {
                elapsedTime += Time.deltaTime;

                float progress = 1f;

                if (cameraRotationDuration > 0f)
                {
                    progress = Mathf.Clamp01(
                        elapsedTime / cameraRotationDuration
                    );
                }

                float angle = Mathf.Lerp(
                    startAngle,
                    finalTargetAngle,
                    progress
                );

                SetTargetAngle(
                    currentTarget.RotationTarget,
                    angle
                );

                yield return null;
            }

            SetTargetAngle(
                currentTarget.RotationTarget,
                finalTargetAngle
            );

            currentAngle = finalTargetAngle;

            currentTarget.SetTransitionActive(false);
        }

        Application.Quit();
    }

    private SceneTransitionTarget FindTransitionTarget(Scene scene)
    {
        GameObject[] rootObjects = scene.GetRootGameObjects();

        for (int i = 0; i < rootObjects.Length; i++)
        {
            SceneTransitionTarget target =
                rootObjects[i].GetComponentInChildren<SceneTransitionTarget>(true);

            if (target != null)
            {
                return target;
            }
        }

        return null;
    }

    private void SetTargetAngle(Transform target, float angle)
    {
        Vector3 eulerAngles = target.localEulerAngles;
        eulerAngles.y = angle;
        target.localEulerAngles = eulerAngles;
    }
}
