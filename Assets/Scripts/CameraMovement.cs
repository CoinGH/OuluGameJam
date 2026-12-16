using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform playerOne;
    [SerializeField] private Transform playerTwo;
    [SerializeField] private float followSmoothTime = 0.2f;

    [SerializeField] private bool moveSideToSide = true;

    private Vector3 followVelocity;

    void Update()
    {
        if (playerOne == null || playerTwo == null)
        {
            return;
        }

        Vector3 targetPosition = GetTargetPosition();
        
        targetPosition.y = transform.position.y;
        targetPosition.z = transform.position.z;
        
        if (!moveSideToSide)
        {
            targetPosition.x = transform.position.x;
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            followSmoothTime);
    }

    private Vector3 GetTargetPosition()
    {
        return (playerOne.position + playerTwo.position) * 0.5f;
    }
}