using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform pivot;

    [Header("Follow")]
    [SerializeField] private float followSpeed = 12f;

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 120f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;

    private float yaw;
    private float pitch;

    private void Start()
    {
        Vector3 rigAngles = transform.eulerAngles;
        yaw = rigAngles.y;
        pitch = pivot.localEulerAngles.x;

        if (pitch > 180f)
        {
            pitch -= 360f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null || pivot == null) return;

        HandleFollow();
        HandleRotation();
    }

    private void HandleFollow()
    {
        Vector3 desiredPosition = target.position + Vector3.up * 1.5f;
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );
    }

    private void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        pivot.localRotation = Quaternion.Euler(15f, 0f, 0f);
    }
}