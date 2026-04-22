using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 8f;

    private Rigidbody2D rb;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        LaunchBall();
    }

    void Update()
    {
        // Si cae demasiado abajo
        if (transform.position.y < -6f)
        {
            ResetBall();
        }
    }

    void LaunchBall()
    {
        float direction = Random.Range(-1f, 1f);
        Vector2 force = new Vector2(direction, 1).normalized;

        rb.velocity = force * speed;
    }

    void ResetBall()
    {
        rb.velocity = Vector2.zero;
        transform.position = startPosition;

        Invoke(nameof(LaunchBall), 1f); // 1 segundo de pausa
    }
}