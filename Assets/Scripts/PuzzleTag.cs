using UnityEngine;

public class PuzzleTag : MonoBehaviour
{
    [SerializeField] private string puzzleTag;

    public string getTag()
    {
        return puzzleTag;
    }
}
