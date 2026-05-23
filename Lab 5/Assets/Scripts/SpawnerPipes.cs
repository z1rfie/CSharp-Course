using UnityEngine;

public class SpawnerPipes : MonoBehaviour
{
    public GameObject pipes;
    public float spawnRate = 2f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }

    private void Spawn()
    {
        GameObject newPipes = Instantiate(pipes, transform.position, Quaternion.identity);
        newPipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }
}
