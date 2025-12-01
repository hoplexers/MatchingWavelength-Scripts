using UnityEngine;
using System.Collections;

public class EnemyScript : MonoBehaviour
{
    public float maxSpeed = 5f;
    public float forceMagnitude = 10f;

    public Rigidbody2D rigidBody; 
    public bool goLeft;
    public bool goRight;
    public bool spottedPlayer;
    public float timeRemaining = 10f;
    public bool isAttackingModeActive = false;

    public GameObject spawnPoint;
    public EnemyAttackScript enemyAttackScript;
    public GameObject player;
    public AudioSource audioSource;
    public AudioClip walkSound;
    public AudioClip attack1;
    public AudioClip attack2;
    public AudioClip attack3;
    public Animator animator;
    private bool triggerExecutedInCycle = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
        enemyAttackScript = spawnPoint.GetComponent<EnemyAttackScript>();
        rigidBody = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError("Animator component not found on " + gameObject.name);
        }

        if (!goLeft && !goRight)
        {
            goLeft = true;
        }
        
    }

    void Update()
    {

        if (spottedPlayer == true)
        {
            timeRemaining = 5f;
            isAttackingModeActive = true;
        }

        if (isAttackingModeActive)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else
            {

                Debug.Log("Attack mode time has run out!");
                timeRemaining = 0;
                isAttackingModeActive = false;
            }
        }

        if (isAttackingModeActive)
        {
            animator.SetBool("IsWalking", false);
            StartCoroutine(TriggerAfterRandomDelay());
            triggerExecutedInCycle = true;
        }
        else if (!isAttackingModeActive && triggerExecutedInCycle)
        {

            animator.SetBool("IsWalking", true);
            triggerExecutedInCycle = false;
        }

        if (!isAttackingModeActive && !triggerExecutedInCycle)
        {
            enemyAttackScript.canShoot = false;
            animator.SetBool("IsWalking", true);
        }
        if (isAttackingModeActive)
        {
            if (transform.position.x < player.transform.position.x)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else if (transform.position.x > player.transform.position.x)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
        if (!isAttackingModeActive)
        {
            if (goLeft)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            if (goRight)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
    }


    void FixedUpdate()
    {
        if (!isAttackingModeActive)
        {
            if (goLeft)
            {
                if (rigidBody.velocity.x > -maxSpeed)
                {
                    rigidBody.AddForce(Vector2.left * forceMagnitude);
                }

                if (rigidBody.velocity.x < -maxSpeed)
                {
                    rigidBody.velocity = new Vector2(-maxSpeed, rigidBody.velocity.y);
                }
            }
            else if (goRight)
            {
                if (rigidBody.velocity.x < maxSpeed) 
                {
                    rigidBody.AddForce(Vector2.right * forceMagnitude);
                }

                if (rigidBody.velocity.x > maxSpeed)
                {
                    rigidBody.velocity = new Vector2(maxSpeed, rigidBody.velocity.y);
                }
            }
        }

    }


    IEnumerator TriggerAfterRandomDelay()
    {
        float randomDelay = Random.Range(2f, 3f);
        yield return new WaitForSeconds(randomDelay);

        if (isAttackingModeActive)
        {
            enemyAttackScript.canShoot = true;
            animator.SetTrigger("Attack");
        }
       
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyTurn"))
        {
            if (goLeft)
            {
                goLeft = false;
                goRight = true;
            }
            else if (goRight)
            {
                goLeft = true;
                goRight = false;
            }
        }
    }
}