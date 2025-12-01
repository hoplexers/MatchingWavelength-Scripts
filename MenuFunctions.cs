using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class MenuFunctions : MonoBehaviour
{
    private RectTransform rectTransform;
    public GameObject MenuScreen;
    public Vector2 optionsPosition = new Vector2(-860f, 0f);
    public Vector2 mainPosition = new Vector2(0f, 0f);
    public float duration = 0.5f;

    void Awake()
    {
        rectTransform = MenuScreen.GetComponent<RectTransform>();
    }
    public void OptionsMenu()
    {
        StartCoroutine(MoveLeft(rectTransform.anchoredPosition, optionsPosition, duration));
    }
    public void MainMenu()
    {
        StartCoroutine(MoveLeft(rectTransform.anchoredPosition, mainPosition, duration));
    }

    private IEnumerator MoveLeft(Vector2 startPos, Vector2 endPos, float moveDuration)
    {
        float timeElapsed = 0f;

        while (timeElapsed < moveDuration)
        {
            float t = timeElapsed / moveDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);

            timeElapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = endPos;
    }
    private IEnumerator MoveRight(Vector2 startPos, Vector2 endPos, float moveDuration)
    {
        float timeElapsed = 0f;

        while (timeElapsed < moveDuration)
        {
            float t = timeElapsed / moveDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);

            timeElapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = endPos; 
    }
}