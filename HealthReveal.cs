using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HealthReveal : MonoBehaviour
{
    public CanvasGroup canvasGroupFull;
    public CanvasGroup canvasGroupFourFifths;
    public CanvasGroup canvasGroupThreeFifths;
    public CanvasGroup canvasGroupTwoFifths;
    public CanvasGroup canvasGroupOneFifth;
    public float fadeInDuration = 4.0f;
    public PlayerHealth playerHealth;
    public GameObject black;
    public Animator animator;
    public GameObject DeathScreen;
    public GameObject musicSouce;
    public string sceneToReload;

    void Start()
    {

        black.SetActive(true);
    }

    private IEnumerator FullHealth(float duration)
    {
        float startAlpha = canvasGroupFull.alpha;
        float targetAlpha = 0f;
        float timePassed = 0f;

        canvasGroupFull.alpha = 1f;

        while (timePassed < duration)
        {
            canvasGroupFull.alpha = Mathf.Lerp(startAlpha, targetAlpha, timePassed / duration);

            timePassed += Time.deltaTime;

            yield return null;
        }

        canvasGroupFull.alpha = targetAlpha;
    }
    private IEnumerator FourHealth(float duration)
    {
        float startAlpha = canvasGroupFourFifths.alpha;
        float targetAlpha = 0f;
        float timePassed = 0f;

        canvasGroupFourFifths.alpha = 1f;

        while (timePassed < duration)
        {
            canvasGroupFourFifths.alpha = Mathf.Lerp(startAlpha, targetAlpha, timePassed / duration);

            timePassed += Time.deltaTime;

            yield return null;
        }

        canvasGroupFourFifths.alpha = targetAlpha;
    }
    private IEnumerator ThreeHealth(float duration)
    {
        float startAlpha = canvasGroupThreeFifths.alpha;
        float targetAlpha = 0f;
        float timePassed = 0f;

        canvasGroupThreeFifths.alpha = 1f;

        while (timePassed < duration)
        {
            canvasGroupThreeFifths.alpha = Mathf.Lerp(startAlpha, targetAlpha, timePassed / duration);

            timePassed += Time.deltaTime;

            yield return null;
        }

        canvasGroupThreeFifths.alpha = targetAlpha;
    }
    private IEnumerator TwoHealth(float duration)
    {
        float startAlpha = canvasGroupTwoFifths.alpha;
        float targetAlpha = 0f;
        float timePassed = 0f;

        canvasGroupTwoFifths.alpha = 1f;

        while (timePassed < duration)
        {
            canvasGroupTwoFifths.alpha = Mathf.Lerp(startAlpha, targetAlpha, timePassed / duration);

            timePassed += Time.deltaTime;

            yield return null;
        }

        canvasGroupTwoFifths.alpha = targetAlpha;
    }
    private IEnumerator OneHealth(float duration)
    {
        float startAlpha = canvasGroupOneFifth.alpha;
        float targetAlpha = 0f;
        float timePassed = 0f;

        canvasGroupOneFifth.alpha = 1f;

        while (timePassed < duration)
        {
            canvasGroupOneFifth.alpha = Mathf.Lerp(startAlpha, targetAlpha, timePassed / duration);

            timePassed += Time.deltaTime;

            yield return null;
        }

        canvasGroupOneFifth.alpha = targetAlpha;
    }

    public void FadeHealth()
    {
        if (playerHealth.PlayerHealthValue == 5)
        {
            canvasGroupFull.alpha = 1f;
            StartCoroutine(FullHealth(fadeInDuration));
        }
        if (playerHealth.PlayerHealthValue == 4)
        {
            canvasGroupFourFifths.alpha = 1f;
            StartCoroutine(FourHealth(fadeInDuration));
        }
        if (playerHealth.PlayerHealthValue == 3)
        {
            canvasGroupThreeFifths.alpha = 1f;
            StartCoroutine(ThreeHealth(fadeInDuration));
        }
        if (playerHealth.PlayerHealthValue == 2)
        {
            canvasGroupTwoFifths.alpha = 1f;
            StartCoroutine(TwoHealth(fadeInDuration));
        }
        if (playerHealth.PlayerHealthValue == 1)
        {
            canvasGroupOneFifth.alpha = 1f;
            StartCoroutine(OneHealth(fadeInDuration));
        }
        if (playerHealth.PlayerHealthValue == 0)
        {
            DeathScreen.SetActive(true);
            animator.SetTrigger("Death");
            musicSouce.SetActive(false);
            Invoke("Reload", 5);
        }
    }
    void Reload()
    {
        SceneManager.LoadScene(sceneToReload);
    }
}