using UnityEngine;

public class GravityFlip : MonoBehaviour
{
    public enum GravityDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    [Header("Set this per button in Inspector")]

    public GravityDirection direction;

    [Header("Direction Invert")]
    public bool fallInSameDirection = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;
        Vector2 dir = DirectionToVector(direction);
        GameManager.Instance.ChangeGravity(dir.x, dir.y, fallInSameDirection);
    }
    private Vector2 DirectionToVector(GravityDirection dir)
    {
        switch (dir)
        {
            case GravityDirection.Up:
                return Vector2.up;

            case GravityDirection.Down:
                return Vector2.down;

            case GravityDirection.Left:
                return Vector2.left;

            case GravityDirection.Right:
                return Vector2.right;

            default:
                return Vector2.down;
        }
    }
}