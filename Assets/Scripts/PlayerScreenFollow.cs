using UnityEngine;

public class PlayerScreenFollow : MonoBehaviour
{
    [Tooltip("Drag CenterEyeAnchor here")]
    public Transform headTransform;

    [Header("Positioning")]
    public float distance = 1.4f;
    public float heightOffset = -0.1f;
    [Tooltip("Horizontal angle offset in degrees (0 = center, -30 = left peripheral, 30 = right peripheral)")]
    public float peripheralAngle = 0f;

    [Header("Smoothing")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 4f;

    void LateUpdate()
    {
        if (headTransform == null) return;

        // Get horizontal forward direction (ignores looking up/down)
        Vector3 flatForward = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
        if (flatForward.sqrMagnitude < 0.001f) return;

        // Apply horizontal peripheral angle offset
        Vector3 angledDirection = Quaternion.Euler(0f, peripheralAngle, 0f) * flatForward;

        // Target position around the player
        Vector3 targetPosition = headTransform.position + (angledDirection * distance);
        targetPosition.y = headTransform.position.y + heightOffset;

        // Smoothly move the UI screen
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);

        // Rotate UI screen to face the player cleanly
        Vector3 lookDirection = transform.position - headTransform.position;
        lookDirection.y = 0f; // Keep the screen upright
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
        }
    }
}
