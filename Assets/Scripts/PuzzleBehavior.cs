using System;
using UnityEngine;
using UnityEngine.Events;

public class PuzzleBehavior : MonoBehaviour
{
    [SerializeField] private GameObject[] sockets;
    [SerializeField] private UnityEvent onPuzzleCompleted;
    private int piecesCompleted = 0;
    private bool puzzleCompleted = false;

    private bool completionTriggered = false;

    public void addPiece()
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
        piecesCompleted -= 1;
        Debug.Log($"Pieces completed: {piecesCompleted}/{sockets.Length}");
    }

    public bool isCompleted()
    {
        if (piecesCompleted == sockets.Length) { puzzleCompleted = true; } 
        else { puzzleCompleted = false; }

        return puzzleCompleted;
    }
}
