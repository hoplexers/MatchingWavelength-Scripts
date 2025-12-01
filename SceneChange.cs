using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneChange : MonoBehaviour
{
    public float time;
    public string scene;
    void Start()
    {
        Invoke("Chnage", time);
    }

    // Update is called once per frame
    void Update()
    {

    }
    void Chnage()
    {
        SceneManager.LoadScene(scene);
    }
}
