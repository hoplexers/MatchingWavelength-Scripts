using UnityEngine;

public class MovementScript : MonoBehaviour
{
    [Header("MovementValues")]
    public float moveSpeed = 5f;
    public float accelerationForce = 10f;
    public float decelerationForce = 20f;
    public float jumpForce;
    public float downwardForce;
    public float currentTime = 1f;
    public float startTime = 1f;



    [Header("Other")]
    private float horizontalInput;
    public float groundCheckRadius = 0.2f; 
    private Rigidbody2D rigidBody;
    public ParticleSystem walkEffects;
    public PauseScreen pauseScreen;
    public Transform groundCheck;
    public LayerMask groundLayer;  

    

    [Header("Bools")]
    public bool isGrounded;
    public bool timerActive = false;
    public bool facingRight;
    public bool facingLeft;
    public bool facingUp;
    public bool facingDown;


    [Header("Objects")]
    public GameObject spawnPosition;
    public GameObject waveRight;
    public GameObject waveLeft;
    public GameObject spawnLeft;
    public GameObject spawnRight;
    public GameObject walkEffect;
    public GameObject wallCheck;
    public GameObject UIHandler;

    [Header("Animations")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;




    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        currentTime = startTime;
        pauseScreen = UIHandler.GetComponent<PauseScreen>();

    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (pauseScreen.isPaused == false)
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rigidBody.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
                StartTimer();
            }
            if (timerActive)
            {
                currentTime -= Time.deltaTime;
                if (currentTime <= 0)
                {
                    currentTime = 0;
                    timerActive = false;
                }
            }
            if (Input.GetKeyUp(KeyCode.Space) && timerActive)
            {
                rigidBody.AddForce(new Vector2(0f, downwardForce), ForceMode2D.Impulse);
                currentTime = 0;
                timerActive = false;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                spawnPosition.transform.localPosition = new Vector3(0.75f, 0, 0);
                facingRight = true;
                facingLeft = false;
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                spawnPosition.transform.localPosition = new Vector3(-0.75f, 0, 0);
                facingRight = false;
                facingLeft = true;
            }
            if (Input.GetKeyDown(KeyCode.W) && facingDown == false)
            {
                spawnPosition.transform.localPosition = new Vector3(0, 0.75f, 0);
                facingUp = true;
                facingDown = false;
                animator.SetBool("FacingUp", true);
                animator.SetBool("FacingDown", false);
            }
            if (Input.GetKeyUp(KeyCode.W))
            {
                facingUp = false;
                animator.SetBool("FacingUp", false);
            }
            if (Input.GetKeyDown(KeyCode.S) && facingUp == false)
            {
                spawnPosition.transform.localPosition = new Vector3(-0.75f, 0, 0);
                facingUp = false;
                facingDown = true;
                animator.SetBool("FacingUp", false);
                animator.SetBool("FacingDown", true);
            }
            if (Input.GetKeyUp(KeyCode.S))
            {
                facingDown = false;
                animator.SetBool("FacingDown", false);
            }

            if (rigidBody.velocity.x > 0.1 || rigidBody.velocity.x < -0.1 && isGrounded)
            {
                walkEffect.SetActive(true);
            }
            if (isGrounded == false)
            {
                walkEffects.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Invoke("Destroy", 0.3f);
            }
            if (rigidBody.velocity.x < 0.1f && rigidBody.velocity.x > -0.1f)
            {
                walkEffects.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                walkEffect.SetActive(false);
            }
            if (facingRight)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            if (facingLeft)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            if (rigidBody.velocity.y > 0.1)
            {
                animator.SetBool("movingUp", true);
                animator.SetBool("grounded", false);
            }
            if (rigidBody.velocity.y < 5 && rigidBody.velocity.y > -5)
            {
                animator.SetBool("movingUp", false);
                animator.SetBool("midFall", true);
            }
            if (rigidBody.velocity.y < -5)
            {
                animator.SetBool("midFall", false);
                animator.SetBool("Falling", true);
            }
            if (rigidBody.velocity.y == 0 && isGrounded)
            {
                animator.SetBool("midFall", false);
                animator.SetBool("Falling", false);
                animator.SetBool("movingUp", false);
            }
            if (isGrounded == true)
            {
                animator.SetBool("grounded", true);
            }
            else
            {
                animator.SetBool("grounded", false);
            }
        }
        
    }




    void StartTimer()
    {
        currentTime = startTime;
        timerActive = true;
    }
    void Destroy()
    {
        walkEffect.SetActive(false);
    }

    void FixedUpdate()
    {
        if (pauseScreen.isPaused == false)
        {

            Vector2 targetVelocity = new Vector2(horizontalInput * moveSpeed, rigidBody.velocity.y);


            Vector2 force = Vector2.zero;
            if (horizontalInput != 0)
            {
                force.x = (targetVelocity.x - rigidBody.velocity.x) * accelerationForce;
            }
            else
            {

                force.x = (targetVelocity.x - rigidBody.velocity.x) * decelerationForce;
            }
            if (horizontalInput != 0 && isGrounded == true)
            {
                animator.SetBool("isRunning", true);

            }
            else
            {
                animator.SetBool("isRunning", false);
            }


            rigidBody.AddForce(force);
        }
    }
}
