using UnityEngine;
using System.Collections;

public class MoveWaveDoors : MonoBehaviour
{
    public Vector3 targetPosition;
    public float duration = 2.0f;
    public bool move;
    public GameObject Door;
    public GameObject spawner;
    void Start()
    {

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
        if (collision.gameObject.CompareTag("Player") && move == true)
        {
            move = false;
            StartCoroutine(MoveToPosition(targetPosition, duration));
            spawner.SetActive(true);
        }
    }

}
