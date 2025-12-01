using UnityEngine;
public class AttackScript : MonoBehaviour
{
    public GameObject BassWave;
    public PauseScreen pauseScreen;
    public GameObject UIHandler;
    public MovementScript movementScript;
    public Animator animator;
    public Rigidbody2D rigidBody;
    public float launchForce;
    public float currentTime = 1f;
    public float startTime = 1f;
    public bool timerActive = false;

    void Start()
    {
        pauseScreen = UIHandler.GetComponent<PauseScreen>();
    }

    void Update()
    {
        if (pauseScreen.isPaused == false)
        {
            if (timerActive)
            {
                currentTime -= Time.deltaTime;
                if (currentTime <= 0)
                {
                    currentTime = 0;
                    timerActive = false;
                }
            }
            if (Input.GetMouseButtonDown(0) && timerActive == false)
            {
                StartTimer();
                animator.SetTrigger("Shoot");
                bool goRight = movementScript.facingRight;
                bool goLeft = movementScript.facingLeft;
                bool goUp = movementScript.facingUp;
                bool goDown = movementScript.facingDown;


                GameObject newObject = Instantiate(BassWave, transform.position, Quaternion.identity);


                BulletScript waveScript = newObject.GetComponent<BulletScript>();
                if (movementScript.facingRight == true && movementScript.facingDown == false && movementScript.facingUp == false)
                {
                    waveScript.determineRight(goRight);
                }
                if (movementScript.facingLeft == true && movementScript.facingDown == false && movementScript.facingUp == false)
                {
                    waveScript.determineLeft(goLeft);
                }
                if (movementScript.facingUp == true)
                {
                    waveScript.determineUp(goUp);
                }
                if (movementScript.facingDown == true)
                {
                    if (movementScript.isGrounded == true)
                    {
                        rigidBody.AddForce(new Vector2(0f, launchForce), ForceMode2D.Impulse);
                    }
                    waveScript.determineDown(goDown);
                }
            }
        }
    }
    void StartTimer()
    {
        currentTime = startTime;
        timerActive = true;
    }
}