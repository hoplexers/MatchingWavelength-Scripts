using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LastWave : MonoBehaviour
{
    public GameObject door1;
    public GameObject door2;
    public CameraFollow cameraFollow;
    public GameObject target;
    public SpawnHandler spawnHandler;
    public bool isObjective;
    public GameObject progress;
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;



    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        spawnHandler = GetComponent<SpawnHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnHandler.enemiesLeft == 0)
        {
            if (isObjective == true)
            {
                progressHandler.firstWave = true;
                progress.SetActive(true);
            }
            Destroy(door1);
            Destroy(door2);
            cameraFollow.target = target.transform;

            Destroy(this.gameObject);
        }
    }
}
