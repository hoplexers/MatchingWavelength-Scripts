using System.Collections;
using UnityEngine;

public class DamageCooldownEffect : MonoBehaviour
{

    public PlayerHealth playerHealth;
    

    public Color darkerColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color lighterColor = Color.white;


    public float blinkDuration = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerHealth = GetComponent<PlayerHealth>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found on this GameObject.");

        }
    }

    void Update()
    {
        if (playerHealth.timerActive == true && blinkCoroutine == null)
        {

            blinkCoroutine = StartCoroutine(BlinkRoutine());
        }
        else if (playerHealth.timerActive == false && blinkCoroutine != null)
        {

            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
            spriteRenderer.color = lighterColor; 
        }
    }

    IEnumerator BlinkRoutine()
    {

        while (true)
        {

            spriteRenderer.color = darkerColor;
            yield return new WaitForSeconds(blinkDuration / 2f);


            spriteRenderer.color = lighterColor;
            yield return new WaitForSeconds(blinkDuration / 2f);
        }
    }
}