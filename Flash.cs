using System.Collections;
using UnityEngine;

public class Flash : MonoBehaviour
{

    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.5f;

    public void StartFadeOut()
    {
        StartCoroutine(FadeOut());
    }

    public IEnumerator FadeOut()
    {
        float startAlpha = 0.3f;
        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0, timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}