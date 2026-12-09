using UnityEngine;
using System.Collections;

public class CrackDiscovery : MonoBehaviour
{
    public Transform playerHead;
    public float revealDistance = 1.5f;
    public float fadeDuration = 1.5f;

    [SerializeField] private GameObject[] revealObjects;
    [SerializeField] private Transform discoveryPoint;

    [Header("Helper Dialogue")]
    [SerializeField] private HelperDialogue helperDialogue;
    [SerializeField] private AudioClip discoveryClip;

    private bool isRevealed = false;
    private AudioSource audioSource;

    void Start()
    {
        foreach (GameObject obj in revealObjects)
        {
            obj.SetActive(false);
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isRevealed || playerHead == null)
            return;

        Vector3 origin = discoveryPoint != null
            ? discoveryPoint.position
            : transform.position;

        float distance = Vector3.Distance(
            playerHead.position,
            origin
        );

        if (distance <= revealDistance)
        {
            isRevealed = true;

            foreach (GameObject obj in revealObjects)
            {
                obj.SetActive(true);
            }

            helperDialogue?.PlayDialogue(discoveryClip);

            StartCoroutine(FadeOutAudio());
        }
    }

    private IEnumerator FadeOutAudio()
    {
        if (audioSource == null)
            yield break;

        float startingVolume = audioSource.volume;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(
                startingVolume,
                0f,
                elapsedTime / fadeDuration
            );

            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
    }
}