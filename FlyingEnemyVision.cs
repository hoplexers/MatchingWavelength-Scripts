using UnityEngine;

public class FlyingEnemyVision : MonoBehaviour
{
    public float coneAngle = 45f;
    public float viewDistance = 10f;
    public int rayCount = 20;
    public LayerMask hitLayers; 
    public bool visualizeCone = true;
    public bool pacifist;



    public FlyingEnemyScript enemyScript; 


    private int playerLayerIndex;



    void Start()
    {
        playerLayerIndex = LayerMask.NameToLayer("Player");
        enemyScript = GetComponent<FlyingEnemyScript>();
        
        

    }

    void Update()
    {
        CastCone();
    }

    void CastCone()
    {

        bool playerWasHitInThisFrame = false;

        float startAngle = -coneAngle / 2f;
        float angleStep = coneAngle / (rayCount - 1);
        
        Vector2 baseDirection;

        baseDirection = -transform.right;



        for (int i = 0; i < rayCount; i++)
        {
            float currentAngle = startAngle + (angleStep * i);

            Vector2 direction = Quaternion.Euler(0, 0, currentAngle) * baseDirection; 

            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, viewDistance, hitLayers);

            if (hit.collider != null)
            { 
                if (hit.collider.gameObject.layer == playerLayerIndex)
                {
                    playerWasHitInThisFrame = true;
                }


                if (visualizeCone)
                {
                    if (hit.collider.gameObject.layer == playerLayerIndex && enemyScript)
                    {
                        Debug.DrawLine(transform.position, hit.point, Color.magenta); 
                    }
                    else if (hit.collider.gameObject.layer == playerLayerIndex)
                    {
                         Debug.DrawLine(transform.position, hit.point, Color.blue);
                    }
                    else
                    {
                        Debug.DrawLine(transform.position, hit.point, Color.red);
                    }
                }
            }
            else
            {

                if (visualizeCone)
                {

                    Debug.DrawLine(transform.position, (Vector2)transform.position + direction * viewDistance, Color.green);
                }
            }
        } 
        enemyScript.spottedPlayer = playerWasHitInThisFrame;
    }
}