using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        WaitingToStart,
        Preparing,
        Playing,
        Victory,
        Defeat
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState =
        GameState.WaitingToStart;

    [Header("Puzzle Progression")]
    [SerializeField] private GameObject[] crackTemplates;
    private int completedPuzzleCount = 0;
    public int CompletedPuzzleCount => completedPuzzleCount;
    public int TotalPuzzleCount => crackTemplates.Length;

    [Header("Game Dialogue")]
    [SerializeField] private HelperDialogue helperDialogue;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip defeatClip;

    private GameObject activeCrack;
    private int currentPuzzleIndex = 0;

    public GameState CurrentState => currentState;
    

    [Header("Portal Placement")]
    [SerializeField] private Transform playerHead;

    [SerializeField] private Vector2[] portalOffsets =
    {
        new Vector2(0f, 3f),
        new Vector2(0f, -1f),
        new Vector2(1.5f, -1f)
    };

    private Vector3 startPosition;
    private Vector3 startForward;
    private Vector3 startRight;

    [Header("Game Rules")]
    [SerializeField] private Countdown countdown;
    [SerializeField] private HelperRobotMovement helperRobot;
    [SerializeField] private HelperPuzzleDisplay helperPuzzleDisplay;

    [Header("Player Preparation")]
    [SerializeField] private float preparationDuration = 3f;

    private float preparationTimeRemaining;

    public float PreparationTimeRemaining => preparationTimeRemaining;

    private void Start()
    {
        currentState = GameState.WaitingToStart;

        helperRobot.gameObject.SetActive(false);
    }

   [ContextMenu("Test Start Game")]
    private void TestStartGame()
    {
        if (Application.isPlaying)
        {
            BeginPreparation();
        }
    }

    //[ContextMenu("Test Start Game")]
    public void StartGame()
    {
        if (!Application.isPlaying)
            return;

        if (currentState != GameState.WaitingToStart)
            return;

        if (playerHead == null ||
            crackTemplates == null ||
            crackTemplates.Length == 0 ||
            portalOffsets == null ||
            portalOffsets.Length != crackTemplates.Length)
        {
            Debug.LogError("Game setup is incomplete!");
            return;
        }

        foreach (GameObject template in crackTemplates)
        {
            if (template == null)
            {
                Debug.LogError("Missing crack template!");
                return;
            }
        }

        startPosition = playerHead.position;

        startForward = Vector3.ProjectOnPlane(
            playerHead.forward, Vector3.up).normalized;

        if (startForward.sqrMagnitude < 0.001f)
            return;

        startRight = Vector3.Cross(
            Vector3.up, startForward).normalized;

        currentState = GameState.Playing;
        helperRobot.gameObject.SetActive(true);
        currentPuzzleIndex = 0;
        completedPuzzleCount = 0;

        SpawnCurrentCrack();
        countdown.ResetTimer();
        countdown.StartTimer();

        Debug.Log("Game Started!");
    }

    private void SpawnCurrentCrack()
    {
        GameObject template = crackTemplates[currentPuzzleIndex];
        Vector2 offset = portalOffsets[currentPuzzleIndex];

        Vector3 spawnPosition = startPosition
            + startRight * offset.x
            + startForward * offset.y;

        spawnPosition.y = template.transform.position.y;

        activeCrack = Instantiate(
            template,
            spawnPosition,
            template.transform.rotation
        );

        CrackDiscovery discovery =
            activeCrack.GetComponentInChildren<CrackDiscovery>(true);

        if (discovery != null)
        {
            Vector3 correction =
                spawnPosition - discovery.transform.position;

            correction.y = 0f;

            activeCrack.transform.position += correction;
        }

        PuzzleBehavior puzzle =
            activeCrack.GetComponentInChildren<PuzzleBehavior>(true);

        if (puzzle != null)
        {
            puzzle.OnPuzzleCompleted.AddListener(OnPuzzleCompleted);
        }
        else
        {
            Debug.LogError("Puzzle Behavior not found!");
        }

        activeCrack.SetActive(true);

        Debug.Log($"Spawned Puzzle {currentPuzzleIndex + 1}");
    }

    private void OnPuzzleCompleted()
    {
        if (currentState != GameState.Playing)
            return;

        completedPuzzleCount++;

        Debug.Log($"Puzzle {currentPuzzleIndex + 1} Completed!");

        if (currentPuzzleIndex == crackTemplates.Length - 1)
        {
            currentState = GameState.Victory;
            countdown.PauseTimer();

            StartCoroutine(PlayVictoryDialogue());

            Debug.Log("Victory! All puzzles completed!");
            return;
        }

        StartCoroutine(ProgressToNextPuzzle());
    }

    private IEnumerator PlayVictoryDialogue()
    {
        // Wait for the final portal to close.
        yield return new WaitUntil(() => activeCrack == null);

        // Allow the current voice line to finish.
        yield return new WaitUntil(() =>
            !helperDialogue.IsPlaying);

        helperDialogue.PlayDialogue(
            victoryClip,
            HelperDialogue.DialoguePriority.High);
    }

    private IEnumerator ProgressToNextPuzzle()
    {
        // Wait until the previous portal finishes closing
        // and destroys itself.
        yield return new WaitUntil(() => activeCrack == null);

        if (currentState != GameState.Playing)
            yield break;

        currentPuzzleIndex++;

        if (currentPuzzleIndex >= crackTemplates.Length)
        {
            currentState = GameState.Victory;

            Debug.Log("Victory! All puzzles completed!");
            yield break;
        }

        SpawnCurrentCrack();
    }

    public void OnTimerFinished()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Defeat;

        StopAllCoroutines();
        countdown.PauseTimer();

        helperPuzzleDisplay?.ClearPieces();
        helperRobot?.ExitAssistanceMode();

        if (activeCrack != null)
        {
            activeCrack.SetActive(false);
            Destroy(activeCrack);
            activeCrack = null;
        }

        Debug.Log("Defeat! Time has expired!");

        helperDialogue?.PlayDialogue(
            defeatClip,
            HelperDialogue.DialoguePriority.High);
    }

    public void BeginPreparation()
    {
        if (currentState != GameState.WaitingToStart)
            return;

        currentState = GameState.Preparing;

        StartCoroutine(PreparationRoutine());
    }

    public bool IsPuzzleActive
    {
        get
        {
            if (activeCrack == null)
                return false;

            CrackOpening crackOpening =
                activeCrack.GetComponentInChildren<CrackOpening>();

            return crackOpening != null && crackOpening.IsOpen;
        }
    }

    public Transform ActivePuzzleHUDAnchor
    {
        get
        {
            if (activeCrack == null)
                return null;

            CrackOpening crackOpening =
                activeCrack.GetComponentInChildren<CrackOpening>();

            if (crackOpening == null || !crackOpening.IsOpen)
                return null;

            return crackOpening.HUDAnchor;
        }
    }

    private IEnumerator PreparationRoutine()
    {
        preparationTimeRemaining = preparationDuration;

        while (preparationTimeRemaining > 0f)
        {
            preparationTimeRemaining = Mathf.Max(
                0f,
                preparationTimeRemaining - Time.deltaTime
            );

            yield return null;
        }

        currentState = GameState.WaitingToStart;

        StartGame();
    }

    public void RestartGame()
    {
        if (currentState != GameState.Victory &&
            currentState != GameState.Defeat)
            return;

        StopAllCoroutines();

        // Clear any remaining puzzle objects.
        helperPuzzleDisplay?.ClearPieces();
        helperRobot?.ExitAssistanceMode();
        helperRobot.gameObject.SetActive(false);

        if (activeCrack != null)
        {
            activeCrack.SetActive(false);
            Destroy(activeCrack);
            activeCrack = null;
        }

        // Reset game progression.
        currentPuzzleIndex = 0;
        completedPuzzleCount = 0;

        // Reset the timers.
        countdown.ResetTimer();
        preparationTimeRemaining = 0f;

        currentState = GameState.WaitingToStart;

        Debug.Log("Game Reset!");
    }

}