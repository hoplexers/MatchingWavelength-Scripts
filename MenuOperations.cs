using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuOperations : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeInDuration = 3f;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LoadGame()
    {
        StartCoroutine(Fade(canvasGroup, 0f, 1f, fadeInDuration));
        Invoke("LoadJazzStation", 3f);
    }

    public void LoadJazzStation()
    {
        SceneManager.LoadScene("IntroScene");
    }
    public void Quit()
    {
        Invoke("QuitGame", 3);
        StartCoroutine(Fade(canvasGroup, 0f, 1f, fadeInDuration));
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    IEnumerator Fade(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}
