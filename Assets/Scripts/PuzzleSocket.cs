using Oculus.Interaction;
using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(SnapInteractable))]
public class PuzzleSocket : MonoBehaviour
{
    [SerializeField] private SnapInteractable snapInteractable;
    [SerializeField] private string requiredTag;
    [SerializeField] private PuzzleBehavior puzzleManager;
    private AudioSource audioSource;

    private bool hasCorrectPiece = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (!snapInteractable)
        {
            snapInteractable = GetComponent<SnapInteractable>();
        }
    }

    public void OnPieceSnapped()
    {
        Debug.Log("puzzle snapped!");

        if (snapInteractable == null) return;

        audioSource.Play();

        foreach (IInteractorView interactorView in snapInteractable.SelectingInteractorViews)
        {
            if (interactorView is MonoBehaviour interactorMono)
            {
                PuzzleTag pieceTag = interactorMono.GetComponentInParent<PuzzleTag>();

                if (pieceTag != null && pieceTag.getTag() == requiredTag && !hasCorrectPiece)
                {
                    hasCorrectPiece = true;

                    // Lock the piece
                    LockPiece(pieceTag.gameObject);

                    // Award additional time and show feedback
                    Countdown countdown = FindFirstObjectByType<Countdown>();

                    if (countdown != null)
                    {
                        countdown.AddTime(10f);
                        countdown.ShowTimeBonus(pieceTag.transform.position);
                    }

                    puzzleManager.addPiece(pieceTag.getTag());
                }
                else if (pieceTag != null)
                {
                    Debug.Log($"Wrong piece in {gameObject.name}. Expected: {requiredTag}, Got: {pieceTag.getTag()}");
                }
            }
        }
    }

    public void OnPieceRemoved()
    {
        if (hasCorrectPiece)
        {
            hasCorrectPiece = false;
            puzzleManager.removePiece();
        }
    }

    private void LockPiece(GameObject piece)
    {
        foreach (var grab in piece.GetComponentsInChildren<HandGrabInteractable>(true))
        {
            grab.enabled = false;
        }

        foreach (var grab in piece.GetComponentsInChildren<GrabInteractable>(true))
        {
            grab.enabled = false;
        }
    }
}