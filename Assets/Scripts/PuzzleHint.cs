using UnityEngine;
using System.Collections;

public class PuzzleHint : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject scanLines;

    [Header("Hint Settings")]
    [SerializeField] private float hintInterval = 15f;
    [SerializeField] private float hintDuration = 1.5f;

    private void OnEnable()
    {
        if (scanLines == null)
            return;

        scanLines.SetActive(false);

        StartCoroutine(HintRoutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (scanLines != null)
            scanLines.SetActive(false);
    }

    private IEnumerator HintRoutine()
    {
        float interval = Mathf.Max(0.1f, hintInterval);
        float duration = Mathf.Clamp(
            hintDuration, 0.01f, interval);

        yield return new WaitForSeconds(interval);

        while (true)
        {
            scanLines.SetActive(true);

            yield return new WaitForSeconds(duration);

            scanLines.SetActive(false);

            yield return new WaitForSeconds(
                interval - duration);
        }
    }
}