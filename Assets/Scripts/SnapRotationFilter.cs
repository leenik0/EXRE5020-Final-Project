using UnityEngine;
using Oculus.Interaction;

public class SnapRotationFilter : MonoBehaviour, IGameObjectFilter
{
    [SerializeField] private Transform _targetPose;

    [Header("Snapping Requirements")]
    [SerializeField] private float _maxAngleDifference = 10f;
    [SerializeField] private float _maxSnapDistance = 0.05f;

    [Header("Debug")]
    [SerializeField] private bool _logAngles = false;

    public bool Filter(GameObject go)
    {
        if (go == null)
            return false;

        Transform target = _targetPose != null
            ? _targetPose : transform;

        SnapInteractor interactor =
            go.GetComponentInChildren<SnapInteractor>();

        if (interactor == null)
            interactor = go.GetComponentInParent<SnapInteractor>();

        Pose currentPose = interactor != null
            ? interactor.SnapPose
            : new Pose(go.transform.position, go.transform.rotation);

        float distance = Vector3.Distance(
            currentPose.position, target.position);

        float angle = Quaternion.Angle(
            currentPose.rotation, target.rotation);

        if (_logAngles)
        {
            Debug.Log($"Distance: {distance:F3} | Angle: {angle:F1}");
        }

        return distance <= _maxSnapDistance &&
               angle <= _maxAngleDifference;
    }
}