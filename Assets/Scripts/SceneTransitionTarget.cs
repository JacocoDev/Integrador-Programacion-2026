
using UnityEngine;

public class SceneTransitionTarget : MonoBehaviour
{
    [SerializeField] private Transform rotationTarget;

    [Header("Optional: Player Input")]
    [SerializeField] private Behaviour[] behavioursToDisableDuringTransition = new Behaviour[0];

    private Camera transitionCamera;

    public Transform RotationTarget
    {
        get { return rotationTarget; }
    }

    public Camera TransitionCamera
    {
        get { return transitionCamera; }
    }

    private void Awake()
    {
        transitionCamera = rotationTarget.GetComponent<Camera>();

        if (transitionCamera == null)
        {
            transitionCamera = rotationTarget.GetComponentInChildren<Camera>(true);
        }

        if (SceneTransitionManager.Instance != null
            && SceneTransitionManager.Instance.IsTransitioning)
        {
            transitionCamera.enabled = false;
        }
    }

    public void SetTransitionActive(bool active)
    {
        if (behavioursToDisableDuringTransition == null)
        {
            return;
        }

        for (int i = 0; i < behavioursToDisableDuringTransition.Length; i++)
        {
            if (behavioursToDisableDuringTransition[i] != null)
            {
                behavioursToDisableDuringTransition[i].enabled = !active;
            }
        }
    }
}
