using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class CrackOpening : MonoBehaviour
{

    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform rightEdge;
    [SerializeField] private GameObject leftGrabInteraction;
    [SerializeField] private GameObject rightGrabInteraction;

    [SerializeField] private float maxTravelDistance = 0.3f;
    [SerializeField] private float openThreshold = 0.9f;

    [SerializeField] private Transform voidSurface;

    [SerializeField] private GameObject puzzleAnchor;
    [SerializeField] private HelperRobotMovement helperRobot;
    [SerializeField] private Transform helperAssistAnchor;
    [SerializeField] private HelperPuzzleDisplay helperPuzzleDisplay;
    [SerializeField] private GameObject puzzlePiecesPrefab;

    [SerializeField] private float closingDelay = 0.75f;
    [SerializeField] private float closingDuration = 1.5f;

    [SerializeField] private MeshRenderer rimRenderer;

    [SerializeField] private MeshRenderer crackFissureRenderer;

    [SerializeField] private AudioSource portalLoopAudio;
    [SerializeField] private float portalMaxVolume = 0.5f;
    

    [Header("Helper Dialogue")]
    [SerializeField] private HelperDialogue helperDialogue;
    [SerializeField] private AudioClip completionClip;
    [SerializeField] private AudioClip puzzleInstructionsClip;

    private bool puzzleInstructionsPlayed = false;

    [Header("HUD")]
    [SerializeField] private Transform hudAnchor;
    public Transform HUDAnchor => hudAnchor;


    [Header("Audio")]

    public AudioClip audioClip;
    [SerializeField] private float closeSoundVolume = 0.5f;

    private float leftStartX;
    private float rightStartX;
    private bool isOpen = false;
    private float initialSeparation;
    private MeshRenderer voidRenderer;

    private bool isClosing = false;

    private bool waitingToReopen = false;

    private bool leftWasKinematic;
    private bool rightWasKinematic;
    public bool IsOpen => isOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftWasKinematic = leftEdge.GetComponent<Rigidbody>().isKinematic;
        rightWasKinematic = rightEdge.GetComponent<Rigidbody>().isKinematic;

        leftStartX = leftEdge.localPosition.x;
        rightStartX = rightEdge.localPosition.x;

        initialSeparation = Mathf.Abs(rightStartX - leftStartX);
        voidRenderer = voidSurface.GetComponent<MeshRenderer>();

        rimRenderer.enabled = voidRenderer.enabled;

        UpdateVoidSurface();
        puzzleAnchor.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateVoidSurface();


        if (isOpen)
            return;

        float leftDistance = leftStartX - leftEdge.localPosition.x;
        float rightDistance = rightEdge.localPosition.x - rightStartX;

        float leftProgress = Mathf.Clamp01(leftDistance / maxTravelDistance);
        float rightProgress = Mathf.Clamp01(rightDistance / maxTravelDistance);

        if (leftProgress >= openThreshold && rightProgress >= openThreshold)
        {
            isOpen = true;
            LockCrackOpen();
        

            puzzleAnchor.SetActive(true);

            helperRobot?.EnterAssistanceMode(helperAssistAnchor);

            helperPuzzleDisplay?.ShowPieces(puzzlePiecesPrefab);

            StartCoroutine(PlayPuzzleInstructions());
        }
    }

    private IEnumerator PlayPuzzleInstructions()
    {
        if (helperDialogue == null ||
            puzzleInstructionsClip == null ||
            puzzleInstructionsPlayed)
            yield break;

        // Allow previous dialogue to finish.
        yield return new WaitUntil(() =>
            !helperDialogue.IsIntroductionPending &&
            !helperDialogue.IsPlaying);

        // Ensure the instructions are still relevant.
        if (!isOpen || isClosing || waitingToReopen ||
            puzzleInstructionsPlayed)
            yield break;

        puzzleInstructionsPlayed = true;

        helperDialogue.PlayDialogue(
            puzzleInstructionsClip,
            HelperDialogue.DialoguePriority.Medium);
    }

    private void UpdateVoidSurface()
    {
        // Calculates the current gap between the edges
        float currentSeparation = rightEdge.localPosition.x - leftEdge.localPosition.x;

        // Calculates how much the gap has expanded
        float openingWidth = Mathf.Max(0f, currentSeparation - initialSeparation);

        // Expands the void horizontally 
        Vector3 scale = voidSurface.localScale;
        scale.x = Mathf.Max(openingWidth, 0.001f); // Ensure the scale doesn't go to zero
        voidSurface.localScale = scale;

        // keeps the portal in between the two edges
        Vector3 position = voidSurface.localPosition;
        position.x = (leftEdge.localPosition.x + rightEdge.localPosition.x) / 2f;

        voidSurface.localPosition = position;

        // Hide the portal when closed
        voidRenderer.enabled = openingWidth > 0.005f;
        rimRenderer.enabled = voidRenderer.enabled;

        crackFissureRenderer.enabled = !voidRenderer.enabled;

        // Calculate how open the portal is (0 to 1)
        float openAmount = Mathf.InverseLerp(
            0.005f,
            maxTravelDistance * 2f * openThreshold,
            openingWidth
        );

        // Adjust the portal sound volume
        portalLoopAudio.volume = openAmount * portalMaxVolume;

        // Start and stop the portal sound
        if (voidRenderer.enabled)
        {
            if (!portalLoopAudio.isPlaying)
                portalLoopAudio.Play();
        }
        else
        {
            portalLoopAudio.Stop();
        }
    }

    private void LockCrackOpen()
    {
        // Disable grabbing on both edges
        leftGrabInteraction.SetActive(false);
        rightGrabInteraction.SetActive(false);

        // Snap the edges to their fully open positions
        Vector3 leftPosition = leftEdge.localPosition;
        leftPosition.x = leftStartX - maxTravelDistance;
        leftEdge.localPosition = leftPosition;

        Vector3 rightPosition = rightEdge.localPosition;
        rightPosition.x = rightStartX + maxTravelDistance;
        rightEdge.localPosition = rightPosition;

        // Stop physics from moving the edges
        leftEdge.GetComponent<Rigidbody>().isKinematic = true;
        rightEdge.GetComponent<Rigidbody>().isKinematic = true;

        Debug.Log("Crack locked open");
    }

    public void ClosePortal()
    {
        if (!isOpen || isClosing || waitingToReopen)
            return;

        helperDialogue?.PlayDialogue(
            completionClip,
            HelperDialogue.DialoguePriority.Medium);

        BeginClosing(false);
    }

    public void ClosePortalForReopen()
    {
        BeginClosing(true);
    }

    private void BeginClosing(bool canReopen)
    {
        if (!isOpen || isClosing || waitingToReopen)
            return;

        isClosing = true;
        StartCoroutine(ClosePortalRoutine(canReopen));
    }

    private IEnumerator ClosePortalRoutine(bool canReopen)
    {
        if (!canReopen)
            yield return new WaitForSeconds(closingDelay);
        
        helperPuzzleDisplay?.ClearPieces();
        puzzleAnchor.SetActive(false);
        helperRobot?.ExitAssistanceMode();

        Vector3 leftFrom = leftEdge.localPosition;
        Vector3 rightFrom = rightEdge.localPosition;

        Vector3 leftTarget = leftFrom;
        leftTarget.x = leftStartX;

        Vector3 rightTarget = rightFrom;
        rightTarget.x = rightStartX;

        float elapsed = 0f;
        // The close sound plays on its own temporary source, so it is not
        // faded with the portal loop or cut off when this crack is destroyed.
        if (audioClip != null)
            AudioSource.PlayClipAtPoint(audioClip, voidSurface.position, closeSoundVolume);

        while (elapsed < closingDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / closingDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            leftEdge.localPosition = Vector3.Lerp(
                leftFrom, leftTarget, t);

            rightEdge.localPosition = Vector3.Lerp(
                rightFrom, rightTarget, t);

            UpdateVoidSurface();
            yield return null;
        }

        leftEdge.localPosition = leftTarget;
        rightEdge.localPosition = rightTarget;

        UpdateVoidSurface();

        Debug.Log("Portal Closed!");

        if (canReopen)
        {
            waitingToReopen = true;
            isClosing = false;
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    public void EnableReopening()
    {
        if (!waitingToReopen)
            return;

        leftEdge.GetComponent<Rigidbody>().isKinematic =
            leftWasKinematic;

        rightEdge.GetComponent<Rigidbody>().isKinematic =
            rightWasKinematic;

        waitingToReopen = false;
        isOpen = false;

        leftGrabInteraction.SetActive(true);
        rightGrabInteraction.SetActive(true);

        Debug.Log("Portal Ready to Reopen");
    }
}
