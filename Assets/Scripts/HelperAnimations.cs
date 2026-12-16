using UnityEngine;

public class HelperRobotAnimation : MonoBehaviour
{
    [Header("Hover Animation")]
    [SerializeField] private float hoverAmplitude = 0.025f;
    [SerializeField] private float hoverFrequency = 0.8f;

    [Header("Rotor Animation")]
    [SerializeField] private Transform rotor;
    [SerializeField] private float rotorSpeed = 720f;
    [SerializeField] private Vector3 rotorAxis = Vector3.up;

    [Header("Arm Animation")]
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private float armAmplitude = 8f;
    [SerializeField] private float armFrequency = 0.6f;
    [SerializeField] private Vector3 armAxis = Vector3.right;

    private Quaternion leftArmInitialRotation;
    private Quaternion rightArmInitialRotation;

    private Vector3 initialPosition;

    private void Awake()
    {
        initialPosition = transform.localPosition;

        if (leftArm != null)
            leftArmInitialRotation = leftArm.localRotation;

        if (rightArm != null)
            rightArmInitialRotation = rightArm.localRotation;
    }

    private void Update()
    {
        AnimateHover();
        AnimateRotor();
        AnimateArms();
    }

    private void AnimateHover()
    {
        float offset = Mathf.Sin(
            Time.time * hoverFrequency * Mathf.PI * 2f
        ) * hoverAmplitude;

        transform.localPosition =
            initialPosition + Vector3.up * offset;
    }

    private void OnDisable()
    {
        transform.localPosition = initialPosition;
    }

    private void AnimateRotor()
    {
        if (rotor == null)
            return;

        rotor.Rotate(
            rotorAxis.normalized,
            rotorSpeed * Time.deltaTime,
            Space.Self
        );
    }

    private void AnimateArms()
    {
        float angle = Mathf.Sin(
            Time.time * armFrequency * Mathf.PI * 2f
        ) * armAmplitude;

        if (leftArm != null)
        {
            leftArm.localRotation =
                leftArmInitialRotation *
                Quaternion.AngleAxis(angle, armAxis);
        }

        if (rightArm != null)
        {
            rightArm.localRotation =
                rightArmInitialRotation *
                Quaternion.AngleAxis(-angle, armAxis);
        }
    }
}