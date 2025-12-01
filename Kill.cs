using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kill : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("Anhialate", 0.1f);
    }

    // Update is called once per frame
    void Anhialate()
    {
        Destroy(this.gameObject);
    }
}
