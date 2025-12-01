using UnityEngine;

public class RotateTowardsTargetSmooth : MonoBehaviour
{
    public Transform target;
    public float rotationSpeed = 300f;

    void Update()
    {
        if (target != null)
        {

            Vector3 direction = target.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}