using UnityEngine;
using System.Collections;

public class CameraZoomTrigger : MonoBehaviour
{
    public Camera mainCamera;
    public Vector3 ZoomSize;
    public Vector3 NormalSize;
    public GameObject cameraTarget;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cameraTarget.transform.localPosition = ZoomSize;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cameraTarget.transform.localPosition = NormalSize;
        }
    }

}