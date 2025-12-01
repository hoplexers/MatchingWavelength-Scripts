using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinusScript : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public SpawnHandler spawnHandler;
    void Start()
    {
        spawnHandler = GetComponentInParent<SpawnHandler>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BassWave") && enemyHealth.EnemyHealthValue == 0 || collision.gameObject.CompareTag("white") && enemyHealth.EnemyHealthValue == 0)
        {
            spawnHandler.enemiesLeft -= 1;
        }
    }
}
