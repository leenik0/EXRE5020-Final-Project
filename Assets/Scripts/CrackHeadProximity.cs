using UnityEngine;

public class CrackHeadProximity : MonoBehaviour
{
    [SerializeField] private Transform playerHead;
    [SerializeField] private MeshFilter portalSurface;
    [SerializeField] private CrackOpening crackOpening;

    [Header("Proximity Settings")]
    [SerializeField] private float hideDistance = 0.25f;
    [SerializeField] private float revealDistance = 0.4f;

    void Update()
    {
        if (playerHead == null || portalSurface == null ||
            crackOpening == null || portalSurface.sharedMesh == null)
            return;

        float distance = GetDistanceToSurface();

        if (distance <= hideDistance)
        {
            crackOpening.ClosePortalForReopen();
        }
        else if (distance >= revealDistance)
        {
            crackOpening.EnableReopening();
        }
    }

    private float GetDistanceToSurface()
    {
        Transform surface = portalSurface.transform;
        Bounds bounds = portalSurface.sharedMesh.bounds;

        Vector3 localHead = surface.InverseTransformPoint(
            playerHead.position);

        Vector3 closestPoint = new Vector3(
            Mathf.Clamp(localHead.x, bounds.min.x, bounds.max.x),
            Mathf.Clamp(localHead.y, bounds.min.y, bounds.max.y),
            bounds.center.z
        );

        return Vector3.Distance(
            playerHead.position,
            surface.TransformPoint(closestPoint)
        );
    }
}