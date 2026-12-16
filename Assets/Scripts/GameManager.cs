using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject player1, player2;
    public Transform player1Spawn;
    public Transform player2Spawn;
    public InputActionAsset controls;

    private static GameManager instance;
    private Checkpoint currentCheckpoint;
    private Vector2 startGravity;
    private float startPlayer1GravityScale;
    private float startPlayer2GravityScale;

    public static GameManager Instance
    {
        get { return instance; }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        startGravity = Physics2D.gravity;
        startPlayer1GravityScale = GetGravityScale(player1, 1f);
        startPlayer2GravityScale = GetGravityScale(player2, -1f);
    }

    public void ChangeGravity(float up, float side, bool sameDirection = false)
    {
        Physics2D.gravity = new Vector2(up, side) * 9.81f;
        SetGravityScale(player1, 1f);
        SetGravityScale(player2, sameDirection ? 1f : -1f);
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        currentCheckpoint = checkpoint;
    }

    public void Respawn()
    {
        if (currentCheckpoint != null)
        {
            RespawnPlayer(player1, currentCheckpoint.player1Spawn, currentCheckpoint.player1GravityScale);
            RespawnPlayer(player2, currentCheckpoint.player2Spawn, currentCheckpoint.player2GravityScale);
            Physics2D.gravity = currentCheckpoint.gravity;
            return;
        }

        RespawnPlayer(player1, player1Spawn, startPlayer1GravityScale);
        RespawnPlayer(player2, player2Spawn, startPlayer2GravityScale);
        Physics2D.gravity = startGravity;
    }

    private void RespawnPlayer(GameObject player, Transform spawn, float gravityScale)
    {
        if (player == null || spawn == null)
        {
            return;
        }

        player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = gravityScale;
        }
    }

    private void SetGravityScale(GameObject player, float gravityScale)
    {
        if (player == null)
        {
            return;
        }

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = gravityScale;
        }
    }

    private float GetGravityScale(GameObject player, float defaultScale)
    {
        if (player == null)
        {
            return defaultScale;
        }

        var rb = player.GetComponent<Rigidbody2D>();
        return rb != null ? rb.gravityScale : defaultScale;
    }

    public void LoadGameScene(string levelToBeLoaded)
    {
        SceneManager.LoadScene(levelToBeLoaded);
    }
}
