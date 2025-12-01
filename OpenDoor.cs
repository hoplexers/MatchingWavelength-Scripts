using UnityEngine;
using System.Collections;

public class OpenDoor : MonoBehaviour
{
    public bool isObjective;
    public Transform endPosition;
    public Vector3 targetPosition;
    public float duration = 2.0f;
    public bool pressed = false;
    public GameObject Door;
    public GameObject objective;
    public GameObject progressHandlerObject;
    public ProgressHandler progressHandler;
    void Start()
    {
        progressHandlerObject = GameObject.FindGameObjectWithTag("ProgressHandler");
        progressHandler = progressHandlerObject.GetComponent<ProgressHandler>();
        targetPosition = endPosition.position;
    }
    public void StartMovement()
    {
        StartCoroutine(MoveToPosition(targetPosition, duration));
    }

    private IEnumerator MoveToPosition(Vector3 target, float timeToMove)
    {
        Vector3 startPosition = Door.transform.position;
        float currentTime = 0.0f;

        while (currentTime < timeToMove)
        {
            currentTime += Time.deltaTime;

            float normalizedTime = Mathf.Clamp01(currentTime / timeToMove);

            float easedTime = Mathf.SmoothStep(0.0f, 1.0f, normalizedTime);


            Door.transform.position = Vector3.Lerp(startPosition, target, easedTime);

            yield return null;
        }
        Door.transform.position = target;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("green") && pressed == false && this.gameObject.CompareTag("greenButton"))
        {
            pressed = true;
            StartCoroutine(MoveToPosition(targetPosition, duration));
        }
        if (collision.gameObject.CompareTag("white"))
        {
            if (isObjective)
            {
                objective.SetActive(true);
                progressHandler.puzzle = true;
            }
            pressed = true;
            StartCoroutine(MoveToPosition(targetPosition, duration));
        }
    }
}
