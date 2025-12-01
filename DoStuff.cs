using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoStuff : MonoBehaviour
{
    public GameObject dark;
    public BossFunctions bossFunctions;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (bossFunctions.NOOO == true)
        {
            if (dark != null)
            {
                dark.SetActive(true);
            }

            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in enemies)
            {
                Destroy(enemy);
            }
            GameObject[] enemieProjectiles = GameObject.FindGameObjectsWithTag("EnemyProjectile");
            foreach (GameObject enemyprojectiles in enemieProjectiles)
            {
                Destroy(enemyprojectiles);
            }
        }
        else
        {
            dark.SetActive(false);
        }
    }
}
