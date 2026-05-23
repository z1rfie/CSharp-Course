using UnityEngine;

public class BallPosition : MonoBehaviour
{
    public GameObject ball1;
    public GameObject ball2;
    public float minDistance = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlaceBallsRandomly();
    }

    void PlaceBallsRandomly()
    {
        Vector3 pos1, pos2;
        do
        {
            pos1 = new Vector3(Random.Range(-9, 9), 0.75f, Random.Range(2, 13));

            pos2 = new Vector3(Random.Range(-9, 9), 0.75f, Random.Range(-13, -2));
        } while (Vector3.Distance(pos1, pos2) < minDistance);

        ball1.transform.position = pos1;
        ball2.transform.position = pos2;
    }
}
