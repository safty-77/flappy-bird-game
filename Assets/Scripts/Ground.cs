using UnityEngine;

public class Ground : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float groundWidth = 8f;
    [SerializeField] private Transform groundHolder;

    private void Update()
    {
        // Move ground
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // Check if ground has moved off screen and reset position
        if (transform.position.x < -groundWidth)
        {
            transform.position = new Vector3(groundWidth, transform.position.y, 0);
        }
    }
}