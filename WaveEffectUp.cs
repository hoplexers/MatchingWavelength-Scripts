using UnityEngine;
using System.Collections; 

public class WaveEffectUpScript : MonoBehaviour
{
    public float speed;
    public float downwardSpeed;
    public ParticleSystem waveEffect;
    private bool isExitingGround = false;
    public bool isGrounded;
    public float groundCheckRadius = 0.4f;
    public LayerMask groundLayer; 
    void Start()
    {

    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(transform.position, groundCheckRadius, groundLayer);
        if (isGrounded)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
            transform.Translate(Vector3.right * downwardSpeed * Time.deltaTime);
        }
        else
        {
            isExitingGround = true;

            waveEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Invoke("OnParticleSystemStopped", 1);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("whatIsGround") && !isExitingGround)
        {
            isExitingGround = true;

            waveEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Invoke("OnParticleSystemStopped", 1);
        }
    }

    private void OnParticleSystemStopped()
    {
        Destroy(this.gameObject); 
    }
}

