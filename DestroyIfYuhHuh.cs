using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyIfYuhHuh : MonoBehaviour
{
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;
    public bool platform;
    public bool puzzleThingwefwfewefwfewfewaewsfweawefwseF;
    public bool wave;
    void Start()
    {

        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        if (platform && progressHandler.platforming == true)
        {
            Destroy(this.gameObject);
        }
        if (puzzleThingwefwfewefwfewfewaewsfweawefwseF && progressHandler.puzzle == true)
        {
            Destroy(this.gameObject);
        }
        if (wave && progressHandler.firstWave == true)
        {
            Destroy(this.gameObject);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
