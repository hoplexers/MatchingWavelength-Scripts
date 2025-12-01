using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePoint : MonoBehaviour
{
    public string SaveName;
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;
    public CanvasGroup saveText;
    public float totalDuration = 4f;
    public Animator animator;
    public GameObject player;
    public HealthReveal healthReveal;
    public PlayerHealth playerHealth;
    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        animator = GetComponent<Animator>();
        playerHealth = player.GetComponent<PlayerHealth>();
        if (progressHandler.SavePosition == SaveName)
        {
            player.transform.position = this.gameObject.transform.position;
            animator.SetTrigger("Saved");
        }
    }

    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && progressHandler.SavePosition != SaveName)
        {
            playerHealth.PlayerHealthValue = 5;
            healthReveal.FadeHealth();
            progressHandler.SavePosition = SaveName;
            StartCoroutine(SaveFade());
            animator.SetTrigger("Saved");
        }
    }
    private IEnumerator SaveFade()
    {

        float fadeInDuration = totalDuration / 2f;
        float fadeOutDuration = totalDuration / 2f;
        float timer = 0f;


        saveText.alpha = 0f;
        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;

            saveText.alpha = Mathf.Lerp(0f, 1f, timer / fadeInDuration);
            yield return null;
        }
        saveText.alpha = 1f;
        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            saveText.alpha = Mathf.Lerp(1f, 0f, timer / fadeOutDuration);
            yield return null; 
        }
        saveText.alpha = 0f;
    }
}
