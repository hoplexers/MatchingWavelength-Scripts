using UnityEngine;
using System.Collections; 

public class PacifistEnemyScript : MonoBehaviour
{
    public float maxSpeed = 5f;
    public float forceMagnitude = 10f;
    public Rigidbody2D rigidBody; 
    public bool spottedPlayer;
    public float timeRemaining = 5f;
    public bool isAttackingModeActive = false;
    public GameObject player;
    public AudioSource audioSource;
    public Vector2 startPosition;
    
    private bool triggerExecutedInCycle = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player");
        rigidBody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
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
            if (transform.position.x < player.transform.position.x)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else if (transform.position.x > player.transform.position.x)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }
    void MoveTowardsPlayer()
    {

        Vector2 directionToTarget = (Vector2)player.transform.position - rigidBody.position;
        

        directionToTarget.Normalize();


        rigidBody.AddForce(directionToTarget * forceMagnitude, ForceMode2D.Force);

        
        if (rigidBody.velocity.magnitude > maxSpeed)
        {
            rigidBody.velocity = rigidBody.velocity.normalized * maxSpeed;
        }
    }
    void ReturnToStart()
    {

        Vector2 directionToStart = startPosition - rigidBody.position;


        if (directionToStart.magnitude < 0.1f)
        {
            rigidBody.velocity = Vector2.zero;
            rigidBody.position = startPosition;
            return;
        }


        directionToStart.Normalize();
        rigidBody.AddForce(directionToStart * forceMagnitude, ForceMode2D.Force);

 
        if (rigidBody.velocity.magnitude > maxSpeed)
        {
            rigidBody.velocity = rigidBody.velocity.normalized * maxSpeed;
        }
    }


    void FixedUpdate()
    {
        if (isAttackingModeActive)
        {
            MoveTowardsPlayer();
        }
        else
        {
            ReturnToStart();
        }

    }

}