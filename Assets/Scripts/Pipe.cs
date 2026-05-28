using UnityEngine;

public class Pipe : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private bool scoreAdded = false;

    private void Update()
    {
        // Move pipe to the left
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // Check if pipe is off-screen
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Award points when bird passes through
        if (collision.CompareTag("Player") && !scoreAdded)
        {
            scoreAdded = true;
            ScoreManager.Instance.AddScore(1);
        }
    }
}