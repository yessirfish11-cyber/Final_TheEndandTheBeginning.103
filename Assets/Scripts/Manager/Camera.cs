using UnityEngine;

public class Camera : MonoBehaviour
{
    [Header("Look/Orbit Settings")]
    [Tooltip("ความเร็วในการหมุนกล้อง")]
    public float lookSensitivity = 500f;
    [Tooltip("ความเร็วในการหน่วงการหมุน (ทำให้สมูท)")]
    public float rotationSmoothness = 0.1f;
    [Tooltip("ขีดจำกัดการเงย/ก้มของกล้อง (แกน X)")]
    public float verticalLookLimit = 80f;

    private float rotationX = 0f;
    private float rotationY = 0f;
    private float targetRotationX = 0f;
    private float targetRotationY = 0f;
    private Vector3 currentRotationVelocity;

    // --- Follow Settings --- 
    [Header("Follow Settings")]
    [Tooltip("Target (Player) ที่กล้องจะตาม")]
    public Transform playerTarget;
    [Tooltip("เวลาในการหน่วงการตามตำแหน่ง (ยิ่งน้อยยิ่งติดตัว)")]
    public float followSmoothTime = 0.1f;

    private Vector3 currentFollowVelocity;
    private Transform cameraTransform;

    void Start()
    {
        cameraTransform = transform.GetChild(0);
        rotationY = transform.eulerAngles.y;
        targetRotationY = rotationY;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        else
        {
            if (Cursor.lockState != CursorLockMode.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }

    void LateUpdate()
    {
        if (playerTarget == null || cameraTransform == null) return;

        HandleCameraFollow();

        if (Input.GetMouseButton(1))
        {
            HandleCameraOrbit();
        }
    }

    void HandleCameraFollow()
    {
        Vector3 desiredPosition = playerTarget.position;
        transform.position = Vector3.SmoothDamp(transform.position,
                                                desiredPosition,
                                                ref currentFollowVelocity,
                                                followSmoothTime);
    }


    void HandleCameraOrbit()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity * Time.deltaTime;

        targetRotationY += mouseX;
        targetRotationX -= mouseY;

        targetRotationX = Mathf.Clamp(targetRotationX, -verticalLookLimit, verticalLookLimit);

        rotationX = Mathf.SmoothDamp(rotationX, targetRotationX, ref currentRotationVelocity.x, rotationSmoothness);
        rotationY = Mathf.SmoothDamp(rotationY, targetRotationY, ref currentRotationVelocity.y, rotationSmoothness);
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);
        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }
}
