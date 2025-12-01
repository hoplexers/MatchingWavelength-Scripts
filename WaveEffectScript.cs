using UnityEngine;
using System.Collections;

public class WaveEffectRightScript : MonoBehaviour
{
    public float speed;
    public float downwardSpeed;
    public ParticleSystem waveEffect;
    private bool isExitingGround = false;

    void Start()
    {
        Destroy(gameObject, 1f); 
    }

    void Update()
    {

        if (!isExitingGround)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            transform.Translate(Vector3.down * downwardSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("whatIsGround") && !isExitingGround)
        {
            isExitingGround = true; 

            waveEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void OnParticleSystemStopped()
    {
        Destroy(this.gameObject); 
    }
}
