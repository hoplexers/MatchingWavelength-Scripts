using UnityEngine;
using System.Collections; 

public class EnemyAttackScript : MonoBehaviour
{
    public GameObject Static; 
    private GameObject startPointObject;
    public Transform playerTransform;
    

    public bool canShoot = false;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        startPointObject = GameObject.FindWithTag("Player");
        StartCoroutine(ShootingRoutine());
        playerTransform = playerObject.transform;
    }

    void Update()
    {
        Vector3 direction = playerTransform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.rotation = targetRotation;
    }


    IEnumerator ShootingRoutine()
    {

        while (true)
        {

            if (canShoot)
            {
                InstantiateAndSetTarget();
                yield return new WaitForSeconds(2f);
            }
            else
            {
                yield return null; 
            }
        }
    }

    void InstantiateAndSetTarget()
    {
        GameObject instantiatedObject = Instantiate(Static, transform.position, transform.rotation);
    }


}