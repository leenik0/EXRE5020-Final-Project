using System;
using UnityEngine;

public class PuzzleBehavior : MonoBehaviour
{
    [SerializeField] private GameObject[] sockets;
    private int piecesCompleted = 0;
    private bool puzzleCompleted = false;

    public void addPiece()
    {
        piecesCompleted += 1;
    }

    public void removePiece()
    {
        piecesCompleted -= 1;
    }

    public bool isCompleted()
    {
        if (piecesCompleted == sockets.Length) { puzzleCompleted = true; } 
        else { puzzleCompleted = false; }

        return puzzleCompleted;
    }
}
