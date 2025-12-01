using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressTrigger : MonoBehaviour
{
    public ProgressHandler progressHandler;
    public GameObject progressHandlerObject;
    public bool TutorialTrigger;
    void Start()
    {
        progressHandlerObject = GameObject.FindWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
    }

    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && TutorialTrigger)
        {
            progressHandler.TutorialChecker += 1;
            Destroy(this.gameObject);
        }
    }
}
