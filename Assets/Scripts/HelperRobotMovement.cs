using UnityEngine;

public class HelperRobotMovement : MonoBehaviour
{

    public enum RobotState
        {
            Following,
            Assisting
        }

    [SerializeField] private RobotState currentState = RobotState.Following;
    [SerializeField] private Transform playerHead;
    [SerializeField] private HelperPuzzleDisplay helperPuzzleDisplay;
    [SerializeField] private Camera playerCamera;
    

    [Header("Follow Settings")]
    [SerializeField] private float sideOffset = 0.8f;
    [SerializeField] private float forwardOffset = 1.2f;
    [SerializeField] private float heightOffset = -0.2f;

    [Header("Movement Settings")]
    [SerializeField] private float movementSmoothTime = 0.5f;
    [SerializeField] private float rotationSpeed = 120f;

    [Header("Tag Along Settings")]
    [SerializeField] private float preferredDistance = 1.2f;
    [SerializeField] private float preferredAngle = 30f;
    [SerializeField] private float angularTolerance = 15f;
    [SerializeField] private float distanceTolerance = 0.3f;
    [SerializeField] private float verticalOffset = -0.25f;
    [SerializeField] private float verticalTolerance = 0.3f;
    [SerializeField] private float tagAlongSmoothTime = 0.35f;
    [SerializeField] private float tagAlongMaxSpeed = 2.5f;
    [SerializeField] private float repositionDelay = 0.75f;

    private Transform assistAnchor;
    private Vector3 velocity;

    private Vector3 tagAlongVelocity;
    private bool isReturningToZone;
    private float outOfViewTimer = 0f;


    void LateUpdate()
    {
        if (playerHead == null)
        return;

    // Keep the robot stationary while holding a puzzle piece
        if (currentState == RobotState.Assisting &&
            helperPuzzleDisplay != null &&
            helperPuzzleDisplay.IsHoldingPiece)
        {
            velocity = Vector3.zero;
            tagAlongVelocity = Vector3.zero;
            isReturningToZone = false;
            return;
        }

        Quaternion targetRotation = transform.rotation;

        if (currentState == RobotState.Assisting && assistAnchor != null)
        {
            // Reset tag-along movement
            tagAlongVelocity = Vector3.zero;
            isReturningToZone = false;

            // Existing assistance movement
                transform.position = Vector3.SmoothDamp(
                transform.position,
                assistAnchor.position,
                ref velocity,
                movementSmoothTime
            );

            targetRotation = assistAnchor.rotation;
        }
        else
        {
            // Reset assistance movement velocity
            velocity = Vector3.zero;

            // New tag-along movement
            UpdateTagAlong(playerHead);

            // Face the player
            Vector3 direction = playerHead.position
                                - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                targetRotation = Quaternion.LookRotation(direction);
            }
        }

        // Smooth rotation
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void EnterAssistanceMode(Transform anchor)
    {

        outOfViewTimer = 0f;
        
        if (anchor == null)
            return;

        assistAnchor = anchor;
        currentState = RobotState.Assisting;

        Debug.Log("Helper entered assistance mode");
    }

    public void ExitAssistanceMode()
    {
        currentState = RobotState.Following;

        Debug.Log("Helper resumed following");
    }

    private Vector3 GetTagAlongPosition(Transform playerHead)
    {
        Vector3 forward = playerHead.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 direction = Quaternion.AngleAxis(
            preferredAngle, Vector3.up) * forward;

        Vector3 targetPosition = playerHead.position
            + direction * preferredDistance;

        targetPosition.y = playerHead.position.y
            + verticalOffset;

        return targetPosition;
    }

    private bool IsRobotVisible()
    {
        Vector3 viewportPosition =
            playerCamera.WorldToViewportPoint(transform.position);

        return viewportPosition.z > 0f
            && viewportPosition.x >= 0f
            && viewportPosition.x <= 1f
            && viewportPosition.y >= 0f
            && viewportPosition.y <= 1f;
    }

    private void UpdateTagAlong(Transform playerHead)
    {
        if (playerCamera == null)
            return;

        bool isVisible = IsRobotVisible();

        // Track how long the robot has been out of view
        if (isVisible)
        {
            outOfViewTimer = 0f;
        }
        else
        {
            outOfViewTimer += Time.deltaTime;
        }

        Vector3 offset = transform.position - playerHead.position;

        Vector3 horizontalOffset = offset;
        horizontalOffset.y = 0f;

        float currentDistance = horizontalOffset.magnitude;

        Vector3 targetPosition;

        bool shouldReposition = !isVisible &&
            outOfViewTimer >= repositionDelay;

        if (!shouldReposition && currentDistance > 0.001f)
        {
            bool correctDistance = Mathf.Abs(
                currentDistance - preferredDistance) <= distanceTolerance;

            bool correctHeight = Mathf.Abs(
                offset.y - verticalOffset) <= verticalTolerance;

            if (correctDistance && correctHeight)
            {
                tagAlongVelocity = Vector3.zero;
                return;
            }

            // Maintain distance and height without changing bearing
            Vector3 direction = horizontalOffset.normalized;

            targetPosition = playerHead.position
                + direction * preferredDistance
                + Vector3.up * verticalOffset;
        }
        else
        {
            // Return to the player's field of view
            targetPosition = GetTagAlongPosition(playerHead);
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref tagAlongVelocity,
            tagAlongSmoothTime,
            tagAlongMaxSpeed
        );
    }
}