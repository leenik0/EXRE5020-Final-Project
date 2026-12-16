using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUDController : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Countdown countdown;
    [SerializeField] private Transform playerHead;

    [Header("UI References")]
    [SerializeField] private GameObject hudCanvas;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image stabilityBarFill;
    [SerializeField] private Image[] puzzleIndicators;
    [SerializeField] private TextMeshProUGUI progressText;

    [Header("Positioning")]
    [SerializeField] private float distanceFromPlayer = 1.2f;
    [SerializeField] private float heightOffset = -0.55f;
    [SerializeField] private float menuTilt = 25f;
    [SerializeField] private float followSpeed = 2.5f;

    [Header("Colors")]
    [SerializeField] private Color stabilityColor =
        new Color32(168, 85, 247, 255);

    [SerializeField] private Color warningColor =
        new Color32(239, 68, 68, 255);

    [SerializeField] private Color incompleteColor =
        new Color32(102, 85, 118, 255);

    [SerializeField] private float warningThreshold = 30f;

    [Header("HUD Layout")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform stabilityBarBackground;
    [SerializeField] private GameObject stabilityLabel;
    [SerializeField] private GameObject puzzleProgress;

    private bool isCompact;

    private void Start()
    {
        hudCanvas.SetActive(false);
    }

    private void LateUpdate()
    {
        bool isPlaying = gameManager.CurrentState ==
            GameManager.GameState.Playing;

        if (!isPlaying)
        {
            hudCanvas.SetActive(false);
            return;
        }

        Transform anchor = gameManager.ActivePuzzleHUDAnchor;

        if (anchor != null)
        {
            transform.SetPositionAndRotation(
                anchor.position,
                anchor.rotation);
        }
        else
        {
            PositionHUD(!hudCanvas.activeSelf);
        }

        hudCanvas.SetActive(true);

        UpdateTimer();
        UpdateProgress();
        UpdateHUDLayout();
    }

    private void UpdateTimer()
    {
        float remaining = countdown.TimeRemaining;

        int totalSeconds = Mathf.CeilToInt(remaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";

        float percentage = countdown.GameDuration > 0f
            ? Mathf.Clamp01(remaining / countdown.GameDuration)
            : 0f;

        stabilityBarFill.rectTransform.localScale =
            new Vector3(percentage, 1f, 1f);

        bool isWarning = remaining <= warningThreshold;

        stabilityBarFill.color = isWarning
            ? warningColor : stabilityColor;

        timerText.color = isWarning
            ? warningColor : Color.white;
    }

    private void UpdateProgress()
    {
        int completed = gameManager.CompletedPuzzleCount;
        int total = gameManager.TotalPuzzleCount;

        progressText.text =
            $"{completed} / {total} fractures repaired";

        for (int i = 0; i < puzzleIndicators.Length; i++)
        {
            puzzleIndicators[i].color = i < completed
                ? stabilityColor : incompleteColor;
        }
    }

    private void PositionHUD(bool immediate)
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

    private void UpdateHUDLayout()
    {
        bool shouldBeCompact = gameManager.IsPuzzleActive;

        if (isCompact == shouldBeCompact)
            return;

        isCompact = shouldBeCompact;

        stabilityLabel.SetActive(!isCompact);
        puzzleProgress.SetActive(!isCompact);

        if (isCompact)
        {
            // Compact layout
            background.sizeDelta = new Vector2(180, 80);
            background.anchoredPosition = Vector2.zero;

            timerText.rectTransform.sizeDelta =
                new Vector2(150, 45);

            timerText.rectTransform.anchoredPosition =
                new Vector2(0, 13);

            timerText.alignment = TextAlignmentOptions.Center;

            stabilityBarBackground.sizeDelta =
                new Vector2(150, 8);

            stabilityBarBackground.anchoredPosition =
                new Vector2(0, -22);
        }
        else
        {
            // Full layout
            background.sizeDelta = new Vector2(500, 160);
            background.anchoredPosition = Vector2.zero;

            timerText.rectTransform.sizeDelta =
                new Vector2(130, 50);

            timerText.rectTransform.anchoredPosition =
                new Vector2(165, 48);

            timerText.alignment = TextAlignmentOptions.Right;

            stabilityBarBackground.sizeDelta =
                new Vector2(460, 12);

            stabilityBarBackground.anchoredPosition =
                Vector2.zero;
        }
    }
}