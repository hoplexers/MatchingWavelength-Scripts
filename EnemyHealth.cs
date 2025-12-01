using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float EnemyHealthValue = 4;
    public ParticleSystem staticEffect;
    public SpriteRenderer spriteRenderer;
    public BoxCollider2D enemyHitbox;
    public CameraFollow cameraFollow;
    public EnemyAttackScript attackEnemyScript;
    void Start()
    {
        attackEnemyScript = GetComponentInChildren<EnemyAttackScript>();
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
                attackEnemyScript.canShoot = false;
                Destroy(attackEnemyScript);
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
