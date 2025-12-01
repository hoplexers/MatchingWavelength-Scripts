using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveHandler : MonoBehaviour
{
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;
    public Animator animator;
    public GameObject transporter;
    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        if (progressHandler.ObjectivesLeft == 0)
        {
            transporter.SetActive(true);
            animator.SetBool("Connected", true);
        }
    }
}
