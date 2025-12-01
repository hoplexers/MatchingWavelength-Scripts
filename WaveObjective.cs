using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveObjective : MonoBehaviour
{
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;
    public GameObject deadScreen;
    public GameObject improvedScreen;
    public GameObject stableScreen;
    public bool wave;
    public bool puzle;
    public bool platrform;
    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        if (progressHandler.ObjectivesLeft == 3)
        {
            deadScreen.SetActive(true);
            progressHandler.ObjectivesLeft -= 1;
        }
        else if (progressHandler.ObjectivesLeft == 2)
        {
            improvedScreen.SetActive(true);
            progressHandler.ObjectivesLeft -= 1;
        }
        else if (progressHandler.ObjectivesLeft == 1)
        {
            stableScreen.SetActive(true);
            progressHandler.ObjectivesLeft -= 1;
        }
        
    }

    void SetWave()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
