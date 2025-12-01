using UnityEngine;
using System.Collections; 
using UnityEngine.UI;

public class ProgresssFade : MonoBehaviour
{
    public CanvasGroup canvasGroup;


    public float fadeDuration = 1.0f;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1;
        Invoke("Fade", 2);
        Invoke("Destroy", 4);
    }

    IEnumerator FadeOut()
    {
        float startAlpha = canvasGroup.alpha;

        float endAlphaOut = 0.0f;


        float timeElapsed = 0.0f;

        while (timeElapsed < fadeDuration)
        {

            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlphaOut, timeElapsed / fadeDuration);


            timeElapsed += Time.deltaTime;


            yield return null;
        }


        canvasGroup.alpha = endAlphaOut;
    }
    void Fade()
    {
        StartCoroutine(FadeOut());
    }
    void Destroy()
    {
        Destroy(this.gameObject);
    }
}