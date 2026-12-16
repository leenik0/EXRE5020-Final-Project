using UnityEngine;
using TMPro;

public class EndMenuController : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Countdown countdown;
    [SerializeField] private Transform playerHead;

    [Header("UI References")]
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private TextMeshProUGUI resultTitle;
    [SerializeField] private TextMeshProUGUI resultsText;

    [Header("Positioning")]
    [SerializeField] private float distanceFromPlayer = 1f;
    [SerializeField] private float heightOffset = -0.55f;
    [SerializeField] private float menuTilt = 35f;
    [SerializeField] private float followSpeed = 2.5f;

    [Header("Result Colors")]
    [SerializeField] private Color victoryColor =
        new Color32(74, 222, 128, 255);

    [SerializeField] private Color defeatColor =
        new Color32(239, 68, 68, 255);

    [Header("Menu Timing")]
    [SerializeField] private float endMenuDelay = 2f;
    private float elapsedEndTime = 0f;

    private void Start()
    {
        menuCanvas.SetActive(false);
    }

    private void LateUpdate()
    {
        bool isVictory = gameManager.CurrentState ==
            GameManager.GameState.Victory;

        bool isDefeat = gameManager.CurrentState ==
            GameManager.GameState.Defeat;

        if (!isVictory && !isDefeat)
        {
            menuCanvas.SetActive(false);
            elapsedEndTime = 0f;
            return;
        }

        if (!menuCanvas.activeSelf)
        {
            elapsedEndTime += Time.unscaledDeltaTime;

            if (elapsedEndTime < endMenuDelay)
                return;

            UpdateResults(isVictory);
            PositionMenu(true);
            menuCanvas.SetActive(true);
        }

        PositionMenu(false);
    }

    private void UpdateResults(bool isVictory)
    {
        resultTitle.text = isVictory
            ? "REALITY RESTORED"
            : "REALITY COLLAPSED";

        resultTitle.color = isVictory
            ? victoryColor
            : defeatColor;

        int completed = gameManager.CompletedPuzzleCount;
        int total = gameManager.TotalPuzzleCount;

        int totalSeconds = Mathf.CeilToInt(
            countdown.TimeRemaining);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        resultsText.text =
            $"Fractures repaired\n" +
            $"<size=42><b>{completed} / {total}</b></size>\n\n" +
            $"Time remaining\n" +
            $"<size=42><b>{minutes:00}:{seconds:00}</b></size>";
    }

    private void PositionMenu(bool immediate)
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
}