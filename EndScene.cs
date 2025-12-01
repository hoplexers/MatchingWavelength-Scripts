using UnityEngine;
using System.Collections;
public class EnemyChecker : MonoBehaviour
{
    public bool noEnemiesLeft = false;
    public bool CanOpen = true;
    public GameObject Door;
    public float duration = 2.0f;
    public Vector3 targetPosition;
    void Update()
    {

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");


        if (enemies.Length <= 0)
        {
            noEnemiesLeft = true;
            if (CanOpen)
            {
                StartCoroutine(MoveToPosition(targetPosition, duration));
            }

        }
        else
        {
            noEnemiesLeft = false;
        }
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
}