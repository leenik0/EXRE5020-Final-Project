using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

public class HelperPuzzleDisplay : MonoBehaviour
{
    [SerializeField] private Transform pieceAnchor;
    [SerializeField] private bool randomizeRotations = true;

    [Header("Display Settings")]
    [SerializeField] private int columns = 2;
    [SerializeField] private float horizontalSpacing = 0.18f;
    [SerializeField] private float verticalSpacing = 0.18f;
    [SerializeField] private HelperPuzzleDisplay helperPuzzleDisplay;

    private GameObject activePieces;
    private PuzzleTag[] spawnedPieces;
    private HandGrabInteractable[] pieceGrabInteractables;
    public bool IsHoldingPiece { get; private set; }


    void Update()
    {
        bool wasHoldingPiece = IsHoldingPiece;
        IsHoldingPiece = false;

        if (pieceGrabInteractables != null)
        {
            foreach (var interactable in pieceGrabInteractables)
            {
                if (interactable != null &&
                    interactable.isActiveAndEnabled &&
                    interactable.State == InteractableState.Select)
                {
                    IsHoldingPiece = true;
                    break;
                }
            }
        }

        if (wasHoldingPiece != IsHoldingPiece)
        {
            Debug.Log($"Holding puzzle piece: {IsHoldingPiece}");
        }
    }

    public void ShowPieces(GameObject piecesPrefab)
    {
        if (piecesPrefab == null || pieceAnchor == null)
            return;

        ClearPieces();

        activePieces = Instantiate(piecesPrefab, pieceAnchor);

        activePieces.transform.localPosition = Vector3.zero;
        activePieces.transform.localRotation =  Quaternion.Euler(0f, 180f, 0f);

        Debug.Log("Helper displayed puzzle pieces");

        ArrangePieces();

        foreach (var snap in activePieces.GetComponentsInChildren<SnapInteractor>())
        {
                snap.PointableElement.WhenPointerEventRaised += evt =>
                {
                    if (evt.Type == PointerEventType.Select ||
                        evt.Type == PointerEventType.Unselect ||
                        evt.Type == PointerEventType.Cancel)
                    {
                        Debug.Log(
                            $"[SNAP DEBUG] {snap.gameObject.name}" +
                            $" | Event: {evt.Type}" +
                            $" | State: {snap.State}" +
                            $" | Target: {snap.Interactable?.name ?? "None"}" +
                            $" | From Snap: {evt.Identifier == snap.Identifier}"
                        );
                    }
                };
        }
    }

    private void ArrangePieces()
    {
        PuzzleTag[] pieces =
            activePieces.GetComponentsInChildren<PuzzleTag>(true);
        spawnedPieces = pieces;

        pieceGrabInteractables =
            activePieces.GetComponentsInChildren<HandGrabInteractable>(true);

        int pieceCount = pieces.Length;
        Debug.Log($"Puzzle pieces found: {pieceCount}");
        int columnCount = Mathf.Max(1, columns);
        int rows = Mathf.CeilToInt((float)pieceCount / columnCount);

        for (int i = 0; i < pieceCount; i++)
        {
            int row = i / columnCount;
            int column = i % columnCount;

            int piecesInRow = Mathf.Min(
                columnCount,
                pieceCount - row * columnCount
            );

            float x = (column - (piecesInRow - 1) / 2f)
                    * horizontalSpacing;

            float y = ((rows - 1) / 2f - row)
                    * verticalSpacing;

            Vector3 gridPosition = new Vector3(x, y, 0f);

            pieces[i].transform.position =
                pieceAnchor.TransformPoint(gridPosition);

            if (randomizeRotations)
                {
                    float randomAngle = Random.Range(1, 4) * 90f;

                    pieces[i].transform.rotation =
                        Quaternion.AngleAxis(randomAngle, pieceAnchor.forward)
                        * pieces[i].transform.rotation;
                }
        }
    }

    public void ClearPieces()
    {
        if (spawnedPieces != null)
        {
            foreach (PuzzleTag piece in spawnedPieces)
            {
                if (piece != null)
                {
                    piece.gameObject.SetActive(false);
                    Destroy(piece.gameObject);
                }
            }

            spawnedPieces = null;
        }

        if (activePieces != null)
        {
            activePieces.SetActive(false);
            Destroy(activePieces);
            activePieces = null;
        }

        pieceGrabInteractables = null;
        IsHoldingPiece = false;
    }

}