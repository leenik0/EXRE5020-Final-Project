using UnityEngine;
using UnityEngine.Events;

public class PuzzleBehavior : MonoBehaviour
{
    [SerializeField] private PuzzleSocket[] sockets;
    [SerializeField] private UnityEvent onPuzzleCompleted;

    private int piecesCompleted = 0;
    public bool puzzleCompleted = false;
    public bool completionTriggered = false;
    public UnityEvent OnPuzzleCompleted => onPuzzleCompleted;
    public void addPiece(string tag)
    {
        piecesCompleted += 1;
        Debug.Log($"Pieces completed: {piecesCompleted}/{sockets.Length}");

        if (isCompleted() && !completionTriggered)
        {
            completionTriggered = true;
            Debug.Log("Puzzle Completed!");
            onPuzzleCompleted?.Invoke();
        }
    }

    public void removePiece()
    {
        piecesCompleted = Mathf.Max(0, piecesCompleted - 1);
        Debug.Log($"Pieces completed: {piecesCompleted}/{sockets.Length}");
    }

    public bool isCompleted()
    {
        puzzleCompleted = (piecesCompleted == sockets.Length);
        return puzzleCompleted;
    }
}
