using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Countdown : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float timeRemaining = 300f; // 5 minutes in seconds
    [SerializeField] private bool startOnAwake = true;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Events")]
    public UnityEvent onTimerFinished;

    private bool isRunning = false;

    private void Start()
    {
        UpdateTimerDisplay(timeRemaining);
        if (startOnAwake)
        {
            isRunning = true;
        }
    }

    private void Update()
    {
        if (!isRunning) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            
            // Clamp to 0 so it never displays negative numbers
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                isRunning = false;
                onTimerFinished?.Invoke();
            }

            UpdateTimerDisplay(timeRemaining);
        }
    }

    private void UpdateTimerDisplay(float timeToDisplay)
    {
        if (timeToDisplay > 0f) 
        {
            timeToDisplay += 1f;
        }

        int minutes = Mathf.FloorToInt(timeToDisplay / 60f);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StartTimer() => isRunning = true;
    public void PauseTimer() => isRunning = false;
    public void ResetTimer()
    {
        isRunning = false;
        timeRemaining = 300f;
        UpdateTimerDisplay(timeRemaining);
    }
}
