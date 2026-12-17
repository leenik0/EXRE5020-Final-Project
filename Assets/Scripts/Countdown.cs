using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Countdown : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float gameDuration = 300f;

    [Header("Time Bonus Feedback")]
    [SerializeField] private TimeBonusFeedback timeBonusPrefab;
    [SerializeField] private Transform timerTextTarget;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Events")]
    public UnityEvent onTimerFinished;

    private float timeRemaining;
    private bool isRunning;

    public float TimeRemaining => timeRemaining;
    public float GameDuration => gameDuration;
    public bool IsRunning => isRunning;

    private void Start()
    {
        ResetTimer();
    }

    private void Update()
    {
        if (!isRunning)
            return;

        timeRemaining = Mathf.Max(
            0f, timeRemaining - Time.deltaTime);

        UpdateTimerDisplay();

        if (timeRemaining <= 0f)
        {
            isRunning = false;
            onTimerFinished?.Invoke();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        isRunning = false;
        timeRemaining = gameDuration;

        UpdateTimerDisplay();
    }

    public void AddTime(float seconds)
    {
        if (!isRunning) return;

        timeRemaining += seconds;
    }

    public void ShowTimeBonus(Vector3 spawnPosition)
    {
        if (timeBonusPrefab == null || timerTextTarget == null)
            return;

        TimeBonusFeedback bonus = Instantiate(
            timeBonusPrefab,
            spawnPosition,
            timerTextTarget.rotation);

        bonus.Play(timerTextTarget);
    }
}