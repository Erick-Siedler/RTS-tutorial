using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(
            mainCamera.transform.forward,
            Vector3.up
        );
    }
}