using System.Collections;
using UnityEngine;

public class RotateBouncer2: MonoBehaviour
{
    public GameObject objectToRotate;
    public float rotationTime = 1f;
    public float angleStart = 45f;
    public float angleEnd = -45f;


    public bool isAtEndAngle = false;
    public Coroutine rotationCoroutine;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (rotationCoroutine != null)
            {
                StopCoroutine(rotationCoroutine);
            }
            float targetAngle = isAtEndAngle ? angleStart : angleEnd;

            rotationCoroutine = StartCoroutine(SmoothRotate(targetAngle));


            isAtEndAngle = !isAtEndAngle;
        }
    }

    IEnumerator SmoothRotate(float targetAngle)
    {

        Quaternion startRotation = objectToRotate.transform.rotation;

        Quaternion endRotation = Quaternion.Euler(0, 0, targetAngle);

        float elapsedTime = 0f;

        while (elapsedTime < rotationTime)
        {
            objectToRotate.transform.rotation = Quaternion.Slerp(startRotation, endRotation, elapsedTime / rotationTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        objectToRotate.transform.rotation = endRotation;
    }

    void Update()
    {
        if (isAtEndAngle)
        {
            objectToRotate.tag = "-45White";
        }
        else
        {
            objectToRotate.tag = "45White";
        }

    }
}