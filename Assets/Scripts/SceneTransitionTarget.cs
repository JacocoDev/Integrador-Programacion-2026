using System.Collections.Generic;
using UnityEngine;

public class SceneTransitionTarget : MonoBehaviour
{
    [Header("References")]
    public Camera sceneCamera;

    [Header("Optional: Player Input")]
    [SerializeField] private List<Behaviour> behavioursToDisableDuringTransition = new();

    private void Awake()
    {
        SceneTransitionManager sceneTransitionManager = GameObject.Find("Environment").GetComponent<SceneTransitionManager>();

        if (sceneTransitionManager.isTransitioning)
        {
            sceneCamera.enabled = false;
        }
    }

    public void SetTransitionActive(bool active)
    {
        for (int i = 0; i < behavioursToDisableDuringTransition.Count; i++)
        {
            behavioursToDisableDuringTransition[i].enabled = !active;
        }
    }
}