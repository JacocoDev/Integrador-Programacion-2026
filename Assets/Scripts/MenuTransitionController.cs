
using System.Collections;
using UnityEngine;

public class MenuTransitionController : MonoBehaviour
{
    [Header("Cartel Physics")]
    [SerializeField] private float impulseForce = 3f;
    [SerializeField] private float upwardForce = 4f;
    [SerializeField] private float rotationForce = 2f;

    [Header("Transition")]
    [SerializeField] private Transform mainCamera;
    [SerializeField] private float cameraRotationDelay = 3f;

    public IEnumerator PlayTransition(MenuOption selectedOption)
    {
        Rigidbody panelRigidbody = selectedOption.PanelRigidbody;

        panelRigidbody.isKinematic = false;
        panelRigidbody.useGravity = true;

        Vector3 launchDirection =
            mainCamera.forward * impulseForce +
            Vector3.up * upwardForce;

        panelRigidbody.AddForce(
            launchDirection,
            ForceMode.Impulse
        );

        panelRigidbody.AddTorque(
            new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
            ) * rotationForce,
            ForceMode.Impulse
        );

        yield return new WaitForSeconds(cameraRotationDelay);

        selectedOption.ExecuteAction();
    }
}
