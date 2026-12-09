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

    [Header("Follow Settings")]
    [SerializeField] private float sideOffset = 0.8f;
    [SerializeField] private float forwardOffset = 1.2f;
    [SerializeField] private float heightOffset = -0.2f;

    [Header("Movement Settings")]
    [SerializeField] private float movementSmoothTime = 0.5f;
    [SerializeField] private float rotationSpeed = 120f;

    [SerializeField] private HelperPuzzleDisplay helperPuzzleDisplay;

    private Transform assistAnchor;
    private Vector3 velocity;


    void LateUpdate()
    {
        if (playerHead == null)
        return;

        if (currentState == RobotState.Assisting &&
            helperPuzzleDisplay != null &&
            helperPuzzleDisplay.IsHoldingPiece)
        {
            velocity = Vector3.zero;
            return;
        }

        Vector3 targetPosition;
        Quaternion targetRotation = transform.rotation;

        if (currentState == RobotState.Assisting && assistAnchor != null)
        {
            targetPosition = assistAnchor.position;
            targetRotation = assistAnchor.rotation;
        }
        else
        {
            // Follow the player normally
            Vector3 forward = playerHead.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = Vector3.Cross(Vector3.up, forward);

            targetPosition = playerHead.position
                + forward * forwardOffset
                + right * sideOffset
                + Vector3.up * heightOffset;

            Vector3 direction = playerHead.position
                                - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                targetRotation = Quaternion.LookRotation(direction);
            }
        }

        // Smooth movement
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            movementSmoothTime
        );

        // Smooth rotation
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void EnterAssistanceMode(Transform anchor)
    {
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
}