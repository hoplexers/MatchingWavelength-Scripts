using UnityEngine;
public class BulletScript : MonoBehaviour
{
    private bool goRight;
    public bool moveRight;
    private bool goLeft;
    public bool moveLeft;
    private bool goUp;
    public bool moveUp;
    private bool goDown;
    public bool moveDown;
    public bool green;


    public SpriteRenderer spriteRenderer;

    public Vector2 currentDirection;

    public float speed;
    public float currentZRotation;
    public float roundedZRotation;

    public GameObject bullet;
    public GameObject waveUpRight;
    public GameObject waveDownRight;
    public GameObject waveUpLeft;
    public GameObject waveDownLeft;
    public GameObject waveRight;
    public GameObject waveLeft;
    public GameObject waveBulletUpRight;
    public GameObject waveBulletUpLeft;
    public GameObject LaunchHitbox;
    public GameObject impactEffect;
    public GameObject impactEffectGreen;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void determineRight(bool rightCondition)
    {
        goRight = rightCondition;

        if (goRight)
        {
            moveRight = true;
            currentDirection = Vector2.right;
        }
    }
    public void determineLeft(bool leftCondition)
    {
        goLeft = leftCondition;
        if (goLeft)
        {
            moveRight = true;
            transform.Rotate(0, 0, 180);
            moveLeft = true;
            currentDirection = Vector2.right;
        }
    }
    public void determineUp(bool upCondition)
    {
        goUp = upCondition;

        if (goUp)
        {
            transform.Rotate(0, 0, 90);
            currentDirection = Vector2.right;
            moveRight = true;
        }
    }
    public void determineDown(bool downCondition)
    {
        goDown = downCondition;

        if (goDown)
        {
            transform.Rotate(0, 0, -90);
            currentDirection = Vector2.right;
            moveDown = true;
        }
    }

    void FixedUpdate()
    {
        transform.Translate(currentDirection * speed * Time.deltaTime);

    }
    void Update()
    {
        currentZRotation = transform.eulerAngles.z;
        roundedZRotation = Mathf.Round(currentZRotation);

        if (moveRight)
        {
            currentDirection = Vector2.right;
            moveLeft = false;
            moveDown = false;
            moveUp = false;
        }
        if (moveLeft)
        {
            currentDirection = Vector2.right;
            moveRight = false;
            moveDown = false;
            moveUp = false;
        }
        if (moveUp)
        {
            moveLeft = false;
            moveDown = false;
            moveRight = false;
        }
        if (moveDown)
        {
            moveLeft = false;
            moveRight = false;
            moveUp = false;
        }
    }

    void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {

        if (collision.gameObject.CompareTag("whatIsGround") || collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Boss"))
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
        if (collision.gameObject.CompareTag("-45Green"))
        {
            Instantiate(impactEffectGreen, transform.position, Quaternion.identity);
            green = true;
            this.gameObject.tag = "green";
            if (moveUp && moveRight)
            {
                moveLeft = true;
                moveRight = false;
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 0)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 90)
            {
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && roundedZRotation == 270)
            {
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && roundedZRotation == 180)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveLeft && !moveUp && !moveDown)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveDown)
            {
                moveDown = false;
                moveRight = true;
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }

        }
        if (collision.gameObject.CompareTag("45Green"))
        {
            Instantiate(impactEffectGreen, transform.position, Quaternion.identity);
            green = true;
            this.gameObject.tag = "green";
            if (moveUp)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 0)
            {
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && currentZRotation > 89 && roundedZRotation < 91)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && roundedZRotation == 270)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveRight && roundedZRotation == 180)
            {
                transform.Rotate(0, 0, 90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }

            if (moveLeft && !moveUp && !moveDown)
            {
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }
            if (moveDown)
            {
                moveRight = true;
                moveDown = false;
                transform.Rotate(0, 0, -90);
                spriteRenderer.color = new Color(0.5137255f, 0.9960784f, 0.4941176f, 1f);
            }

        }
                if (collision.gameObject.CompareTag("-45White"))
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
            green = true;
            this.gameObject.tag = "white";
            if (moveUp && moveRight)
            {
                moveLeft = true;
                moveRight = false;
                transform.Rotate(0, 0, 90);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 0)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 90)
            {
                transform.Rotate(0, 0, 90);
            }
            if (moveRight && roundedZRotation == 270)
            {
                transform.Rotate(0, 0, 90);
            }
            if (moveRight && roundedZRotation == 180)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveLeft && !moveUp && !moveDown)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveDown)
            {
                moveDown = false;
                moveRight = true;
                transform.Rotate(0, 0, 90);
            }

        }
        if (collision.gameObject.CompareTag("45White"))
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
            green = true;
            this.gameObject.tag = "white";
            if (moveUp)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveRight && !moveUp && !moveDown && roundedZRotation == 0)
            {
                transform.Rotate(0, 0, 90);
            }
            if (moveRight && currentZRotation > 89 && roundedZRotation < 91)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveRight && roundedZRotation == 270)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveRight && roundedZRotation == 180)
            {
                transform.Rotate(0, 0, 90);
            }

            if (moveLeft && !moveUp && !moveDown)
            {
                transform.Rotate(0, 0, -90);
            }
            if (moveDown)
            {
                moveRight = true;
                moveDown = false;
                transform.Rotate(0, 0, -90);
            }

        }
    }

}