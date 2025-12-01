using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseScreen : MonoBehaviour
{
    public bool isPaused = false;
    public CanvasGroup canvasGroup;
    public float fadeInDuration = 0.5f;
    public GameObject pauseScreen;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            pauseScreen.SetActive(true);
            StartCoroutine(PauseFade(canvasGroup, 0f, 1f, fadeInDuration));
            Time.timeScale = 0f;
        }
        else
        {
            Invoke("Inactive", 0.5f);
            StartCoroutine(PauseFade(canvasGroup, 1f, 0f, fadeInDuration));
            Time.timeScale = 1f;
        }
    }
    IEnumerator PauseFade(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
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

    void Inactive()
    {
        pauseScreen.SetActive(false);
    }
}
