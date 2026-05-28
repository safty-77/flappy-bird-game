using UnityEngine;

public class Bird : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float maxFallSpeed = 10f;
    [SerializeField] private float rotationSpeed = 5f;
    
    private Rigidbody2D rb;
    private bool isDead = false;
    private float deathRotation = 90f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (!isDead)
        {
            HandleInput();
            RotateBird();
            ClampFallSpeed();
        }
    }

    private void HandleInput()
    {
        // Jump when SPACE is pressed or mouse clicked
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Jump();
        }
    }

    public void Jump()
    {
        if (!isDead)
        {
            // Reset velocity and apply upward force
            rb.velocity = new Vector2(0, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void RotateBird()
    {
        // Rotate bird based on velocity
        float targetRotation = 0f;
        
        if (rb.velocity.y < 0)
        {
            // Falling - rotate downward
            targetRotation = -45f;
        }
        else if (rb.velocity.y > 0)
        {
            // Jumping - rotate upward
            targetRotation = 45f;
        }

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, 0, targetRotation),
            Time.deltaTime * rotationSpeed
        );
    }

    private void ClampFallSpeed()
    {
        // Prevent bird from falling too fast
        if (rb.velocity.y < -maxFallSpeed)
        {
            rb.velocity = new Vector2(rb.velocity.x, -maxFallSpeed);
        }
    }

    public void Die()
    {
        isDead = true;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        
        // Rotate bird to death position
        transform.rotation = Quaternion.Euler(0, 0, deathRotation);
    }

    public bool IsDead()
    {
        return isDead;
    }

    // Reset bird for restart
    public void Reset()
    {
        isDead = false;
        rb.velocity = Vector2.zero;
        transform.position = new Vector3(-2, 0, 0);
        transform.rotation = Quaternion.identity;
    }
}