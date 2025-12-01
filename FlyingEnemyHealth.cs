using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FlyingEnemyHealth : MonoBehaviour
{
    public float EnemyHealthValue = 2;
    public ParticleSystem staticEffect;
    public SpriteRenderer spriteRenderer;
    public BoxCollider2D enemyHitbox;
    public CameraFollow cameraFollow;
    public bool isObjective;
    public GameObject Door;
    public GameObject objective;
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;

    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        GameObject camera = GameObject.FindWithTag("MainCamera");
        cameraFollow = camera.GetComponent<CameraFollow>();
    }

    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BassWave") || collision.gameObject.CompareTag("white"))
        {
            if (EnemyHealthValue > 1)
            {
                EnemyHealthValue -= 1;
            }
            if (EnemyHealthValue == 1)
            {
                if (isObjective)
                {
                    Destroy(Door);
                    objective.SetActive(true);
                    progressHandler.platforming = true;
                }
                cameraFollow.shakeStart = true;
                staticEffect.Play();
                spriteRenderer.enabled = false;
                enemyHitbox.enabled = false;
                Invoke("Destroy", 3);
                EnemyHealthValue -= 1;
            }

        }
        

    }
    void Destroy()
    {
        Destroy(this.gameObject);
    }
}
