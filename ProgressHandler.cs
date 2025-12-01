using System.Collections.Generic;
using UnityEngine;

public class ProgressHandler : MonoBehaviour
{
    private static ProgressHandler Instance;

    public float TutorialChecker;
    public string SavePosition;
    public float ObjectivesLeft = 3;
    public bool firstWave;
    public bool platforming;
    public bool puzzle;
    public GameObject transporter;
    public bool no;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (ObjectivesLeft < 1 && no == false)
        {
            transporter.SetActive(true);
            no = true;
        }
    }
}