using UnityEngine;

public class WaveLaunch : MonoBehaviour
{
    public float launchForce = 500f;
    public Rigidbody2D rigidBody;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("bulletLaunch"))
        {
            Vector2 direction = (other.transform.position - transform.position).normalized;
            rigidBody.AddForce(-direction * launchForce, ForceMode2D.Impulse);
        }
    }


}
