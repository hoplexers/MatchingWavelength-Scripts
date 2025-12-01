using UnityEngine;
using System.Collections;
using UnityEngine.Video;

public class AudioFadeOut : MonoBehaviour
{
    public AudioSource audioSource;
    public float fadeDuration = 3.0f;

    void Start()
    {

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }



    public void StartFadeOut()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            StartCoroutine(FadeOutCoroutine(audioSource, fadeDuration));
        }
    }

    private IEnumerator FadeOutCoroutine(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float timer = 0f;

        while (timer < duration)
        {

            timer += Time.unscaledDeltaTime;

            source.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            yield return null;
        }

        source.volume = 0f;
        source.Stop();

    }
}