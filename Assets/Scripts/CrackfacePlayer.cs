using UnityEngine;

public class CrackFacePlayer : MonoBehaviour
{
    [SerializeField] private Transform playerHead;
    [SerializeField] private Transform portalCenter;
    [SerializeField] private bool flipDirection = false;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationDeadZone = 20f;
    [SerializeField] private float rotationSpeed = 45f;

    private bool isLeftHeld = false;
    private bool isRightHeld = false;

    void LateUpdate()
    {
         if (isLeftHeld || isRightHeld)
        return;


        if (playerHead == null || portalCenter == null)
            return;

        Vector3 direction = playerHead.position
                            - portalCenter.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Vector3 facing = flipDirection
            ? -transform.forward
            : transform.forward;

        float angle = Vector3.SignedAngle(
            facing, direction, Vector3.up);

        // Ignore small movements within the dead zone
        if (Mathf.Abs(angle) <= rotationDeadZone)
            return;

        // Calculate how far outside the dead zone we are
        float targetAngle = angle -
            Mathf.Sign(angle) * rotationDeadZone;

        // Limit the rotation speed
        float rotationStep = Mathf.Clamp(
            targetAngle,
            -rotationSpeed * Time.deltaTime,
            rotationSpeed * Time.deltaTime
        );

        transform.RotateAround(
            portalCenter.position,
            Vector3.up,
            rotationStep
        );
    }

    public void SetLeftHeld(bool held)
    {
        isLeftHeld = held;
    }

    public void SetRightHeld(bool held)
    {
        isRightHeld = held;
    }
}