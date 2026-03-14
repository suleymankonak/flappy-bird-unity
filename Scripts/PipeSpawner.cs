using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private float minHeight = -1f;
    [SerializeField] private float maxHeight = 1f;
    [SerializeField] private float minGap = 1.5f;
    [SerializeField] private float maxGap = 2.5f;

    private float timer = 0f;

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        if (timer > spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
        timer += Time.deltaTime;
    }

    public void SpawnPipe()
    {
        float gap = Random.Range(minGap, maxGap);
        GameObject newPipe = Instantiate(pipePrefab);
        
        // Randomize vertical position
        newPipe.transform.position = new Vector3(transform.position.x, Random.Range(minHeight, maxHeight), 0);

        // Adjust gap between upper and lower pipes
        Transform upperPipe = newPipe.transform.Find("ust");
        Transform lowerPipe = newPipe.transform.Find("altpipe");

        if (upperPipe != null && lowerPipe != null)
        {
            upperPipe.localPosition = new Vector3(upperPipe.localPosition.x, lowerPipe.localPosition.y + gap, 0);
        }

        // Auto-destroy after 10 seconds to save memory
        Destroy(newPipe, 10);
    }
}
