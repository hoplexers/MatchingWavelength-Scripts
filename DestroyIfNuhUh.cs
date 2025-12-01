using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyIfNuhUh : MonoBehaviour
{
    public GameObject objective;
    void Start()
    {
        if (objective == null)
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
