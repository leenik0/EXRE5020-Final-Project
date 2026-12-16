using System.Collections;
using UnityEngine;

public class HelperDialogue : MonoBehaviour
{
    public enum DialoguePriority
    {
        Low,
        Medium,
        High
    }

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Introduction")]
    [SerializeField] private AudioClip introClip;
    [SerializeField] private float introDelay = 2f;

    private DialoguePriority currentPriority =
        DialoguePriority.Low;

    public bool IsPlaying =>
        audioSource != null && audioSource.isPlaying;

    public bool IsIntroductionPending { get; private set; }

   private void OnEnable()
    {
        IsIntroductionPending = true;

        StartCoroutine(PlayIntroduction());
    }

   private void OnDisable()
    {
        StopAllCoroutines();

        IsIntroductionPending = false;

        StopDialogue();
    }

    private IEnumerator PlayIntroduction()
    {
        yield return new WaitForSeconds(introDelay);

        IsIntroductionPending = false;

        PlayDialogue(introClip, DialoguePriority.Medium);
    }

    public void PlayDialogue(AudioClip clip)
    {
        PlayDialogue(clip, DialoguePriority.Medium);
    }

    public void PlayDialogue(
        AudioClip clip, DialoguePriority priority)
    {
        if (clip == null || audioSource == null)
            return;

        if (!isActiveAndEnabled)
            return;

        if (IsPlaying && priority < currentPriority)
            return;

        audioSource.Stop();

        currentPriority = priority;
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StopDialogue()
    {
        if (audioSource != null)
            audioSource.Stop();

        currentPriority = DialoguePriority.Low;
    }
}