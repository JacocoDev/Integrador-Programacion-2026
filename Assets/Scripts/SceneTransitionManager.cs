
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    private enum TransitionState
    {
        None,
        RotatingCurrentCamera,
        WaitingForSceneLoad,
        ActivatingLoadedScene,
        RotatingNextCamera,
        RotatingQuitCamera
    }

    [Header("References")]
    public EnvironmentPersistence environmentPersistence;

    [HideInInspector] public bool isTransitioning;

    private TransitionState transitionState;

    private Scene previousScene;
    private SceneTransitionTarget currentSceneTarget;
    private SceneTransitionTarget nextSceneTarget;

    private AsyncOperation sceneLoadOperation;
    private string nextSceneName;

    private Vector3 cameraRotationOffset;
    private Vector3 firstRotationTargetEuler;

    private Quaternion firstRotationTarget;

    private Transform cameraTransform;
    private Quaternion startRotation;
    private Quaternion targetRotation;

    private float cameraRotationDuration;
    private float rotationTimer;

[SerializeField] private CursorManager cursorManager;

    private void Awake()
    {
        SceneTransitionTarget currentTarget = FindSceneTransitionTarget(SceneManager.GetActiveScene());

        cursorManager.SetSceneReferences(currentTarget.sceneCamera);
    }

    private void Update()
    {
        switch (transitionState)
        {
            case TransitionState.RotatingCurrentCamera:
                if (!UpdateCameraRotation()) return;

                transitionState = TransitionState.WaitingForSceneLoad;
                break;

            case TransitionState.WaitingForSceneLoad:
                if (sceneLoadOperation.progress < 0.9f) return;

                sceneLoadOperation.allowSceneActivation = true;
                transitionState = TransitionState.ActivatingLoadedScene;
                break;

            case TransitionState.ActivatingLoadedScene:
                if (!sceneLoadOperation.isDone) return;

                ActivateLoadedScene();
                break;

            case TransitionState.RotatingNextCamera:
                if (!UpdateCameraRotation()) return;

                nextSceneTarget.SetTransitionActive(false);
                transitionState = TransitionState.None;
                isTransitioning = false;
                break;

            case TransitionState.RotatingQuitCamera:
                if (!UpdateCameraRotation()) return;

                currentSceneTarget.SetTransitionActive(false);
                transitionState = TransitionState.None;
                Application.Quit();
                break;
        }
    }

    public void HandleMenuOption(MenuOption option)
    {
        if (isTransitioning) return;

        BeginTransition(
            option.sceneName,
            option.rotateCamera,
            option.cameraTarget,
            option.cameraRotationDuration
        );
    }

    public void HandleSceneTransition(
        string sceneName,
        bool rotateCamera,
        Vector3 cameraTarget,
        float rotationDuration
    )
    {
        if (isTransitioning) return;

        BeginTransition(
            sceneName,
            rotateCamera,
            cameraTarget,
            rotationDuration
        );
    }

    private void BeginTransition(
        string sceneName,
        bool rotateCamera,
        Vector3 cameraTarget,
        float rotationDuration
    )
    {
        cameraRotationOffset = Vector3.zero;

        if (rotateCamera)
        {
            cameraRotationOffset = cameraTarget;
        }

        cameraRotationDuration = rotationDuration;

        isTransitioning = true;

        if (string.IsNullOrEmpty(sceneName))
        {
            QuitGame();
            return;
        }

        StartSceneTransition(sceneName);
    }

    private void StartSceneTransition(string sceneName)
    {
        nextSceneName = sceneName;

        previousScene = SceneManager.GetActiveScene();
        currentSceneTarget = FindSceneTransitionTarget(previousScene);

        Vector3 currentEulerAngles = currentSceneTarget.sceneCamera.transform.localEulerAngles;

        firstRotationTargetEuler = currentEulerAngles + cameraRotationOffset;
        firstRotationTarget = Quaternion.Euler(firstRotationTargetEuler);

        sceneLoadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        sceneLoadOperation.allowSceneActivation = false;

        BeginCameraRotation(
            currentSceneTarget.sceneCamera.transform,
            firstRotationTarget
        );

        transitionState = TransitionState.RotatingCurrentCamera;
    }

    private void ActivateLoadedScene()
    {
        Scene nextScene = SceneManager.GetSceneByName(nextSceneName);
        nextSceneTarget = FindSceneTransitionTarget(nextScene);

        Transform nextCameraTransform = nextSceneTarget.sceneCamera.transform;

        nextCameraTransform.localRotation = firstRotationTarget;

        nextSceneTarget.SetTransitionActive(true);

        currentSceneTarget.sceneCamera.enabled = false;
        nextSceneTarget.sceneCamera.enabled = true;

        SceneManager.SetActiveScene(nextScene);

        Time.timeScale = 1f;

        cursorManager.SetSceneReferences(nextSceneTarget.sceneCamera);

        environmentPersistence.ApplyLightingSettings();

        SceneManager.UnloadSceneAsync(previousScene);

        Vector3 nextCameraTargetEuler = firstRotationTargetEuler + cameraRotationOffset;

        BeginCameraRotation(
            nextCameraTransform,
            Quaternion.Euler(nextCameraTargetEuler)
        );

        transitionState = TransitionState.RotatingNextCamera;
    }

    private void QuitGame()
    {
        if (cameraRotationOffset == Vector3.zero)
        {
            Application.Quit();
            return;
        }

        currentSceneTarget = FindSceneTransitionTarget(SceneManager.GetActiveScene());

        currentSceneTarget.SetTransitionActive(true);

        Vector3 currentEulerAngles = currentSceneTarget.sceneCamera.transform.localEulerAngles;

        firstRotationTargetEuler = currentEulerAngles + cameraRotationOffset;
        firstRotationTarget = Quaternion.Euler(firstRotationTargetEuler);

        BeginCameraRotation(
            currentSceneTarget.sceneCamera.transform,
            firstRotationTarget
        );

        transitionState = TransitionState.RotatingQuitCamera;
    }

    private void BeginCameraRotation(Transform target, Quaternion rotation)
    {
        cameraTransform = target;
        startRotation = target.localRotation;
        targetRotation = rotation;
        rotationTimer = 0f;
    }

    private bool UpdateCameraRotation()
    {
        rotationTimer += Time.unscaledDeltaTime;

        float progress = 1f;

        if (cameraRotationDuration > 0f)
        {
            progress = Mathf.Clamp01(rotationTimer / cameraRotationDuration);
        }

        cameraTransform.localRotation = Quaternion.Slerp(
            startRotation,
            targetRotation,
            progress
        );

        return progress >= 1f;
    }

    private SceneTransitionTarget FindSceneTransitionTarget(Scene scene)
    {
        GameObject[] rootObjects = scene.GetRootGameObjects();

        for (int i = 0; i < rootObjects.Length; i++)
        {
            SceneTransitionTarget target = rootObjects[i].GetComponentInChildren<SceneTransitionTarget>(true);

            if (target != null)
            {
                return target;
            }
        }

        return null;
    }
}
