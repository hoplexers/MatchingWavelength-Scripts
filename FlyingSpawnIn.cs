using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingSpawnIn : MonoBehaviour
{
    public ParticleSystem spawnInStatic;
    public ParticleSystem staticExplosion;
    public BoxCollider2D enemyCollider;
    public SpriteRenderer enemyRenderer;
    public FlyingEnemyScript enemyScript;
    public FlyingEnemyHealth enemyHealth;
    public Animator animator;
    public FlyingEnemyVision enemyVision;
    public Rigidbody2D rigidBody;
    void Start()
    {
        enemyCollider = GetComponent<BoxCollider2D>();
        enemyHealth = GetComponent<FlyingEnemyHealth>();
        enemyRenderer = GetComponent<SpriteRenderer>();
        enemyVision = GetComponent<FlyingEnemyVision>();
        enemyScript = GetComponent<FlyingEnemyScript>();
        animator = GetComponent<Animator>();
        rigidBody = GetComponent<Rigidbody2D>();
        spawnInStatic.Play();
        Invoke("Spawn", 2);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Spawn()
    {
        staticExplosion.Play();
        enemyCollider.enabled = true;
        enemyHealth.enabled = true;
        enemyRenderer.enabled = true;
        enemyScript.enabled = true;
        enemyVision.enabled = true;
        animator.enabled = true;
        staticExplosion.Play();
        rigidBody.simulated = true;
    }
}
