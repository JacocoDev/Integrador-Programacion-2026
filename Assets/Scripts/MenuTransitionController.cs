using UnityEngine;

public class MenuTransitionController : MonoBehaviour
{
    [Header("Cartel Physics")]
    [SerializeField] private float impulseForce = 5f;
    [SerializeField] private float upwardForce = 20f;
    [SerializeField] private float rotationForce = 5f;

    [Header("Transition")]
    [SerializeField] private Transform mainCamera;
    public float cameraRotationDelay = 0.5f;

    public void StartPanelTransition(MenuOption selectedOption)
    {
        Rigidbody panelRigidbody = selectedOption.panelRigidbody;

        panelRigidbody.isKinematic = false;
        panelRigidbody.useGravity = true;

        Vector3 launchDirection = mainCamera.forward * impulseForce + Vector3.up * upwardForce;

        Vector3 rotationDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));

        panelRigidbody.AddForce(launchDirection, ForceMode.Impulse);
        panelRigidbody.AddTorque(rotationDirection * rotationForce, ForceMode.Impulse);
    }
}