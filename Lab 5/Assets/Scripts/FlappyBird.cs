using UnityEngine;

public class FlappyBird : MonoBehaviour
{
    public float jumpForce = 5f;
    public float gravityScale;
    public float maxRotationAngle = 30f;
    public float rotationSpeed = 5f;
    public float maxYPosition = 5f;

    private Rigidbody2D rb;
    private bool isAlive = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        SetupPhysics();
    }

    void SetupPhysics()
    {
        rb.gravityScale = 1f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.linearDamping = 0.5f;
    }

    public void Jump()
    {
        if (!isAlive) return;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (!isAlive) return;

        if (transform.position.y > maxYPosition)
        {
            FindAnyObjectByType<StartGame>().GameOver();
            return;
        }

        // поворот птички
        float angle = Mathf.Clamp(rb.linearVelocity.y * rotationSpeed, -maxRotationAngle, maxRotationAngle);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Pipe"))
        {
            isAlive = false;
            FindAnyObjectByType<StartGame>().GameOver();
        }
    }
}
