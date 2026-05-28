using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    [SerializeField] private Bird bird;

    private void Start()
    {
        if (bird == null)
            bird = GetComponent<Bird>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check collision with pipes or ground
        if (collision.CompareTag("Obstacle") || collision.CompareTag("Ground"))
        {
            if (!bird.IsDead())
            {
                bird.Die();
                GameManager.Instance.EndGame();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Fallback collision detection
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Ground"))
        {
            if (!bird.IsDead())
            {
                bird.Die();
                GameManager.Instance.EndGame();
            }
        }
    }
}