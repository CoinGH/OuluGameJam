using UnityEngine;

public class SyncBoxHorizontal : MonoBehaviour
{
    public Transform bottomBox;
    public float lerpSpeed = 15f; 

    private Rigidbody2D myRb;
    private float targetOffsetX;
    
    private float lastX;
    private float commandedVelocity;

    void Start()
    {
        myRb = GetComponent<Rigidbody2D>();
        
        if (bottomBox != null) 
        {
            targetOffsetX = transform.position.x - bottomBox.position.x;
            lastX = myRb.position.x;
        }
    }

    void FixedUpdate()
    {
        if (bottomBox != null)
        {
            float currentX = myRb.position.x;
            float targetX = bottomBox.position.x + targetOffsetX;
            float horizontalDistanceToTarget = targetX - currentX;

            float expectedMovement = Mathf.Abs(commandedVelocity * Time.fixedDeltaTime);
            
            float actualMovement = Mathf.Abs(currentX - lastX);

            if (expectedMovement > 0.02f && actualMovement < 0.005f)
            {
                targetOffsetX = currentX - bottomBox.position.x;
                horizontalDistanceToTarget = 0f; 
            }

            float targetVelocityX = horizontalDistanceToTarget * lerpSpeed;
            myRb.linearVelocity = new Vector2(targetVelocityX, myRb.linearVelocity.y);

            commandedVelocity = targetVelocityX;
            lastX = currentX;
        }
    }
}