using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject mainCamera;
    public float PlayerHealthValue = 5f;
    public Animator animator;
    public CameraFollow cameraFollow;
    public float currentTime = 1f;
    public float startTime = 1f;
    public bool timerActive = false;
    public HealthReveal healthReveal;
    void Start()
    {
        cameraFollow = mainCamera.GetComponent<CameraFollow>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerActive)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                currentTime = 0;
                timerActive = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyProjectile") && !timerActive || collision.gameObject.CompareTag("Enemy") && !timerActive)
        {
            animator.SetTrigger("Damage");
            PlayerHealthValue -= 1;
            cameraFollow.shakeStart = true;
            StartTimer();
            healthReveal.FadeHealth();
        }
    }
    void StartTimer()
    {
        currentTime = startTime;
        timerActive = true;
    }
}
