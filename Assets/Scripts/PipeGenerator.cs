using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    [Header("Pipe Settings")]
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float pipeSpeed = 5f;
    [SerializeField] private float pipeGap = 3f;
    [SerializeField] private float minHeight = -3f;
    [SerializeField] private float maxHeight = 3f;

    private float timeSinceLastSpawn = 0f;
    private bool isSpawning = true;

    private void Update()
    {
        if (!isSpawning)
            return;

        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= spawnRate)
        {
            SpawnPipe();
            timeSinceLastSpawn = 0f;
        }
    }

    private void SpawnPipe()
    {
        // Random height for gap
        float gapCenter = Random.Range(minHeight, maxHeight);

        // Create top pipe
        GameObject topPipe = Instantiate(pipePrefab, transform);
        topPipe.transform.position = new Vector3(10, gapCenter + pipeGap / 2, 0);
        Pipe topPipeScript = topPipe.GetComponent<Pipe>();
        if (topPipeScript != null)
        {
            // Adjust speed if needed through pipe script
        }

        // Create bottom pipe
        GameObject bottomPipe = Instantiate(pipePrefab, transform);
        bottomPipe.transform.position = new Vector3(10, gapCenter - pipeGap / 2, 0);
        // Rotate bottom pipe 180 degrees
        bottomPipe.transform.Rotate(0, 0, 180);

        Pipe bottomPipeScript = bottomPipe.GetComponent<Pipe>();
        if (bottomPipeScript != null)
        {
            // Adjust speed if needed through pipe script
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        timeSinceLastSpawn = spawnRate; // Spawn immediately
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void Reset()
    {
        // Destroy all spawned pipes
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        timeSinceLastSpawn = 0f;
        isSpawning = false;
    }
}