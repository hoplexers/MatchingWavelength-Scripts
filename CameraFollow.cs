using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public AnimationCurve curve;
    public AnimationCurve curveHard;
    public bool shakeStart = false;
    public bool shakeStartHard = false;
    public bool shakeStartHardLong = false;
    public float duration = 2f;
    public float longduration = 2f;

    public Vector3 offset = new Vector3(0f, 0f, 30f);
    private float smoothTime = 0.08f;
    private Vector3 velocity = Vector3.zero;




    [SerializeField] public Transform target;
    private void Start()
    {

    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (shakeStart)
        {
            shakeStart = false;
            StartCoroutine(Shaking());
        }
        if (shakeStartHard)
        {
            shakeStartHard = false;
            StartCoroutine(ShakingHard());
        }
        if (shakeStartHardLong)
        {
            shakeStartHardLong = false;
            StartCoroutine(ShakingHardlong());
        }
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
    IEnumerator Shaking()
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            startPosition = transform.position;
            elapsedTime += Time.deltaTime;
            float strength = curve.Evaluate(elapsedTime / duration);
            transform.position = startPosition + Random.insideUnitSphere * strength;
            yield return null;
        }
        transform.position = startPosition;
    }
    IEnumerator ShakingHard()
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            startPosition = transform.position;
            elapsedTime += Time.deltaTime;
            float strength = curveHard.Evaluate(elapsedTime / duration);
            transform.position = startPosition + Random.insideUnitSphere * strength;
            yield return null;
        }
        transform.position = startPosition;
    }
    IEnumerator ShakingHardlong()
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;
        while (elapsedTime < longduration)
        {
            startPosition = transform.position;
            elapsedTime += Time.deltaTime;
            float strength = curveHard.Evaluate(elapsedTime / longduration);
            transform.position = startPosition + Random.insideUnitSphere * strength;
            yield return null;
        }
        transform.position = startPosition;
    }
}