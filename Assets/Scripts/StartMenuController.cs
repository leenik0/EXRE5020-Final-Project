using UnityEngine;
using TMPro;
using System.Collections;

public class StartMenuController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform playerHead;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private GameObject instructions;
    [SerializeField] private GameObject startButton;
    [SerializeField] private TextMeshProUGUI preparationCountdown;

    [Header("Positioning")]
    [SerializeField] private float distanceFromPlayer = 1f;
    [SerializeField] private float heightOffset = -0.55f;
    [SerializeField] private float menuTilt = 35f;
    [SerializeField] private float followSpeed = 5f;

    private bool isInitialized;

    private IEnumerator Start()
    {
        menuCanvas.SetActive(false);

        // Allow headset tracking to initialize.
        yield return new WaitForSecondsRealtime(1f);

        PositionMenu(true);

        isInitialized = true;
    }

    private void PositionMenu(bool immediate = false)
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            playerHead.forward, Vector3.up).normalized;

        if (forward.sqrMagnitude < 0.001f)
            return;

        Vector3 targetPosition = playerHead.position
            + forward * distanceFromPlayer
            + Vector3.up * heightOffset;

        Quaternion targetRotation =
            Quaternion.LookRotation(forward, Vector3.up)
            * Quaternion.Euler(menuTilt, 0f, 0f);

        float t = immediate ? 1f :
            1f - Mathf.Exp(-followSpeed * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position, targetPosition, t);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, targetRotation, t);
    }

    private void Update()
    {
        if (!isInitialized)
            return;

        switch (gameManager.CurrentState)
        {
            case GameManager.GameState.WaitingToStart:

                menuCanvas.SetActive(true);
                instructions.SetActive(true);
                startButton.SetActive(true);
                preparationCountdown.gameObject.SetActive(false);

                break;

            case GameManager.GameState.Preparing:

                menuCanvas.SetActive(true);
                instructions.SetActive(false);
                startButton.SetActive(false);
                preparationCountdown.gameObject.SetActive(true);

                int seconds = Mathf.CeilToInt(
                    gameManager.PreparationTimeRemaining);

                preparationCountdown.text =
                    $"Face the physical wall marker.\n\n" +
                    $"<size=100><b>{seconds}</b></size>\n\n" +
                    $"Remain in your starting position.";

                break;

            default:

                menuCanvas.SetActive(false);

                break;
        }
    }

    private void LateUpdate()
    {
        if (!isInitialized)
            return;

        if (gameManager.CurrentState ==
            GameManager.GameState.WaitingToStart ||
            gameManager.CurrentState ==
            GameManager.GameState.Preparing)
        {
            PositionMenu();
        }
    }
    public void OnStartPressed()
    {
        gameManager.BeginPreparation();
    }
}