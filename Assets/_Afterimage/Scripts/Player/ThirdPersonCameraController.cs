
using UnityEngine;

public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private Vector3 targetOffset =
        new Vector3(0f, 1.5f, 0f);

    [SerializeField] private float distance = 4f;
    [SerializeField] private float sensitivity = 3f;
    [SerializeField] private float minimumPitch = -10f;
    [SerializeField] private float maximumPitch = 55f;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        yaw = target != null ? target.eulerAngles.y : 0f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        yaw += Input.GetAxis("Mouse X") * sensitivity;

        pitch -= Input.GetAxis("Mouse Y") * sensitivity;

        pitch = Mathf.Clamp(
            pitch,
            minimumPitch,
            maximumPitch
        );

        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        Vector3 focusPosition =
            target.position + targetOffset;

        Vector3 desiredPosition =
            focusPosition - rotation * Vector3.forward * distance;

        transform.position = desiredPosition;
        transform.rotation = rotation;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
