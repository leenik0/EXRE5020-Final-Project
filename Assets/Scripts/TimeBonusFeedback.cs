using UnityEngine;
using System.Collections;

public class TimeBonusFeedback : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float floatHeight = 0.15f;
    [SerializeField] private float floatDuration = 0.25f;
    [SerializeField] private float travelDuration = 0.6f;
    [SerializeField] private float finalScale = 0.3f;

    public void Play(Transform target)
    {
        StartCoroutine(AnimateBonus(target));
    }

    private IEnumerator AnimateBonus(Transform target)
    {
        Vector3 startPosition = transform.position;
        Vector3 raisedPosition = startPosition + Vector3.up * floatHeight;
        Vector3 startScale = transform.localScale;

        float elapsed = 0f;

        // Phase 1: Float upwards
        while (elapsed < floatDuration)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                Destroy(gameObject);
                yield break;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / floatDuration);

            transform.position = Vector3.Lerp(
                startPosition, raisedPosition, t);

            transform.rotation = target.rotation;

            yield return null;
        }

        elapsed = 0f;

        // Phase 2: Travel towards the timer
        while (elapsed < travelDuration)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                Destroy(gameObject);
                yield break;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / travelDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                raisedPosition, target.position, t);

            transform.localScale = Vector3.Lerp(
                startScale, startScale * finalScale, t);

            transform.rotation = target.rotation;

            yield return null;
        }

        Destroy(gameObject);
    }
}