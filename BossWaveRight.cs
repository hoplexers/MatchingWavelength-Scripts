using UnityEngine;
using System.Collections;

public class BossWaveRight : MonoBehaviour
{
    public float speed;
    public bool moveLeft;
    public bool moveRight;
    public ParticleSystem waveEffect;
    public BoxCollider2D boxCollider2D;
    void Start()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();
        waveEffect = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("StopWave"))
        {
            waveEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            boxCollider2D.enabled = false;
            Invoke("Destroy", 1);
        }
    }

    private void Destroy()
    {
        Destroy(this.gameObject); 
    }
}
