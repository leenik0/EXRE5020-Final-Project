using System.Collections;
using UnityEngine;

public class HelperDialogue : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Introduction")]
    [SerializeField] private AudioClip introClip;
    [SerializeField] private float introDelay = 2f;

    private void Start()
    {
        StartCoroutine(PlayIntroduction());
    }

    private IEnumerator PlayIntroduction()
    {
        yield return new WaitForSeconds(introDelay);

        PlayDialogue(introClip);
    }

    public void PlayDialogue(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }
}