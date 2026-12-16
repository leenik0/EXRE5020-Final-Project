using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        WaitingToStart,
        Playing,
        Victory,
        Defeat
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState =
        GameState.WaitingToStart;

    [Header("Puzzle Progression")]
    [SerializeField] private GameObject[] crackTemplates;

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

    private void Start()
    {
        currentState = GameState.WaitingToStart;
    }

    [ContextMenu("Test Start Game")]
    private void TestStartGame()
    {
        if (Application.isPlaying)
        {
            Invoke(nameof(StartGame), 5f);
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
        currentPuzzleIndex = 0;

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

        Debug.Log($"Puzzle {currentPuzzleIndex + 1} Completed!");

        if (currentPuzzleIndex == crackTemplates.Length - 1)
        {
            currentState = GameState.Victory;
            countdown.PauseTimer();

            Debug.Log("Victory! All puzzles completed!");
            return;
        }

        StartCoroutine(ProgressToNextPuzzle());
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
    }

}